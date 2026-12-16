using System.Collections.Generic;
using UnityEngine;

// Dimensions are in metres in the orthographic stage. Every face has a flat normal.
public sealed class Office
{
    readonly Dictionary<string,Material> paints = new Dictionary<string,Material>();
    readonly Dictionary<string,Mesh> forms = new Dictionary<string,Mesh>();
    readonly Shader shader = Resources.Load<Shader>("Office");
    readonly Transform room, head, hand;
    readonly List<Transform> eyes = new List<Transform>();
    readonly Camera camera;
    float hit=-5;
    const string Ink="192632", Hair="342127", Skin="f4a06d", Pink="de7058", Cream="ffe8ac",
        Shirt="89bdb3", Rust="e44e33", Teal="246061", Gold="ffc251", Dark="182c32";

    Transform Group(string name,Transform parent,float x,float y,float z)
    {
        Transform t=new GameObject(name).transform;
        t.SetParent(parent,false);
        t.localPosition=new Vector3(x,y,z);
        return t;
    }

    Mesh Form(string kind,int sides)
    {
        string id=kind+sides;
        if(forms.TryGetValue(id,out var mesh)) return mesh;
        mesh=new Mesh{name=id};
        var points=new List<Vector3>();
        // Stacked polygon rings. Add independent triangles so edges stay hard.
        int rows=kind=="oval"?8:3;
        Vector3 Point(int i,int j)
        {
            float a=Mathf.PI*2*i/sides+(sides==4?Mathf.PI/4:0);
            float t=(float)j/rows;
            float y=kind=="oval"?-Mathf.Cos(t*Mathf.PI):j<2?-1:1;
            float radius=kind=="oval"?Mathf.Sin(t*Mathf.PI):j==0||j==3?0:kind=="cone"&&j==2?.47f:1;
            if(sides==4) radius*=1.414214f;
            return .5f*new Vector3(Mathf.Cos(a)*radius,y,Mathf.Sin(a)*radius);
        }
        for(int i=0;i<sides;i++)
        for(int j=0;j<rows;j++)
        {
            var a=Point(i,j);var b=Point(i,j+1);var c=Point(i+1,j+1);var d=Point(i+1,j);
            if(j<rows-1) points.AddRange(new[]{a,b,c});
            if(j>0) points.AddRange(new[]{a,c,d});
        }
        int[] tris=new int[points.Count];
        for(int i=0;i<tris.Length;i++) tris[i]=i;
        mesh.SetVertices(points);
        mesh.triangles=tris;
        mesh.RecalculateNormals();
        forms[id]=mesh;
        return mesh;
    }

    Transform Part(Transform p,string color,float x,float y,float z,float w,float h,float d,
        float tilt=0,string shape="box",int sides=4)
    {
        var t=Group(shape,p,x,y,z);
        t.localScale=new Vector3(w,h,d);
        t.localRotation=Quaternion.Euler(0,0,tilt);
        if(!paints.TryGetValue(color,out var mat))
        {
            ColorUtility.TryParseHtmlString("#"+color,out Color tint);
            mat=new Material(shader){color=tint,name=color,enableInstancing=true};
            paints[color]=mat;
        }
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=Form(shape,sides);
        t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;
        return t;
    }
    Transform Oval(Transform p,string c,float x,float y,float z,float w,float h,float d,float tilt=0)
        => Part(p,c,x,y,z,w,h,d,tilt,"oval",12);
    Transform Drum(Transform p,string c,float x,float y,float z,float w,float h,float d,float tilt=0)
        => Part(p,c,x,y,z,w,h,d,tilt,"tube",16);

