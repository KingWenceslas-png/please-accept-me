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
    }
}
