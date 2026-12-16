using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Hiring;

public sealed partial class Interview : MonoBehaviour
{
    enum Page { Home, Plan, Brief, Play, Confirm, Pause, Results, Review, Files, Story, StoryPause }
    Page page;
    Practice test;
    List<int> pack=new List<int>{0,1};
    readonly List<Round> rounds=new List<Round>();
    Round current;
    Office office;
    AudioSource audioOut;
    AudioClip click, stamp, bell;
    string source, english, applicant="", word="", file="", error="";
    bool bahasa, muted, focusWord;
    int level=1, section, filePage;
    string[] files=Array.Empty<string>();
#if INTERVIEW_PREVIEW
    string Folder => Path.GetFullPath(Path.Combine(Application.dataPath,"../../Checks"));
#else
    string Folder => Path.Combine(Application.persistentDataPath,"Reports");
#endif
    string L(string pair)=>test.L(pair);
    static string Clock(double t)
    {
        int s=Mathf.Max(0,Mathf.CeilToInt((float)t));
        return $"{s/60:00}:{s%60:00}";
    }
    void Awake()
    {
        Application.targetFrameRate=60;
        source=Resources.Load<TextAsset>("Bank").text;
        english=Resources.Load<TextAsset>("English").text;
        bahasa=PlayerPrefs.GetInt("id",Application.systemLanguage==SystemLanguage.Indonesian?1:0)==1;
        muted=PlayerPrefs.GetInt("mute")==1;
        Refresh();
        LoadArt();
        office=new Office(transform);
        audioOut=gameObject.AddComponent<AudioSource>();
        click=Effect(false);
        stamp=Effect(true);
        bell=AudioClip.Create("Interval",17640,1,44100,false);
        float[] ring=new float[bell.samples];
        for(int i=0;i<ring.Length;i++)ring[i]=.13f*Mathf.Sin(.125f*i)*Mathf.Exp(-i/3200f);
        bell.SetData(ring,0);
        MakeStorySounds();
    }
    void Refresh()=>test=new Practice(bahasa,level,source,english,Guid.NewGuid().GetHashCode());

    AudioClip Effect(bool thud)
    {
        int n=thud?6600:1700;
        float[] samples=new float[n];
        var random=new System.Random(36);
        for(int i=0;i<n;i++){
            float u=(float)i/n;
            samples[i]=Mathf.Exp(-7*u)*(.21f*Mathf.Sin(i*(thud?.032f:.171f))+.13f*((float)random.NextDouble()-.5f));
        }
        var clip=AudioClip.Create(thud?"Stamp":"Key",n,1,44100,false);
        clip.SetData(samples,0);
        return clip;
    }
    void Sound(bool big)
    {
        if(!muted) audioOut.PlayOneShot(big?stamp:click);
        if(big) office.Stamp();
    }

    void Update()
    {
        UpdateStory();
        bool paperView=page!=Page.Home && page!=Page.Story && page!=Page.StoryPause;
        office.Animate(paperView,story,beatTime,speaking);
        if(page!=Page.Play && page!=Page.Confirm) return;
        int before=current.index, period=current.interval;
        current.Tick(Time.unscaledDeltaTime);
        if(!muted && current.interval!=period)audioOut.PlayOneShot(bell);
        if(current.Done){ Finish(); return; }
        if(current.id==7 && current.index!=before) NewWord();
    }

