using UnityEngine;
using Hiring;

public sealed partial class Interview
{
    Novel story;
    Page pausedFrom;
    float beatTime,locationTime;
    Place lastPlace;
    string speech;
    string[] answers;
    bool speaking, instant, breathPressed, focusInput;
    AudioClip knock, paperRustle, elevator, printing, morning, footsteps;
    int lastLetter;

    void StartStory()
    {
        story=new Novel(bahasa);
        locationTime=0;
        EnterBeat();
    }
    void EnterBeat()
    {
        page=Page.Story;
        beatTime=0; instant=breathPressed=false;
        if(story.Location!=lastPlace){lastPlace=story.Location;locationTime=0;}
        speech=story.Text;
        answers=story.Replies;
        lastLetter=0;
        focusInput=story.beat==Beat.Profile || story.beat==Beat.Details;
        switch(story.beat){
            case Beat.Wake:Cue(morning);break;
            case Beat.Invitation:case Beat.Forgot:Cue(paperRustle);break;
            case Beat.Lift:Cue(elevator);break;
            case Beat.Run:Cue(footsteps);break;
            case Beat.Knock:Cue(knock);break;
            case Beat.Printed:Cue(printing);break;
            case Beat.Exam:
                rounds.Clear();
                rounds.AddRange(test.StoryExam());
                section=0;current=rounds[0];
                page=Page.Brief;
                Sound(true);break;
        }
    }
    void NextBeat(int choice=0)
    {
        if(story.beat==Beat.End){LeaveStory(Page.Results);return;}
        story.Step(choice);
        EnterBeat();
    }
    void PauseStory()
    {
        pausedFrom=page;
        page=Page.StoryPause;
        breathPressed=false;
        speaking=false;
    }
    void LeaveStory(Page to)
    {
        story=null;speech=null;answers=null;
        speaking=breathPressed=false;
        NewWord();
        if(to==Page.Home){rounds.Clear();current=null;}
        page=to;
    }
    int Letters => instant?speech.Length:Mathf.Min(speech.Length,(int)(beatTime*54));
    void UpdateStory()
    {
        speaking=false;
        if(page!=Page.Story)return;
        float dt=Time.unscaledDeltaTime;
        beatTime+=dt;
        locationTime+=dt;
        if(story.beat==Beat.Run && beatTime>=1.51f){NextBeat();return;}
        if(story.beat==Beat.Breathe){
            int previous=story.breath.cycles;
            story.breath.Tick(breathPressed || Input.GetKey(KeyCode.Space),Mathf.Min(dt,.1f));
            if(previous!=story.breath.cycles)Cue(bell,.4f);
            if(story.breath.Done)NextBeat();
            return;
        }
        speaking=Letters<speech.Length && story.Speaker!=story.name && story.beat!=Beat.Details;
        if(speaking && Letters-lastLetter>=4){
            lastLetter=Letters;
            Cue(click,.16f);
        }
    }