    public Office(Transform parent)
    {
        room=Group("Personnel department",parent,0,0,0);
        camera=Group("Interview camera",room,0,2.8f,-16).gameObject.AddComponent<Camera>();
        camera.transform.rotation=Quaternion.Euler(10,0,0);
        camera.gameObject.AddComponent<AudioListener>();
        camera.orthographic=true;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(.06f,.12f,.13f);
        Backdrop();

        var man=Group("Mr. Guntur",room,3.15f,0,0);
        Part(man,"173434",0,-1.03f,.95f,4.24f,3.77f,.4f);
        Part(man,"315659",0,-1.12f,.81f,4.07f,3.59f,.32f);
        Oval(man,Shirt,0,-1.62f,0,3.95f,2.82f,1.85f);
        Drum(man,Skin,0,-.21f,0,.97f,1.5f,.9f);
        foreach(int s in new[]{-1,1})
        {
            Oval(man,Shirt,1.64f*s,-1.36f,-.09f,1.08f,1.95f,1.37f,24*s);
            Part(man,Ink,1.09f*s,-1.4f,-.78f,.32f,1.94f,.16f,-10*s);
            Part(man,Gold,1.12f*s,-1.49f,-.88f,.35f,.19f,.06f,-10*s);
            Part(man,"ceece0",.41f*s,-.65f,-.86f,.55f,.75f,.13f,-31*s);
        }
        Part(man,"9e322a",0,-1.57f,-1.03f,.47f,1.52f,.12f,-4);
        for(int i=0;i<3;i++) Part(man,"f2854e",0,-1.21f-i*.38f,-1.103f,.48f,.11f,.02f,22);
        Part(man,Rust,0,-.86f,-1.03f,.43f,.43f,.27f,45);
        head=Group("Head",man,0,1.16f,-.13f);
        Oval(head,Skin,0,.25f,0,2.69f,3.21f,2.15f);
        Oval(head,Skin,0,-.58f,-.22f,2.55f,1.81f,1.96f);
        Oval(head,"d87e56",0,-1.11f,-.34f,1.75f,.9f,1.44f);
        Oval(head,Skin,0,-1.05f,-.44f,1.8f,.8f,1.53f);
        for(int i=0;i<3;i++)
            Oval(head,Hair,-.44f+i*.22f,1.83f+i*.03f,.02f,.11f,.68f,.18f,55-i*11);
        foreach(int s in new[]{-1,1})
        {
            Oval(head,Pink,1.32f*s,-.07f,0,.68f,1.09f,.55f,s*-17);
            Oval(head,"a64031",1.43f*s,-.08f,-.23f,.28f,.57f,.16f,s*-19);
            Oval(head,Hair,1.2f*s,.63f,.11f,.41f,1.16f,1.13f,s*13);
            Oval(head,Hair,1.04f*s,1.05f,.14f,.52f,1.02f,.96f,s*34);
            Oval(head,"c06449",.57f*s,.14f,-.89f,1.13f,1.08f,.58f);
            var eye=Group("Blink",head,.57f*s,.25f,-.99f);
            eyes.Add(eye);
            Oval(eye,"fff4d7",0,0,0,1.04f,.95f,.72f);
            Oval(eye,Ink,-.09f*s,-.036f,-.34f,.24f,.32f,.1f);
            Oval(eye,"fffce7",-.09f*s-.035f,.043f,-.39f,.067f,.078f,.035f);
            Part(head,Hair,.57f*s,.82f+(s==1?.13f:0),-1,.93f,.19f,.25f,s==1?17:-6);
            Oval(head,Pink,.9f*s,-.35f,-.95f,.48f,.23f,.12f);
            Oval(head,Hair,.34f*s,-.59f,-1.29f,.93f,.32f,.29f,-s*13);
            for(int j=0;j<3;j++) Oval(head,"a9553d",s*(.74f+j*.1f),-.73f+j*.072f,-1.02f,.044f,.066f,.052f);
        }
        Oval(head,Hair,0,-.86f,-1.21f,.92f,.29f,.13f,-5);
        Part(head,"fff6da",.08f,-.82f,-1.286f,.52f,.115f,.025f,-5);
        Oval(head,"ff8959",0,-.12f,-1.35f,.73f,.92f,.81f);
        Oval(head,"ffbd7f",-.11f,.016f,-1.727f,.19f,.12f,.03f);
        Desk();
        for(int s=-1;s<=1;s+=2)
        {
            Oval(man,Shirt,s*1.81f,-1.93f,-1.15f,.98f,.87f,2.02f);
            Drum(man,"cde7d8",s*1.79f,-1.9f,-1.91f,.97f,.38f,.82f).localRotation=Quaternion.Euler(90,0,0);
        }
        Oval(man,Skin,1.62f,-2.02f,-2.49f,1.14f,.65f,1.13f);
        for(int j=0;j<4;j++) Oval(man,Skin,1.22f+.25f*j,-2.08f,-2.94f,.25f,.42f,.77f);
        hand=Group("Approval pending",man,-1.7f,-1.87f,-2.61f);
        Oval(hand,Skin,0,.04f,0,1.08f,.79f,1.07f);
        Part(hand,Hair,0,-.39f,-.45f,1.18f,.2f,.68f);
        Part(hand,Rust,0,-.51f,-.45f,1.07f,.065f,.59f);
        Drum(hand,"b83723",0,.1f,-.45f,.42f,.95f,.42f);
        Oval(hand,Rust,0,.59f,-.45f,.81f,.56f,.73f);
        for(int j=0;j<3;j++) Oval(hand,Skin,-.17f,.2f-j*.16f,-.65f,.69f,.21f,.32f);
        Animate();
    }

