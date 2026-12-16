using System.Collections.Generic;
using UnityEngine;
using Hiring;

public sealed partial class Office
{
    // The sets share an origin and a single eye camera. Only the current set renders.
    readonly Dictionary<Place,Transform> sets=new Dictionary<Place,Transform>();
    readonly List<Transform> outfits=new List<Transform>();
    readonly List<Transform> sleeves=new List<Transform>();
    readonly List<Transform> bathroomSigns=new List<Transform>();
    Transform mouth, envelope, printout, fist, fan, arm, ticket, tapDrop;
    readonly Font face=Resources.Load<Font>("Anton");
    Place? shown;
    bool wasStory;
    const string White="fff4d9", Navy="2d4566", Aqua="36ada1", Plum="63384b";
    static readonly string[] Fabrics={Navy,"ffb52e","d74435"};

    Transform Sign(Transform p,string label,float x,float y,float z,float height,string color)
    {
        var t=Group(label,p,x,y,z);
        var letters=t.gameObject.AddComponent<TextMesh>();
        letters.font=face;letters.fontSize=80;letters.characterSize=height/8;
        letters.anchor=TextAnchor.MiddleCenter;letters.alignment=TextAlignment.Center;
        letters.text=label;
        ColorUtility.TryParseHtmlString("#"+color,out var tint);
        letters.color=tint;
        t.GetComponent<MeshRenderer>().sharedMaterial=face.material;
        return t;
    }
    Transform BoxSet(Transform parent,Place location,string wall,string floor)
    {
        Transform p=Group(location.ToString(),parent,0,0,0);
        sets[location]=p;
        Part(p,wall,0,4.7f,4,25,9.6f,.24f);
        Part(p,floor,0,-.12f,-3,25,.24f,15);
        Part(p,White,0,9.36f,0,25,.2f,22);
        for(int j=-1;j<=1;j+=2){
            Part(p,wall,10*j,4.5f,-3,.25f,10,15);
            Part(p,Dark,9.87f*j,.36f,-3,.18f,.66f,15);
            Part(p,"ffedc800",5*j,9.18f,-1,1.3f,.08f,7);
        }
        Part(p,Dark,0,.26f,3.79f,23,.5f,.14f);
        for(int i=-10;i<=10;i+=2){
            Part(p,"544848",i,.006f,-3,.024f,.01f,14);
            Part(p,"544848",0,.006f,i,23,.01f,.024f);
        }
        p.gameObject.SetActive(false);
        return p;
    }
    void BuildScenes(Transform parent)
    {
        sets[Place.Interview]=room;
        var home=BoxSet(parent,Place.Bed,"ba7759","ac694b");
        sets[Place.Mail]=home;
        Apartment(home);
        Closet(BoxSet(parent,Place.Wardrobe,"845048","b27753"));
        Atrium(BoxSet(parent,Place.Lobby,"246765","c89973"));
        CopyShop(BoxSet(parent,Place.PrintShop,"54aa9c","b77955"));
        var hall=BoxSet(parent,Place.Hall,"5b9786","dcb57e");
        sets[Place.Door]=sets[Place.Corridor]=hall;
        Passage(hall);
        Bathroom(BoxSet(parent,Place.Washroom,"c6dbce","72a99d"));
        FirstPerson();
    }

