#if INTERVIEW_PREVIEW
using UnityEngine;
using System.Collections;
using System.IO;

public sealed partial class Interview
{
    IEnumerator Start()
    {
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
        Application.Quit();
    }
}
#endif