    void OnApplicationFocus(bool focused)
    {
        if(!focused && page==Page.Story && story.beat==Beat.Breathe) PauseStory();
        if(!focused && (page==Page.Play || page==Page.Confirm)) page=Page.Pause;
    }
    void OnGUI()
    {
        float scale=Mathf.Min(Screen.width/(float)W,Screen.height/(float)H);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-W*scale)/2,(Screen.height-H*scale)/2),Quaternion.identity,Vector3.one*scale);
        if(page==Page.Story || page==Page.StoryPause){DrawStory();return;}
        if(Event.current.type==EventType.Repaint)
            GUI.DrawTexture(new Rect(-1000,-1000,1000,2810),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,ink,0,0);
        GUI.DrawTexture(new Rect(0,-1000,965,2810),fade);
        Keys();
        switch(page)
        {
            case Page.Home: Home(); break;
            case Page.Plan: Plan(); break;
            case Page.Brief: Brief(); break;
            case Page.Play: Play(false); break;
            case Page.Confirm: Confirm(); break;
            case Page.Pause: Pause(); break;
            case Page.Results: Results(); break;
            case Page.Review: Play(true); break;
            case Page.Files: Files(); break;
        }
    }
    void Keys()
    {
        var e=Event.current;
        if(e.type!=EventType.KeyDown) return;
        KeyCode k=e.keyCode;
        if(k==KeyCode.Escape)
        {
            e.Use();
            if(page==Page.Play) page=Page.Pause;
            else if(page==Page.Pause || page==Page.Confirm) Resume();
            else if(page==Page.Review) page=Page.Results;
            else if(page==Page.Brief && story!=null) PauseStory();
            else if(page==Page.Brief) page=section==0?Page.Plan:Page.Pause;
            else page=Page.Home;
            return;
        }
        if(page!=Page.Play) return;
        if(current.id==7)
        {
            if(k==KeyCode.Return || k==KeyCode.KeypadEnter) { e.Use(); SendWord(); }
            return;
        }
        int digit=k>=KeyCode.Alpha0 && k<=KeyCode.Alpha9?k-KeyCode.Alpha0:
            k>=KeyCode.Keypad0 && k<=KeyCode.Keypad9?k-KeyCode.Keypad0:-1;
        if(current.Speed){
            if(digit>=0){ e.Use(); current.Digit(digit); Sound(false); }
            return;
        }
        int choice=k>=KeyCode.A && k<=KeyCode.E?k-KeyCode.A:digit-1;
        if(choice>=0 && choice<current.items[current.index].options.Length){
            e.Use(); Choose(choice);
        }
        else if(k==KeyCode.RightArrow || k==KeyCode.Return){e.Use(); Forward();}
        else if(k==KeyCode.LeftArrow){e.Use(); current.index=Math.Max(0,current.index-1);}
    }
    void Home()
    {
        Box(80,53,37,37,yellow,5);
        Mark(88,73,ink);
        Label(132,49,470,44,L("GRIM & CO.    /    RECRUITMENT|GRIM & CO.    /    REKRUTMEN"),18,mint);
        Logo();
        Label(87,441,599,49,L("Job test practice. Your dignity is optional.|Latihan psikotes kerja. Harga diri boleh menyusul."),23,paper);
        if(Button(86,501,440,63,L("STORY MODE|MODE CERITA"),yellow,ink,29,2,true))StartStory();
        if(Button(86,577,440,61,L("PRACTICE ONLY|LATIHAN SAJA"),green,paper,27,0,true))page=Page.Plan;
        if(Button(86,652,276,48,L("My reports|Laporan saya"),ink,paper,21,1)) OpenFiles();
        if(Button(376,652,150,48,L("Quit|Keluar"),ink,paper))Application.Quit();
        if(Button(86,724,200,43,bahasa?"ID   /   English":"EN   /   Indonesia",ink,mint,18)){
            bahasa=!bahasa; PlayerPrefs.SetInt("id",bahasa?1:0); Refresh();
        }
        if(Button(299,724,227,43,muted?L("Sound off|Suara mati"):L("Sound on|Suara aktif"),ink,mint,18)){
            muted=!muted; PlayerPrefs.SetInt("mute",muted?1:0);
        }
        EmployeeBadge();
    }
    void Plan()
    {
        int seconds=pack.Sum(id=>Practice.Seconds[id,level]);
        Header(L("YOUR APPLICATION|FORMULIR LAMARAN"),L("Choose one or more tests. The numbers show the order.|Pilih satu atau lebih tes. Angka menunjukkan urutan tes."));
        Label(80,202,276,46,L("Alias (optional)|Nama alias (opsional)"),21,ink);
        applicant=InputLine(338,201,280,48,applicant,"name",22);
        if(Button(642,201,235,48,L("Shuffle four|Acak empat"),green,paper,20,4)) pack=test.Shuffle();
        for(int id=0;id<9;id++){
            float x=80+269*(id%3),y=275+86*(id/3);
            int order=pack.IndexOf(id);
            bool on=order>=0;
            Rect r=new Rect(x,y,258,76);
            Color bg=on?green:tea;
            Box(x,y,258,76,r.Contains(Event.current.mousePosition)?Color.Lerp(bg,yellow,.25f):bg,5);
            Box(x+12,y+22,33,33,on?yellow:paper,3);
            Center(x+12,y+22,33,33,on?(order+1).ToString():"+",20,ink);
            Label(x+57,y+7,193,33,test.Name(id),21,on?paper:ink);
            int n=Practice.Counts[id,level],s=Practice.Seconds[id,level];
            string spec=id>=5&&id<=7?$"{n} × {s/n} s":$"{n}   /   {s/60} min";
            Label(x+57,y+39,190,28,spec,17,on?mint:grey);
            if(Hit(r)){ if(on) pack.Remove(id); else pack.Add(id); }
        }
        for(int i=0;i<3;i++)
            if(Button(80+269*i,559,258,50,L(new[]{"Easy|Mudah","Medium|Sedang","Hard|Sulit"}[i]),i==level?ink:tea,i==level?paper:ink))
            {level=i;Refresh();}
        Label(80,622,790,37,pack.Count>0?L($"{pack.Count} modules   /   Time limit {Clock(seconds)}|{pack.Count} modul   /   Batas waktu {Clock(seconds)}"):L("Select a test first.|Pilih tes terlebih dahulu."),20,grey);
        if(Button(80,679,180,57,L("Back|Kembali"),tea,ink,20,3))page=Page.Home;
        if(pack.Count>0 && Button(562,679,315,57,L("Continue|Lanjut"),yellow,ink,24,2)) Begin();
        Note(L("“Pick your own tests. We already picked my nephew.”|“Silakan pilih tes. Kami sudah pilih keponakan saya.”"));
    }
    void Begin()
    {
        rounds.Clear();
        foreach(int id in pack) rounds.Add(test.Create(id));
        section=0;
        current=rounds[0];
        Sound(true);
        page=Page.Brief;
    }
    string Instructions(int id)=>L(new[]{
        "Find the pattern or the conclusion that follows from the clues. Use only the facts given.|Cari pola atau simpulan yang sesuai dengan petunjuk. Gunakan fakta yang diberikan.",
        "Solve each calculation or workplace problem. Check the units and the order of operations.|Selesaikan hitungan atau soal cerita. Perhatikan satuan dan urutan operasi.",
        "Read the memo on the right. Choose the answer supported by the text.|Baca memo di sebelah kanan. Pilih jawaban berdasarkan teks.",
        "Find the relationship in the first pair of words. Apply the same relationship to the next pair.|Temukan hubungan pada pasangan kata pertama. Terapkan hubungan itu pada pasangan berikutnya.",
        "Fold cube nets, follow moving dots and rotate shapes. A clockwise turn goes to the right.|Lipat jaring kubus, ikuti pola titik, dan putar bentuk. Arah jarum jam berputar ke kanan.",
        "Work upwards from the bottom. Add the highlighted pair and enter only the last digit. For 8 + 7 enter 5. A new column starts at every bell.|Hitung dari bawah ke atas. Jumlahkan dua angka yang disorot dan masukkan angka satuannya. Untuk 8 + 7 ketik 5. Kolom berganti setiap bel.",
        "Work downwards. Enter only the last digit of each highlighted sum. For 6 + 8 enter 4. The stream continues across 30-second intervals.|Hitung dari atas ke bawah. Masukkan angka satuan dari tiap penjumlahan yang disorot. Untuk 6 + 8 ketik 4. Hitungan berlanjut setiap interval 30 detik.",
        "Type the first word that comes to mind, then press Enter. The next cue appears automatically when time runs out. Responses and times appear in your local report.|Ketik satu kata yang pertama kali terlintas, lalu tekan Enter. Kata berganti otomatis saat waktu habis. Jawaban dan waktunya tercatat di laporan lokal.",
        "Rate each statement from 1 to 5. Answer as you usually behave at work. There are no correct answers. Your responses appear in your local report.|Nilai tiap pernyataan dari 1 sampai 5 sesuai kebiasaan kerja Anda. Tidak ada jawaban benar atau salah. Jawaban tercatat di laporan lokal."
    }[id]);

    void Brief()
    {
        int id=current.id;
        Header(test.Name(id).ToUpperInvariant(),L($"Module {section+1} of {rounds.Count}|Modul {section+1} dari {rounds.Count}")+"     /     "+test.LevelName(current.difficulty));
        Label(80,213,794,66,id>=5&&id<=7?$"{current.count}  ×  {current.Period} s":current.count+L(" items   /   | soal   /   ")+Clock(current.seconds),43,green,true);
        Label(80,305,784,164,Instructions(id),27,ink);
        Box(80,504,794,105,tea);
        Label(103,512,744,85,(current.Speed?L("Keys 0–9 or the keypad.|Tombol 0–9 atau papan angka."):id==7?
            L("One word per cue.|Satu kata per stimulus."):L("Click an answer or press 1–4 (1–5 for Big Five).|Klik jawaban atau tekan 1–4 (1–5 untuk Big Five)."))+
            L("   Esc pauses the timer.|   Esc untuk menjeda waktu."),22,ink);
        if(story!=null){
            if(Button(80,673,240,59,L("Pause story|Jeda cerita"),tea,ink,21)) PauseStory();
        }else if(section==0 && Button(80,673,240,59,L("Edit tests|Ubah tes"),tea,ink,21,3)) page=Page.Plan;
        if(Button(545,673,330,59,L("Start timer|Mulai tes"),yellow,ink,23,2)) Resume();
        Note(L("“Take your time. We deduct it from your lunch break.”|“Santai saja. Waktunya dipotong dari jam makan siang.”"));
    }
    void Resume()
    {
        page=Page.Play;
        focusWord=current.id==7;
    }
    void NewWord(){word="";focusWord=true;}
    void SendWord()
    {
        string value=word.Trim();
        if(value.Length==0 || value.Any(char.IsWhiteSpace)) {focusWord=true;return;}
        current.Associate(value);
        Sound(false);
        NewWord();
        if(current.Done) Finish();
    }
    void Choose(int k)
    {
        current.items[current.index].answer=k;
        if(current.index<current.count-1) current.index++;
    }
    void Forward()
    {
        if(current.index==current.count-1) page=Page.Confirm;
        else current.index++;
    }
    void Finish()
    {
        Sound(true);
        NewWord();
        if(++section<rounds.Count){current=rounds[section];page=Page.Brief;return;}
        file=error="";
        try {file=Report.Save(Folder,test,story?.name??applicant,rounds);}
        catch(Exception e){error=e.Message;Debug.LogWarning(error);}
        if(story!=null){
            story.Score(test,rounds);
            EnterBeat();
        }else page=Page.Results;
    }
    void Pause()
    {
        Header(L("ON BREAK|ISTIRAHAT"),L("Timer paused|Waktu dijeda"));
        Label(80,251,780,182,L("Leaving now discards this attempt. Finished reports stay on this device.|Keluar sekarang akan membatalkan sesi ini. Laporan yang sudah selesai tetap tersimpan di perangkat."),28,ink);
        if(Button(80,626,316,66,story==null?L("Discard attempt|Batalkan sesi"):L("Quit story|Keluar dari cerita"),brick,paper))LeaveStory(Page.Home);
        if(Button(548,626,326,66,L("Resume|Lanjutkan"),yellow,ink,24,2))Resume();
    }
    void Confirm()
    {
        Header(L("SUBMIT THIS SECTION?|KUMPULKAN BAGIAN INI?"),test.Name(current.id));
        int left=current.count-current.Answered;
        Label(80,225,788,165,current.Speed || current.id==7 ?
            L("End this exercise early and keep your work so far?|Akhiri latihan lebih awal dan simpan hasil sejauh ini?"):
            L($"{left} unanswered. Once filed, answers are final.|{left} belum dijawab. Jawaban yang dikumpulkan tidak bisa diubah."),29,ink);
        if(!current.Speed && current.id!=7 && left>0 && Button(80,428,442,55,L("First unanswered|Ke soal yang belum dijawab"),green,paper)){
            current.index=current.items.FindIndex(q=>!q.Answered);Resume();
        }
        if(Button(80,663,255,61,L("Go back|Kembali"),tea,ink,21,3))Resume();
        if(Button(567,663,307,61,L("Submit|Kumpulkan"),yellow,ink,23,2))Finish();
        Note(L("The clock is still running.|Waktu masih berjalan.")+"     "+Clock(current.seconds-current.elapsed));
    }
}