    void Backdrop()
    {
        Part(room,"316361",0,0,5,26,14,.24f);
        for(int i=-10;i<=10;i++) Part(room,"295452",i,-1.1f,4.85f,.043f,10,.07f);
        Part(room,Dark,4.21f,1.08f,4.5f,5.26f,5.62f,.28f);
        Part(room,"ffdd8d00",4.21f,1.08f,4.3f,4.91f,5.33f,.1f);
        for(int i=0;i<14;i++)
            Part(room,"689888",4.2f,3.58f-i*.39f,4.1f,5.04f,.24f,.18f).localRotation=Quaternion.Euler(-22,0,0);
        foreach(float x in new[]{2.05f,6.39f}) Part(room,Dark,x,1.1f,3.9f,.04f,5.28f,.04f);
        Part(room,"b79060",4.2f,-1.67f,4,5.52f,.18f,.65f);
        var clock=Group("Always five to five",room,.33f,2.01f,3.96f);
        Drum(clock,Dark,0,0,0,1.66f,.24f,1.66f).localRotation=Quaternion.Euler(90,0,0);
        Drum(clock,Cream,0,0,-.14f,1.45f,.08f,1.45f).localRotation=Quaternion.Euler(90,0,0);
        for(int i=0;i<12;i++){
            float a=i*Mathf.PI/6;
            Part(clock,Ink,Mathf.Sin(a)*.61f,Mathf.Cos(a)*.61f,-.2f,.045f,.12f,.03f,-i*30);
        }
        Part(clock,Ink,-.13f,.224f,-.23f,.057f,.57f,.04f,30);
        Part(clock,Ink,.14f,-.11f,-.235f,.08f,.41f,.04f,52);
        Oval(clock,Rust,0,0,-.27f,.15f,.15f,.08f);
        for(int k=0;k<2;k++){
            float x=k==0?-1.94f:-4.8f;
            Part(room,"203838",x,-1.1f,3.4f,2.74f,5.4f,1.83f);
            for(int i=0;i<4;i++){
                float y=.82f-i*1.27f;
                Part(room,"47635a",x,y,2.43f,2.54f,1.18f,.15f);
                Part(room,Dark,x,y,2.27f,.87f,.37f,.14f);
                Part(room,Cream,x,y,2.18f,.69f,.2f,.04f);
                Part(room,Dark,x,y-.37f,2.16f,.85f,.11f,.17f);
            }
        }
        for(int j=0;j<6;j++)
            Part(room,j%2==0?"b65538":"b08d51",-2+j*.22f,2.13f,3,.2f,1.08f,1,-4);
        for(int j=-3;j<=3;j++){
            Part(room,j%2==0?"307851":"68994e",6.57f+j*.22f,-.16f-Mathf.Abs(j)*.25f,2.2f+j*.13f,.4f,3.42f,.51f,-j*19,"oval",5);
        }
    }

    void Desk()
    {
        Part(room,"713925",0,-3.36f,-1.63f,22,2.03f,8.78f);
        Part(room,"ae6640",0,-2.43f,-1.63f,22,.21f,8.89f);
        Part(room,"e49a54",0,-2.52f,-6.11f,22,.06f,.12f);
        Part(room,"194443",3,-2.3f,-3.2f,6.3f,.05f,4.2f);
        Part(room,"3b7167",3,-2.26f,-3.2f,6.21f,.042f,4.1f);
        Part(room,Gold,2.55f,-2.21f,-3.42f,3.25f,.08f,2.64f).localRotation=Quaternion.Euler(0,7,0);
        Part(room,"ffeed5",2.6f,-2.15f,-3.45f,2.99f,.05f,2.56f);
        for(int i=0;i<6;i++) Part(room,"826d56",2.84f,-2.113f,-3.21f-i*.21f,i==5?1:1.85f,.015f,.066f);
        for(int j=0;j<14;j++) {
            Part(room,j%4==0?"e99b3f":"e9dab0",-.55f,-2.29f+j*.106f,-2.75f,1.95f,.098f,2.48f)
                .localRotation=Quaternion.Euler(0,Mathf.Sin(j*4)*8,0);
        }
        Drum(room,"f3bb59",6.07f,-1.67f,-3.85f,1.03f,1.31f,1.03f);
        Drum(room,Cream,6.07f,-1,-3.85f,1.07f,.09f,1.07f);
        Drum(room,"432523",6.07f,-.948f,-3.85f,.88f,.02f,.88f);
        Part(room,Gold,6.8f,-1.59f,-3.85f,.18f,.72f,.19f);
        for(int i=-1;i<=1;i+=2) {
            Part(room,Gold,6.54f,-1.59f+i*.31f,-3.85f,.5f,.15f,.18f);
            Part(room,Ink,6.07f+i*.17f,-1.48f,-4.35f,.065f,.14f,.062f);
            Part(room,Ink,6.07f+i*.12f,-1.82f,-4.35f,.29f,.06f,.05f,i*20);
        }
    }

    public void Stamp()=>hit=Time.unscaledTime;
    public void Animate(bool paperwork=false)
    {
        var pos=camera.transform.localPosition;
        pos.x=Mathf.Lerp(pos.x,paperwork?-1.46f:0,1-Mathf.Exp(-10*Time.unscaledDeltaTime));
        camera.transform.localPosition=pos;
        camera.orthographicSize=4.05f*Mathf.Max(1,16f/9/camera.aspect);
        float t=Time.unscaledTime;
        float blink=Mathf.Clamp01(Mathf.Abs(Mathf.Repeat(t,4.1f)-3.6f)*10);
        foreach(var e in eyes) e.localScale=new Vector3(1,.06f+.94f*blink,1);
        float press=Mathf.Exp(-Mathf.Pow((t-hit-.22f)*10,2));
        head.localRotation=Quaternion.Euler(2+Mathf.Sin(t*1.5f)*2+press*9,9+4*Mathf.Sin(t*.8f),-3+2*Mathf.Sin(t*1.1f));
        hand.localPosition=new Vector3(-1.7f,-1.24f+.066f*Mathf.Sin(2*t)-press*.34f,-2.61f);
    }
}