    void Plant(Transform p,float x,float z,float scale=1)
    {
        var pot=Group("Overwatered",p,x,0,z);
        pot.localScale=Vector3.one*scale;
        Oval(pot,"503838",0,.02f,0,2.3f,.04f,1.9f);
        Drum(pot,"b3452d",0,.71f,0,1.43f,1.42f,1.43f);
        Drum(pot,"ed7042",0,1.36f,0,1.64f,.31f,1.64f);
        Drum(pot,Hair,0,1.52f,0,1.48f,.06f,1.48f);
        for(int i=-4;i<=4;i++){
            float a=i*16;
            Oval(pot,i%2==0?"2f8055":"8fb851",i*.254f,2.81f-.05f*i*i,.21f*Mathf.Sin(i*2),.69f,3.45f,.39f,-a);
        }
    }
    void DoorFrame(Transform p,float x,string color)
    {
        Part(p,Dark,x,3.58f,3.64f,4.28f,7.36f,.42f);
        Part(p,Gold,x,3.53f,3.38f,3.98f,7.07f,.14f);
        Part(p,color,x,3.55f,3.26f,3.84f,6.92f,.19f);
        for(int j=0;j<2;j++)
            Part(p,"522f2a",x,1.66f+3.31f*j,3.15f,3.28f,2.7f,.08f);
        for(int j=0;j<2;j++)
            Part(p,color,x,1.66f+3.31f*j,3.08f,3.14f,2.56f,.08f);
        Drum(p,Gold,x+1.47f,3.24f,2.98f,.51f,.28f,.51f).localRotation=Quaternion.Euler(90,0,0);
        Oval(p,Gold,x+1.47f,3.24f,2.77f,.4f,.42f,.4f);
    }
    void Blinds(Transform p,float x,float y,float w)
    {
        Part(p,Dark,x,y,3.7f,w+.3f,4.93f,.24f);
        Part(p,"ffdfa600",x,y,3.52f,w,4.64f,.1f);
        for(int i=0;i<10;i++)
            Part(p,"e4bd82",x,y+2.07f-i*.46f,3.34f,w,.29f,.14f).localRotation=Quaternion.Euler(27,0,0);
        for(int s=-1;s<=1;s+=2)Part(p,Hair,x+s*.4f*w,y,3.2f,.04f,4.7f,.04f);
        Part(p,"6c4034",x,y-2.49f,3.34f,w+.62f,.24f,1);
    }

    void Apartment(Transform p)
    {
        DoorFrame(p,1.75f,"a84b36");
        Sign(p,"12 B",1.75f,5.3f,2.98f,.62f,Cream);
        Part(p,"fff89700",1.75f,.095f,3.01f,3.77f,.15f,.1f);
        envelope=Group("The invitation",p,1.7f,.05f,2.26f);
        envelope.localRotation=Quaternion.Euler(0,-13,0);
        Part(envelope,White,0,0,0,1.92f,.05f,1.08f);
        foreach(int s in new[]{-1,1})
            Part(envelope,"a87052",.48f*s,.033f,.19f,1.06f,.01f,.038f).localRotation=Quaternion.Euler(0,-s*25,0);
        Drum(envelope,Rust,0,.06f,0,.34f,.06f,.34f);
        Blinds(p,-4.09f,5.38f,5.74f);
        Part(p,"704338",-4,1.13f,1.84f,5,2.18f,2.16f);
        for(int i=0;i<2;i++){
            Part(p,"b77144",-4,.64f+i, .72f,4.84f,.89f,.18f);
            Part(p,Gold,-4,.64f+i,.59f,.53f,.11f,.19f);
        }
        for(int i=0;i<4;i++)Part(p,i%2==0?Plum:Aqua,-5.3f,2.34f+.21f*i,1.51f,1.68f,.2f,1.11f);
        Drum(p,Dark,-2.92f,2.31f,1.28f,1.24f,.13f,1.24f);
        Part(p,Gold,-2.92f,2.83f,1.4f,.15f,1.1f,.13f);
        fan=Group("Fan",p,-2.92f,3.87f,1.37f);
        for(int i=0;i<3;i++){
            float a=i*120*Mathf.Deg2Rad;
            Oval(fan,Aqua,Mathf.Cos(a)*.62f,Mathf.Sin(a)*.62f,0,1.23f,.54f,.2f,120*i+18);
        }
        Oval(fan,Gold,0,0,-.12f,.5f,.5f,.34f);
        Plant(p,5.55f,1.43f,1.07f);
        Part(p,Plum,0,.65f,-5.53f,5.2f,1.27f,5.99f);
        Part(p,White,0,1.26f,-5.53f,5.24f,.45f,5.99f);
        Part(p,"468a88",0,1.56f,-5.42f,5.39f,.45f,5.89f);
        for(int i=-3;i<=3;i++){
            Part(p,"6eaea2",i*.74f,1.79f,-5.42f,.096f,.03f,5.9f);
            Part(p,"669991",0,1.8f,-5.42f+i*.7f,5.4f,.03f,.065f);
        }
        for(int s=-1;s<=1;s+=2){
            Oval(p,"4b817d",s*.73f,1.68f,-4.62f,1.58f,1.13f,3.48f);
            Oval(p,"ffe6cb",s*.71f,2.09f,-3.27f,.75f,.62f,1.12f,-s*8);
            Oval(p,"dc664f",s*.71f,2.17f,-2.98f,.77f,.58f,.6f);
        }
    }

