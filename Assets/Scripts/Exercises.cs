using System;
using System.IO;
using System.Linq;
using UnityEngine;
using Hiring;

public sealed partial class Interview
{
    void Play(bool review)
    {
        var r=current;
        int id=r.id;
        string progress=r.Speed?L("Interval|Interval")+" "+(r.interval+1):L("Item|Soal")+" "+(r.index+1);
        Header(test.Name(id).ToUpperInvariant(),review?L("Review|Pembahasan")+(r.Speed?"":"    /    "+progress+" / "+r.count):
            $"{progress} / {r.count}     •     {test.LevelName(r.difficulty)}");
        if(!review){
            Color c=r.Remaining<=10?brick:ink;
            Center(651,77,132,68,Clock(r.Remaining),38,c,true);
            if(Button(803,87,74,48,"II",ink,paper,21)){page=Page.Pause;return;}
            Box(80,180,797*(float)(r.Remaining/(r.Speed||id==7?r.Period:r.seconds)),6,orange);
        }
        if(r.Speed){
            if(review) SpeedReport();else Speed();
        }
        else if(id==7) Association(review);
        else Questions(review);
        if(review || (!r.Speed && id!=7)){
            if(!r.Speed && r.index>0 && Button(80,680,180,54,L("Previous|Kembali"),tea,ink,19,3))r.index--;
            if(!r.Speed && r.index<r.count-1 && Button(690,680,187,54,L("Next|Lanjut"),green,paper,19,2))r.index++;
            if(review && Button(316,680,310,54,L("All results|Semua hasil"),yellow,ink))page=Page.Results;
        }
        if(!review && Button(316,680,310,54,L("Submit section|Kumpulkan bagian"),yellow,ink))page=Page.Confirm;
    }

    void Questions(bool review)
    {
        var r=current;
        Item q=r.items[r.index];
        if(q.passage!=null){
            Box(963,61,436,685,shade,6);
            Box(956,53,436,685,paper,6);
            Box(975,76,397,49,green);
            Center(975,76,397,49,L("INTERNAL MEMO|MEMO INTERNAL"),22,paper,true);
            Label(982,143,385,564,q.passage,24,ink,false,TextAnchor.UpperLeft);
        }
        if(q.diagram!=null){
            Label(80,207,790,57,q.prompt,26,ink);
            Figure(q.diagram,475,345,43);
        }
        else Label(80,202,794,123,q.prompt,29,ink);

        bool tiles=q.diagram!=null && q.diagram[0]!='C';
        bool visual=q.diagram!=null;
        int choice=-1;
        for(int i=0;i<q.options.Length;i++){
            float x=80+(visual?202*i:0), y=visual?431:330+i*(r.id==8?61:76);
            float w=visual?189:795,h=visual?review?126:174:r.id==8?53:69;
            if(review && !visual){ y=313+i*(r.id==8?51:64); h=r.id==8?46:59; }
            bool correct=review && i==q.key, selected=i==q.answer;
            Color bg=correct?green:selected?review && q.key>=0?brick:ink:tea;
            Color fg=selected||correct?paper:ink;
            Rect area=new Rect(x,y,w,h);
            if(!review && area.Contains(Event.current.mousePosition))bg=Color.Lerp(bg,yellow,.35f);
            Box(x,y,w,h,bg,4);
            string key=r.id==8?(i+1).ToString():((char)('A'+i)).ToString();
            if(visual){
                Center(x,y+2,w,30,key,18,fg);
                if(tiles)
                {
                    float cell=review?26:36;
                    float cx=x+w/2,cy=y+h/2+14;
                    Box(cx-cell*1.5f-4,cy-cell*1.5f-4,cell*3+6,cell*3+6,paper,3);
                    Figure(q.options[i],cx,cy,cell);
                }
                else Center(x,y+25,w,h-26,q.options[i],42,fg,true);
            }
            else{
                Box(x+12,y+(h-32)/2,34,32,selected||correct?yellow:paper,3);
                Center(x+12,y+(h-32)/2,34,32,key,18,ink);
                Label(x+60,y+2,w-75,h-4,q.options[i],22,fg);
            }
            if(!review && Hit(area)) choice=i;
        }
        if(review){
            string line=r.id==8?test.L(Practice.Traits[q.dimension])+"    /    "+(r.Trait(q.dimension)>0?r.Trait(q.dimension).ToString("0.0")+" / 5":"-"):
                L("Key|Kunci")+" "+(char)('A'+q.key)+"    /    "+q.explanation;
            if(!q.Answered)line=L("Skipped|Dilewati")+"    /    "+line;
            Label(80,574,795,94,line,20,green);
        }
        else if(q.passage==null) Note(L($"{r.Answered} of {r.count} answered. You can still change your answers.|{r.Answered} dari {r.count} terjawab. Jawaban masih bisa diubah."));
        if(choice>=0) Choose(choice);
    }