    void DrawStory()
    {
        Event e=Event.current;
        bool key=e.type==EventType.KeyDown;
        if(key && e.keyCode==KeyCode.Escape){
            e.Use();
            if(page==Page.StoryPause)page=pausedFrom;
            else if(story.beat==Beat.Profile)LeaveStory(Page.Home);
            else PauseStory();
            return;
        }
        if(page==Page.StoryPause){
            Box(-1200,-1200,4000,3400,shade);
            Center(245,213,950,105,L("STORY PAUSED|CERITA DIJEDA"),60,paper,true);
            Center(247,325,946,83,L("Leaving ends this story. Completed reports stay on this device.|Keluar akan mengakhiri cerita ini. Laporan yang sudah jadi tetap tersimpan."),23,paper);
            if(Button(320,488,351,67,L("Quit story|Keluar dari cerita"),brick,paper))LeaveStory(Page.Home);
            if(Button(758,488,351,67,L("Resume|Lanjutkan"),yellow,ink))page=pausedFrom;
            return;
        }
        if(story.beat==Beat.Profile){Profile();return;}
        Box(38,32,422,48,ink,5);
        Box(50,44,7,24,yellow);
        Label(74,32,375,48,story.Caption,21,paper);
        if(Button(1294,32,108,46,"II   Esc",ink,paper,18)){PauseStory();return;}
        switch(story.beat){
            case Beat.Invitation:Invitation();break;
            case Beat.Details:Details();break;
            case Beat.Proof:Proof();break;
            case Beat.Run:break;
            case Beat.Breathe:BreathGame();break;
            case Beat.End:Ending();break;
            default:Dialogue();break;
        }
        if(story==null)return;
        if(story.beat==Beat.Wake){
            float lid=Mathf.SmoothStep(0,417,1-Mathf.Clamp01(beatTime/1.13f));
            if(lid>0){ Box(-1200,-1200,4000,1200+lid,ink);Box(-1200,H-lid,4000,1200+lid,ink); }
        }else if(locationTime<.25f)Box(-1400,-1200,4200,3400,new Color(.04f,.11f,.13f,1-locationTime*4));
    }
    void Profile()
    {
        Header(L("STORY MODE|MODE CERITA"),L("One morning. One interview. A truly unreasonable amount of paper.|Satu pagi. Satu wawancara. Kertasnya luar biasa banyak."));
        Label(80,212,790,44,L("Your name|Namamu"),24,ink);
        story.name=InputLine(80,268,796,63,story.name,"storyName",24);
        FocusOnce("storyName");
        Label(80,370,790,46,L("Gender|Gender"),24,ink);
        var labels=story.Genders;
        for(int i=0;i<3;i++){
            bool on=story.gender==i;
            if(Button(80+270*i,431,256,60,labels[i],on?green:tea,on?paper:ink))story.gender=i;
        }
        Label(80,519,790,111,L("You can play a fictional applicant. Your name appears on the local test report. Your CV stays in this story.|Boleh pakai tokoh rekaan. Namamu tercetak di laporan tes lokal. Isi CV hanya dipakai dalam cerita."),22,grey);
        if(Button(80,677,206,57,L("Back|Kembali"),tea,ink,20,3)){LeaveStory(Page.Home);return;}
        if(story.Ready){
            if(Button(528,677,348,57,L("Begin the day|Mulai hari"),yellow,ink,24,2))NextBeat();
        }else Center(314,678,561,56,L("Enter a name and select a gender.|Isi nama dan pilih gender."),20,brick);
    }

    void Dialogue()
    {
        float y=answers==null?539:508;
        Box(74,y+7,1299,245,shade,9);
        Box(67,y,1299,245,ink,9);
        Box(67,y,9,245,story.Speaker==story.name?mint:yellow);
        Box(94,y-25,381,52,yellow,4);
        Center(103,y-25,363,52,story.Speaker,24,ink,true);
        Label(109,y+45,1200,110,speech.Substring(0,Letters),27,paper,false,TextAnchor.UpperLeft);
        if(answers!=null){
            float width=(1219-16*(answers.Length-1))/answers.Length;
            for(int i=0;i<answers.Length;i++){
                if(Button(107+i*(width+16),y+164,width,57,answers[i],i==0?yellow:paper,ink,21)){
                    NextBeat(i);return;
                }
            }
        }else{
            Label(109,y+171,680,53,L("Space   /   Continue|Spasi   /   Lanjut"),17,mint);
            if(Button(956,y+166,368,54,story.Action,yellow,ink,22,2)){NextBeat();return;}
        }
        var e=Event.current;
        bool advance=e.type==EventType.KeyDown && (e.keyCode==KeyCode.Space || e.keyCode==KeyCode.Return);
        if(advance || (e.type==EventType.MouseDown && e.button==0)){
            e.Use();
            if(Letters<speech.Length)instant=true;
            else if(answers==null)NextBeat();
        }
    }

