#if INTERVIEW_PREVIEW
using Hiring;
using UnityEngine;
using System.Collections;
using System.IO;

public sealed partial class Interview
{
    IEnumerator Start()
    {
        Debug.Log("Preview game version "+Application.version);
        Application.runInBackground=true;
        string path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../Checks"));
        Directory.CreateDirectory(path);
        bahasa=false; Refresh();
        yield return new WaitForSeconds(1);
        IEnumerator Capture(string name){
            yield return new WaitForEndOfFrame();
            var image=ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(path,name+".png"),image.EncodeToPNG());
            Destroy(image);
        }
        yield return Capture("Home");
        page=Page.Plan;
        yield return new WaitForSeconds(.8f);
        yield return Capture("Plan");
        pack=new System.Collections.Generic.List<int>{0,1,2,3,4,5,6,7,8};
        Begin();
        yield return Capture("Brief");
        foreach(var round in rounds){
            if(current!=round || page!=Page.Brief)throw new System.Exception("Section order");
            Resume();
            yield return Capture("Play"+current.id);
            if(current.Speed){
                current.Digit(2);current.Tick(current.Period);current.Digit(1);
            }
            else if(current.id==7){
                word="paper";SendWord();
            }
            else{
                Choose(0);
                if(current.id==4) {
                    for(int i=0;i<current.count;i++){
                        current.index=i;
                        yield return Capture("Spatial"+current.items[i].diagram[0]);
                    }
                }
            }
            int expected=current.Speed?2:1;
            if(current.Answered!=expected)
                throw new System.Exception($"{test.Name(current.id)} expected {expected} entries, recorded {current.Answered}");
            Finish();
        }
        if(page!=Page.Results || !File.Exists(file))throw new System.Exception("Report missing");
        yield return Capture("Results");
        current=rounds[4];
        current.index=current.items.FindIndex(q=>q.diagram[0]=='T');
        var question=current.items[current.index];
        question.answer=(question.key+1)%4;
        page=Page.Review;
        yield return Capture("Review");
        bahasa=true;Refresh();Begin();
        current=rounds[2];Resume();
        yield return Capture("Reading");
        page=Page.Plan;
        yield return Capture("PlanID");
        Debug.Log("PASS: Windows preview completed all nine sections.");
        foreach(bool id in new[]{false,true}){
            bahasa=id;Refresh();
            string prefix=id?"ID-":"EN-";
            StartStory();
            yield return new WaitForSeconds(.37f);
            yield return Capture(prefix+"Profile");
            story.gender=id?1:0;
            story.name=id?"Reza":"Nadia";
            for(int step=0;step<64 && story!=null;step++){
                if(page==Page.Brief){
                    if(section==0){
                        yield return new WaitForSeconds(.63f);
                        yield return Capture(prefix+"Exam");
                    }
                    Resume();
                    if(current.Speed)current.Digit(4);
                    else if(current.id==7){word="desk";SendWord();}
                    else Choose(0);
                    Finish();
                    continue;
                }
                if(page!=Page.Story)throw new System.Exception("Unexpected story page "+page);
                Beat b=story.beat;
                if(b==Beat.Run){
                    yield return new WaitForSeconds(1.65f);
                    if(story.beat!=Beat.Breathe)throw new System.Exception("Restroom transition");
                    continue;
                }
                if(b==Beat.Details)story.cv[story.field]=story.Examples[story.field];
                if(b==Beat.Breathe)story.breath.Tick(true,1.5f);
                instant=true;
                if(b!=Beat.Details || story.field==0){
                    beatTime=b==Beat.Knock?.4f:2;
                    locationTime=1;
                    yield return new WaitForSeconds(.43f);
                    yield return Capture(prefix+b);
                }
                if(b==Beat.Breathe){
                    if(id){NextBeat();continue;}
                    if(page==Page.StoryPause)page=pausedFrom;
                    PauseStory();
                    var frozen=story.breath.fill;
                    yield return new WaitForSeconds(.12f);
                    if(story.breath.fill!=frozen)throw new System.Exception("Pause");
                    page=pausedFrom;
                    float deadline=Time.realtimeSinceStartup+36;
                    float nextTrace=0;
                    while(story.beat==Beat.Breathe && Time.realtimeSinceStartup<deadline){
                        if(page==Page.StoryPause){
                            Debug.Log("Preview resuming after window focus loss.");
                            page=pausedFrom;
                        }
                        if(Time.realtimeSinceStartup>=nextTrace){
                            Debug.Log($"Breathing check {page} / {story.breath.cycles} / {story.breath.fill:0.00} / expanding {story.breath.expanding}");
                            nextTrace=Time.realtimeSinceStartup+2;
                        }
                        breathPressed=story.breath.expanding;
                        yield return null;
                    }
                    if(!story.breath.Done || story.beat!=Beat.Recovered)
                        throw new System.Exception($"Breathing stopped at {page}, {story.beat}, {story.breath.cycles}, {story.breath.fill}");
                    Debug.Log("PASS: Three real-time breathing cycles and pause / resume.");
                    continue;
                }
                NextBeat(b==Beat.Dress?(id?1:2):answers==null?0:id?1:0);
            }
            if(page!=Page.Results || story!=null || !File.Exists(file))throw new System.Exception("Story ending");
            yield return Capture(prefix+"Complete");
        }
        Debug.Log("PASS: Windows story walkthroughs, English and Indonesian.");
        Application.Quit();
    }
}
#endif