    void Closet(Transform p)
    {
        Part(p,"522d2e",0,4.5f,2,14.86f,9,.4f);
        for(int j=-1;j<=1;j++)
        {
            float x=j*4.24f;
            Part(p,"885040",x,4.52f,1.7f,4.04f,8.47f,.38f);
            Part(p,Gold,x,7.19f,.43f,4.23f,.11f,.16f);
            var g=Group("Outfit "+j,p,x,5.09f,.15f);
            outfits.Add(g);
            string fabric=Fabrics[j+1];
            Part(g,Gold,0,1.75f,.08f,.095f,.76f,.15f);
            foreach(int s in new[]{-1,1})
                Part(g,Cream,s*.66f,1.29f,0,1.61f,.13f,.17f,-21*s);
            Part(g,fabric,0,-.27f,0,2.57f,3.36f,.61f);
            foreach(int s in new[]{-1,1}){
                Part(g,fabric,1.43f*s,j==1?.6f:-.17f,0,.72f,j==1?1.53f:3.05f,.7f,s*13);
                Part(g,White,.29f*s,1.11f,-.41f,.54f,.83f,.14f,-s*36);
                if(j<1)Part(g,j<0?"415f85":"ee8e2b",.64f*s,.52f,-.47f,.37f,1.67f,.19f,-s*25);
            }
            for(int k=0;k<4;k++)Oval(g,Cream,0,.49f-.58f*k,-.36f,.108f,.108f,.12f);
            if(j<0){
                Part(g,Rust,0,.78f,-.55f,.31f,.31f,.11f,45);
                Part(g,Rust,0,.34f,-.55f,.25f,.7f,.12f);
            }
            if(j==0)for(int s=-1;s<=1;s+=2)Part(g,"ee8e2b",.77f*s,-1.17f,-.38f,.68f,.65f,.14f);
            if(j==1)for(int k=0;k<8;k++){
                float x1=(k%2==0?1:-1)*(.65f+.24f*Mathf.Sin(k)),y=.45f-.61f*(k/2);
                Oval(g,"ffd446",x1,y,-.42f,.17f,.37f,.08f,32);
                Part(g,"78b53f",x1-.096f,y+.18f,-.44f,.19f,.09f,.04f,32);
            }
        }
    }
    void Atrium(Transform p)
    {
        for(int i=-9;i<10;i++)
            Part(p,"477f71",i,4.3f,3.79f,.092f,9,.08f);
        Part(p,Dark,3.52f,3.32f,3.45f,5.51f,6.69f,.42f);
        for(int s=-1;s<=1;s+=2){
            Part(p,"8b9d94",3.52f+s*1.21f,3.21f,3.13f,2.39f,6.37f,.28f);
            Part(p,"b6beb0",3.52f+s*1.21f,3.21f,2.96f,.17f,6.37f,.04f);
        }
        Part(p,Dark,3.52f,7.27f,3.2f,1.67f,.87f,.33f);
        Sign(p,"07",3.52f,7.27f,2.99f,.55f,Gold);
        Sign(p,"GRIM & CO.",-3.52f,5.84f,3.45f,1.18f,Cream);
        Part(p,Gold,-3.52f,4.88f,3.47f,5.77f,.07f,.08f);
        Part(p,"653a35",-3,1.46f,-.4f,8,2.92f,2);
        for(int j=0;j<17;j++)Part(p,"a56040",-6.87f+.48f*j,1.44f,-1.48f,.19f,2.8f,.19f);
        Part(p,White,-3,3,-.45f,8.31f,.28f,2.4f);
        Part(p,Ink,-3.4f,3.75f,-.32f,2.2f,1.25f,.26f);
        Part(p,Gold,-3.4f,3.77f,-.51f,.44f,.44f,.05f,45);
        Plant(p,6.6f,1.3f,1.27f);
        Plant(p,-6.97f,1.2f);
    }
}