    void Invitation()
    {
        var m=GUI.matrix;
        Rotate(-2,716,406);
        Box(351,102,751,608,shade,5);
        Box(340,90,751,608,paper,4);
        Box(340,90,751,17,orange);
        Label(389,122,440,74,"GRIM & CO.",49,ink,true);
        Label(785,130,250,56,"HR   /   704   /   09.00",22,green);
        Box(389,204,648,2,ink);
        Label(389,229,651,60,L("Dear |Yth. ")+story.name+",",27,ink);
        Label(389,306,647,173,L("Your application for Records Assistant has been shortlisted. Please attend an in-person psychological test today at 09.00 on floor 7, room 704. Bring a printed CV and your ID.|Lamaran Anda sebagai Staf Arsip lolos seleksi awal. Kami mengundang Anda untuk psikotes tatap muka hari ini pukul 09.00 di lantai 7, ruang 704. Bawa cetakan CV dan kartu identitas."),25,ink);
        Label(389,498,653,71,L("Dress code: Be yourself.\nGuntur, Head of HR|Pakaian: Jadilah diri sendiri.\nGuntur, Kepala HR"),22,green);
        GUI.matrix=m;
        if(Button(566,596,328,61,story.Action,yellow,ink,23,2))NextBeat();
    }
    void FocusOnce(string fieldName)
    {
        if(focusInput && Event.current.type==EventType.Repaint){GUI.FocusControl(fieldName);focusInput=false;}
    }
    void Details()
    {
        int i=story.field;
        Box(56,126,750,606,shade,6);
        Box(45,115,750,606,paper,6);
        Box(45,115,750,10,orange);
        Label(86,149,653,45,"BENI    /    "+(i+1)+"   "+L("of|dari")+"   6",21,green);
        Label(86,201,662,89,speech,25,ink);
        Label(86,308,655,48,story.Fields[i],26,ink,true);
        var e=Event.current;
        bool enter=e.type==EventType.KeyDown && (e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter);
        if(enter)e.Use();
        string control="field"+i;
        story.cv[i]=InputLine(86,367,665,56,story.cv[i]??"",control,40);
        FocusOnce(control);
        Label(86,442,660,41,L("Type your answer above or pick an example.|Ketik jawabanmu di atas atau pilih contoh."),19,grey);
        if(Button(86,495,323,69,story.Examples[i],tea,ink,19))story.cv[i]=story.Examples[i];
        if(Button(426,495,325,69,story.FirstJob[i],tea,ink,19))story.cv[i]=story.FirstJob[i];
        if(i>0 && Button(87,629,192,56,L("Back|Kembali"),tea,ink,19,3)){story.field--;EnterBeat();return;}
        if(!string.IsNullOrWhiteSpace(story.cv[i]) && (Button(413,629,338,56,i==5?L("Check my CV|Periksa CV"):L("Next|Lanjut"),yellow,ink,22,2)||enter))NextBeat();
    }
    void Proof()
    {
        Box(57,119,780,626,shade,4);
        Box(45,110,780,626,paper,4);
        Label(84,137,711,67,"CV    /    "+story.name,38,ink,true);
        Label(84,205,712,39,L("Records Assistant   •   Application copy|Staf Arsip   •   Salinan lamaran"),22,green);
        var fields=story.Fields;
        for(int i=0;i<6;i++){
            float y=259+i*58;
            Box(86,y,694,2,tea);
            Label(86,y+5,220,49,fields[i],19,grey);
            Label(322,y+5,453,49,story.cv[i],22,ink);
        }
        if(Button(85,641,222,57,L("Edit|Ubah"),tea,ink,21,3))NextBeat(1);
        if(Button(433,641,349,57,L("Print one copy|Cetak satu lembar"),yellow,ink,23,0))NextBeat();
    }
    void BreathGame()
    {
        var b=story.breath;
        float d=146+154*Mathf.SmoothStep(0,1,b.fill);
        Box(480,106,480,440,shade,22);
        Box(558,136,324,324,paper,162);
        Box(564,142,312,312,ink,156);
        Box(720-d/2,298-d/2,d,d,mint,d/2);
        Center(511,253,418,90,b.expanding?L("Inhale|Tarik napas"):L("Exhale|Buang napas"),32,ink,true);
        for(int i=0;i<3;i++)Box(654+i*54,486,24,24,i<b.cycles?yellow:grey,12);
        Box(157,569,1126,200,ink,10);
        Center(184,581,1070,71,L("Guide the character through three breaths. Hold Space or the button to fill the circle, then release to empty it.|Bantu tokoh bernapas tiga kali. Tahan Spasi atau tombol untuk mengisi lingkaran, lalu lepas sampai kosong."),22,paper);
        var pad=new Rect(452,673,536,68);
        var e=Event.current;
        if(e.type==EventType.MouseDown && e.button==0 && pad.Contains(e.mousePosition)){breathPressed=true;e.Use();}
        if(e.rawType==EventType.MouseUp)breathPressed=false;
        Box(pad.x,pad.y,pad.width,pad.height,b.expanding?yellow:mint,6);
        Center(pad.x,pad.y,pad.width,pad.height,b.expanding?L("HOLD|TAHAN"):L("RELEASE|LEPAS"),26,ink,true);
        if(Button(1020,683,209,47,L("Skip|Lewati"),green,paper,19))NextBeat();
    }
    void Ending()
    {
        Box(57,179,613,481,shade,8);
        Box(48,170,613,481,paper,8);
        Label(95,201,514,94,L("THE END|TAMAT"),64,ink,true);
        Label(95,316,514,114,story.T("I leave with a new contact, a receipt for one CV and no idea who owns that umbrella.","Aku pulang membawa kenalan baru dan struk cetak CV. Pemilik payung tadi masih misteri."),26,ink);
        Label(95,454,514,45,Report.Summary(test,rounds),24,green);
        if(Button(95,544,520,64,L("Review my results|Lihat hasil tes"),yellow,ink,24,2))NextBeat();
    }
}
