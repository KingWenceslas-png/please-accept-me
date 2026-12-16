using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Hiring;

public static class PracticeChecks
{
    static void Check(bool condition,string why)
    {
        if(!condition) throw new Exception(why);
    }

    [MenuItem("Interview/Run practice checks")]
    public static void Run()
    {
        var bank=Resources.Load<TextAsset>("Bank").text;
        var english=Resources.Load<TextAsset>("English").text;
        for(int seed=0;seed<30;seed++)
        for(int level=0;level<3;level++)
        foreach(bool id in new[]{false,true})
        {
            var test=new Practice(id,level,bank,english,seed);
            var sh=test.Shuffle();
            Check(sh.Distinct().Count()==4 && sh.Count(x=>x==5||x==6)==1 && !sh.Contains(8),"Shuffle");
            CheckStory(test,seed,level);
            var rounds=new List<Round>();
            for(int m=0;m<9;m++){
                var r=test.Create(m);
                rounds.Add(r);
                if(r.Speed){
                    int offset=r.Offset;
                    r.Digit((r.digits[offset]+r.digits[offset+r.Step])%10);
                    Check(r.Correct==1 && r.Answered==1,"Digit");
                    r.Tick(r.Period);
                    Check(r.interval==1 && r.cursor==(m==5?0:1),"Interval boundary");
                } else {
                    Check(r.items.Count==r.count,"Question count "+m);
                    foreach(var q in r.items){
                        if(m==7)continue;
                        Check(q.options.Distinct().Count()==q.options.Length,"Duplicate choices "+q.prompt+" "+q.diagram);
                        q.answer=m==8?q.reverse?0:4:q.key;
                    }
                    if(m==7){
                        r.Associate("word"); r.Tick(r.Period); Check(r.index==2 && r.Answered==1,"Word deadline");
                    }
                    else if(m==8) Check(Enumerable.Range(0,5).All(i=>r.Trait(i)==5),"Reverse scoring");
                    else Check(r.Correct==r.count,"Score");
                }
                r.Tick(r.seconds);
                Check(r.Done,"Timeout");
            }
            if(seed==0)Report.Save("Builds/Checks",test,"QA (sample)",rounds);
        }
        Debug.Log("PASS: 1,620 module runs, timing, scoring, shuffling and six PDF exports.");
        Debug.Log("PASS: 180 story runs including profile, edits, outfit, replies, breathing, mixed tests and results.");
    }

    static void CheckStory(Practice test,int seed,int gender)
    {
        var story=new Novel(test.indonesian);
        story.Step();
        Check(story.beat==Beat.Profile,"Blank profile");
        story.name="  Lia | Test  ";
        story.gender=gender;
        bool edited=false;
        int outfit=seed%3;
        for(int n=0;n<70 && story.beat!=Beat.End;n++){
            Check(!string.IsNullOrEmpty(story.Caption),"Location");
            string text=story.Text;
            if(story.Replies!=null)Check(story.Replies.All(s=>s.Length>0),"Dialogue reply");
            switch(story.beat){
                case Beat.Dress:story.Step(outfit);break;
                case Beat.Details:
                    if(!edited){
                        int before=story.field;
                        story.Step();
                        Check(before==story.field && story.beat==Beat.Details,"Empty CV entry");
                    }
                    story.cv[story.field]=(edited?story.FirstJob:story.Examples)[story.field];
                    story.Step();break;
                case Beat.Proof:story.Step(edited?0:1);edited=true;break;
                case Beat.Breathe:
                    var b=story.breath;
                    b.Tick(false,1);
                    Check(b.fill==0,"Idle breath");
                    for(int j=0;j<3;j++){
                        b.Tick(true,2.5f);b.Tick(true,1);
                        Check(!b.expanding && b.fill==1,"Hold until release");
                        b.Tick(false,3.1f);
                    }
                    Check(b.Done && b.fill==0,"Breath cycle");story.Step();break;
                case Beat.Resume:Check(text.Contains(story.FirstJob[4]),"CV remembered");story.Step();break;
                case Beat.Exam:
                    var pack=test.StoryExam();
                    Check(pack.Count==4 && pack.Select(r=>r.id).Distinct().Count()==4 &&
                        pack.Count(r=>r.Speed)==1 && pack.Select(r=>r.difficulty).Distinct().Count()==3,"Exam shuffle");
                    foreach(var r in pack){
                        Check(r.count==Practice.Counts[r.id,r.difficulty] && r.seconds==Practice.Seconds[r.id,r.difficulty],"Story schedule");
                        if(seed%2==0 && r.id<5)foreach(var q in r.items)q.answer=q.key;
                    }
                    story.Score(test,pack);
                    Check(story.total>0 && story.correct==(seed%2==0?story.total:0),"Actual results");break;
                default:story.Step(story.Replies==null?0:seed%story.Replies.Length);break;
            }
        }
        Check(story.beat==Beat.End && story.outfit==outfit && story.name=="Lia | Test" && edited,"Complete story");
    }
}
