using UnityEngine;
using Hiring;

public sealed partial class Office
{
    Transform floorNumber;
    void FirstPerson()
    {
        // Model space is relative to the eye. The sleeve is switched when dressing.
        arm=Group("Right hand",camera.transform,.63f,-.42f,1.2f);
        for(int i=0;i<3;i++){
            var sleeve=Group("Cuff",arm,0,0,0);
            sleeves.Add(sleeve);
            Oval(sleeve,Fabrics[i],.14f,-.15f,-.47f,.4f,.42f,1.06f,0).localRotation=Quaternion.Euler(16,-14,0);
            Drum(sleeve,i==0?White:i==1?"e9852e":Gold,0,-.026f,-.12f,.42f,.14f,.41f).localRotation=Quaternion.Euler(78,-10,0);
        }
        fist=Group("Knuckles",arm,0,0,0);
        Oval(fist,Skin,0,.05f,.08f,.36f,.35f,.41f);
        for(int i=0;i<4;i++)Oval(fist,Skin,-.137f+i*.088f,.124f,.166f,.106f,.23f,.23f);
        Oval(fist,Skin,-.15f,.01f,.056f,.152f,.2f,.227f,-24);
        ticket=Group("Paper in hand",arm,-.28f,.17f,.06f);
        ticket.localRotation=Quaternion.Euler(12,0,-12);
        Part(ticket,White,0,0,0,.51f,.62f,.013f);
        Part(ticket,Rust,-.079f,.21f,-.013f,.22f,.042f,.017f);
        for(int k=0;k<6;k++)Part(ticket,Teal,-.01f,.119f-.052f*k,-.013f,.38f,.015f,.013f);
        arm.gameObject.SetActive(false);
    }
    void Frame(bool paperwork,Novel story,float time,bool speaking)
    {
        Place next=story?.Location??Place.Interview;
        bool changed=shown!=next || wasStory!=(story!=null);
        var cam=camera.transform;
        if(changed){
            if(shown.HasValue)sets[shown.Value].gameObject.SetActive(false);
            sets[next].gameObject.SetActive(true);
            shown=next;
            wasStory=story!=null;
            camera.orthographic=!wasStory;
            if(!wasStory){
                cam.localPosition=new Vector3(0,2.8f,-16);
                cam.localRotation=Quaternion.Euler(10,0,0);
                arm.gameObject.SetActive(false);
            }
        }
        float ratio=Mathf.Max(1,16f/9/camera.aspect);
        float dt=Time.unscaledDeltaTime,t=Time.unscaledTime;
        if(story==null){
            var pos=cam.localPosition;
            pos.x=Mathf.Lerp(pos.x,paperwork?-1.46f:0,1-Mathf.Exp(-10*dt));
            cam.localPosition=pos;
            camera.orthographicSize=4.05f*ratio;
            return;
        }
        camera.fieldOfView=2*Mathf.Rad2Deg*Mathf.Atan(Mathf.Tan(23*Mathf.Deg2Rad)*ratio);
        var beat=story.beat;
        float Ease(float duration)=>Mathf.SmoothStep(0,1,Mathf.Clamp01(time/duration));
        Vector3 from=new Vector3(0,4.75f,-8.65f),look=new Vector3(0,4.26f,0);
        bool reaching=false,holding=false;
        Vector3 handPos=new Vector3(.58f,-.49f,1.36f);
        nara.root.gameObject.SetActive(next==Place.Corridor);
        floorNumber.gameObject.SetActive(next==Place.Hall);
        switch(next)
        {
            case Place.Bed:
                float sit=beat==Beat.Profile?1:Ease(1.65f);
                from=new Vector3(0,2.56f+sit*1.42f,-8.25f);
                look=new Vector3(.48f*sit,Mathf.Lerp(6.1f,1.04f,sit),1);
                fan.localRotation=Quaternion.Euler(0,0,100*t);
                envelope.localPosition=new Vector3(1.7f,.05f,3.33f-1.19f*sit);
                envelope.gameObject.SetActive(true);
                break;
            case Place.Mail:
                float bend=beat==Beat.Envelope?Ease(1.02f):1;
                from=Vector3.Lerp(new Vector3(.4f,4,-2.14f),new Vector3(1.63f,2.22f,-.85f),bend);
                look=new Vector3(1.74f,1.84f-1.99f*bend,2.29f);
                fan.localRotation=Quaternion.Euler(0,0,100*t);
                envelope.localPosition=new Vector3(1.7f,.05f,2.13f);
                envelope.gameObject.SetActive(beat==Beat.Envelope);
                reaching=holding=beat==Beat.Invitation;
                break;
            case Place.Wardrobe:
                from=new Vector3(0,4.73f,-9.65f);
                look.y=3.65f;
                for(int i=0;i<3;i++)outfits[i].localRotation=Quaternion.Euler(0,5*Mathf.Sin(t+i),2*Mathf.Sin(t*1.31f+i));
                break;
            case Place.Lobby:
                float step=beat==Beat.Lobby?Ease(1.46f):1;
                from=new Vector3(-.36f+.71f*step,4.82f,-9.61f+step*2);
                look=new Vector3(0,4.4f,2);
                reaching=beat==Beat.Forgot;
                break;
            case Place.PrintShop:
                bool form=beat==Beat.Details||beat==Beat.Proof;
                from=new Vector3(form?-1.72f:0,5.19f,-8.69f);
                look=new Vector3(from.x,4.36f,0);
                if(beat==Beat.Printed){
                    from=new Vector3(-1.95f,5.2f,-7.81f);
                    look=new Vector3(-2.1f,2.99f,-2.8f);
                }
                beni.Act(t,speaking);
                float feed=Mathf.SmoothStep(.01f,1,Mathf.Clamp01((time-.32f)/.95f));
                printout.localPosition=new Vector3(0,1.15f,-1.11f);
                printout.localScale=new Vector3(1,feed,1);
                printout.gameObject.SetActive(beat==Beat.Printed);
                break;
            case Place.Hall:
                float run=beat==Beat.Run?Ease(1.39f):0;
                float exit=beat==Beat.Lift?1-Ease(1.05f):0;
                from=new Vector3(-4.45f*run,4.82f+.123f*Mathf.Sin(23*t)*run*(1-run)*4,-8.64f+6.42f*run-exit);
                look=new Vector3(-4.45f*run,4.53f,3);
                reaching=holding=true;
                if(beat==Beat.Panic)handPos.y+=.023f*Mathf.Sin(t*23);
                if(beat==Beat.Run)handPos.y+=.06f*Mathf.Sin(t*15);
                break;
            case Place.Washroom:
                from=new Vector3(0,5.22f,-6.96f);
                look=new Vector3(0,4.3f+.19f*story.breath.fill,1.43f);
                for(int i=0;i<3;i++)bathroomSigns[i].gameObject.SetActive(story.gender==i);
                tapDrop.localPosition=new Vector3(0,3.84f-.8f*Mathf.Pow(Mathf.Repeat(t,1),3),1.65f);
                break;
            case Place.Corridor:
                bool arrival=beat==Beat.Hello||beat==Beat.Outside;
                float walk=arrival?1-Ease(1.32f):0;
                from.x=(beat==Beat.Outside?2.18f:-2.18f)*walk;
                from.z=-8.67f+walk;
                if(beat==Beat.End){from.x=-2.38f;look.x=-2.38f;}
                if(beat==Beat.Introduce || beat==Beat.Advice || beat==Beat.Reply){
                    from.z=-9.33f;
                    look.x=.37f;
                }
                nara.root.localPosition=new Vector3(.21f+walk*1.53f,.064f*walk*Mathf.Sin(17*time),walk*1.91f);
                nara.Act(t,speaking);
                break;
            case Place.Door:
                float near=beat==Beat.Door?Ease(1.06f):1;
                from=new Vector3(4.26f,4.85f,-6.26f+4.55f*near);
                look=new Vector3(4.26f,4.91f,3);
                reaching=beat==Beat.Knock;
                float rap=Mathf.Pow(Mathf.Max(0,Mathf.Sin(time*22)),2)*(time<.83f?1:0);
                handPos=new Vector3(.43f,-.22f+.059f*rap,1.28f+.29f*rap);
                break;
            case Place.Interview:
                float seated=beat==Beat.Seat?Ease(1.06f):1;
                float offset=paperwork?-4.74f:0;
                from=new Vector3(3.15f+offset,3.24f-1.97f*seated,-11.94f+1.58f*seated);
                look=new Vector3(3.15f+offset,.25f,0);
                if(beat==Beat.Problem || beat==Beat.Verdict){
                    from.z+=1.08f;
                    look.y+=.28f;
                }
                break;
        }
        from.y+=.026f*Mathf.Sin(1.68f*t);
        float ease=changed?1:1-Mathf.Exp(-11*dt);
        cam.localPosition=Vector3.Lerp(cam.localPosition,from,ease);
        cam.localRotation=Quaternion.Slerp(cam.localRotation,Quaternion.LookRotation(look-from),ease);
        arm.gameObject.SetActive(reaching);
        if(reaching){
            arm.localPosition=handPos-Vector3.up*.39f*(1-Ease(.33f));
            arm.localRotation=Quaternion.Euler(0,-8,3*Mathf.Sin(t*1.88f));
            ticket.gameObject.SetActive(holding);
            for(int j=0;j<3;j++)sleeves[j].gameObject.SetActive(j==Mathf.Max(0,story.outfit));
        }
    }
}