    void Speed()
    {
        var r=current;
        bool up=r.id==5,waiting=up && r.cursor==35;
        Center(80,206,257,43,up?L("BOTTOM TO TOP|BAWAH KE ATAS"):L("TOP TO BOTTOM|ATAS KE BAWAH"),19,grey);
        Box(108,264,198,373,tea,5);
        for(int i=-3;i<=4;i++)
        {
            int idx=r.Offset+i*r.Step;
            if(idx<0 || idx>=r.digits.Length || up && idx/36!=r.interval)continue;
            float y=427+(up?-1:1)*(i-.5f)*46;
            bool active=!waiting && (i==0 || i==1);
            if(active) Box(117,y,180,46,green);
            Center(121,y,170,46,r.digits[idx].ToString(),31,active?paper:grey,true);
            if(i==1 && active) Center(127,y,44,46,"+",29,yellow);
        }
        if(waiting) Box(103,386,210,91,ink);
        if(waiting) Center(111,387,195,88,L("Column done. Wait for the bell.|Kolom selesai. Tunggu bel."),19,paper);
        Center(362,207,494,61,L("Enter the last digit of the sum.|Ketik angka satuan hasil penjumlahan."),23,ink);
        for(int i=0;i<10;i++){
            if(Button(372+i%5*97,294+i/5*103,86,89,i.ToString(),ink,paper,34,-1,true))r.Digit(i);
        }
        Center(370,521,480,65,L($"Entered this interval   {r.entered[r.interval]}|Dijawab pada interval ini   {r.entered[r.interval]}"),22,green);
        Note(L("Total time left|Sisa waktu total")+"    "+Clock(r.seconds-r.elapsed));
    }

    void Association(bool review)
    {
        var q=current.items[current.index];
        Center(80,238,795,123,q.prompt,69,ink,true);
        if(review)
        {
            Center(80,397,795,80,q.response??L("Skipped|Dilewati"),39,green);
            Center(80,509,795,60,q.reaction.ToString("0.00")+" s",26,ink);
            return;
        }
        word=InputLine(151,393,643,71,word,"cue",32);
        if(focusWord){GUI.FocusControl("cue");focusWord=false;}
        Center(110,479,745,58,L("One word, then Enter.|Satu kata, lalu tekan Enter."),23,word.Any(char.IsWhiteSpace)?brick:grey);
        if(Button(314,562,314,64,L("Send word|Kirim kata"),green,paper,23,2)) SendWord();
    }

    void Results()
    {
        Header(L("PERSONNEL FILE|BERKAS PERSONALIA"),Report.Summary(test,rounds)+"   /   "+L("Select a row to review.|Klik baris untuk melihat pembahasan."));
        for(int i=0;i<rounds.Count;i++)
        {
            var r=rounds[i];
            float y=200+i*46;
            var rect=new Rect(80,y,797,42);
            Box(80,y,797,42,rect.Contains(Event.current.mousePosition)?yellow:tea,3);
            Label(95,y,276,42,test.Name(r.id)+(rounds.Any(other=>other.difficulty!=test.level)?"  /  "+test.LevelName(r.difficulty):""),20,ink);
            Label(375,y,436,42,Report.Score(test,r),19,green);
            Icon(825,y+8,2,ink);
            if(Hit(rect)){current=r;current.index=0; page=Page.Review;}
        }
        Label(80,618,797,44,file==""?L("PDF unavailable. |PDF tidak tersedia. ")+error:
            L("PDF saved on this device. Practice only. No hiring verdict.|PDF tersimpan di perangkat ini. Hanya latihan. Bukan keputusan seleksi."),18,file==""?brick:grey);
        if(Button(80,681,188,52,L("Menu|Menu"),tea,ink,20,3)) page=Page.Home;
        if(file!="" && Button(301,681,264,52,L("Open PDF|Buka PDF"),green,paper)) Open(file);
        if(Button(599,681,278,52,L("Practice again|Latihan lagi"),yellow,ink,22,2))page=Page.Plan;
        Note(L("“Excellent. Now fill in the same form on our website.”|“Bagus. Sekarang isi lagi formulir yang sama di situs kami.”"));
    }

    void SpeedReport()
    {
        var r=current;
        int peak=Math.Max(1,r.entered.Max());
        Label(80,192,785,55,Report.Score(test,r)+"     "+Report.Pace(test,r),21,green);
        for(int i=0;i<r.IntervalsUsed;i++){
            float y=260+i*31;
            Label(86,y,61,30,(i+1).ToString("00"),19,ink);
            Box(146,y+4,562,23,tea);
            Box(146,y+4,562f*r.entered[i]/peak,23,orange);
            Box(146,y+4,562f*r.right[i]/peak,23,green);
            Label(733,y,142,31,$"{r.right[i]} / {r.entered[i]}",20,ink);
        }
        Note(L("Green shows correct sums. Orange shows mistakes.|Hijau untuk jawaban benar. Oranye untuk kesalahan."));
    }
    static void Open(string path)=>Application.OpenURL(new Uri(path).AbsoluteUri);
    void OpenFiles()
    {
        error="";filePage=0;
        try{files=Directory.Exists(Folder)?Directory.GetFiles(Folder,"*.pdf").OrderByDescending(x=>x).ToArray():Array.Empty<string>();}
        catch(Exception e){error=e.Message;files=Array.Empty<string>();}
        page=Page.Files;
    }
    void Files()
    {
        Header(L("MY REPORTS|LAPORAN SAYA"),L("Private to this device. Open a PDF to review a session.|Tersimpan di perangkat ini. Buka PDF untuk meninjau sesi."));
        if(files.Length==0) Label(80,265,784,139,error!=""?error:L("No reports yet. Complete a practice session to file your first report.|Belum ada laporan. Selesaikan latihan untuk membuat laporan pertama."),27,ink);
        for(int i=0;i<7 && filePage*7+i<files.Length;i++){
            string path=files[filePage*7+i];
            if(Button(80,207+i*61,797,51,Path.GetFileName(path),tea,ink,21,0))Open(path);
        }
        if(Button(80,675,160,54,L("Back|Kembali"),yellow,ink,20,3))page=Page.Home;
        if(filePage>0 && Button(274,675,120,54,"<",tea,ink)) filePage--;
        if((filePage+1)*7<files.Length && Button(406,675,120,54,">",tea,ink))filePage++;
        if(files.Length>0 && Button(566,675,311,54,L("Open folder|Buka folder"),green,paper))Open(Folder);
    }
}
