using UnityEngine;

public sealed partial class Office
{
    sealed class Actor
    {
        public Transform root,head,mouth,elbow;
        public Transform[] eyes=new Transform[2];
        public void Act(float t,bool speaking)
        {
            float blink=Mathf.Clamp01(Mathf.Abs(Mathf.Repeat(t,3.7f)-3.1f)*11);
            foreach(var eye in eyes)eye.localScale=new Vector3(1,.07f+.93f*blink,1);
            float talk=speaking?Mathf.Abs(Mathf.Sin(t*14)):0;
            mouth.localScale=new Vector3(.57f,.11f+.23f*talk,.12f);
            head.localRotation=Quaternion.Euler(2.1f*Mathf.Sin(2*t)+talk*4,5+4*Mathf.Sin(t),3*Mathf.Sin(t*1.3f));
            elbow.localRotation=Quaternion.Euler(-27-(speaking?32+15*Mathf.Sin(4*t):0),4,15);
        }
    }
    Actor beni,nara;
    Actor Person(Transform p,bool hr)
    {
        var a=new Actor();
        var g=a.root=Group(hr?"Nara":"Beni",p,hr?0:1.75f,0,0);
        string skin=hr?"cc7750":"e99869",shirt=hr?"308980":"904d89",hair=hr?"342233":"2f2433";
        Oval(g,Dark,0,.026f,0,3.21f,.06f,1.7f);
        for(int s=-1;s<=1;s+=2)
        {
            Part(g,Ink,s*.48f,1.29f,0,.77f,2.34f,.77f);
            Oval(g,Hair,s*.48f,.24f,-.21f,.82f,.51f,1.36f);
            Oval(g,shirt,1.19f*s,3.26f,0,.83f,1.58f,.94f,13*s);
            var arm=Group("Elbow",g,1.34f*s,2.85f,-.06f);
            if(s==1)a.elbow=arm;
            else arm.localRotation=Quaternion.Euler(35,0,-18);
            Oval(arm,skin,0,-.35f,-.34f,.59f,1.29f,.68f);
            Oval(arm,skin,0,-1,-.42f,.66f,.82f,.64f);
            Oval(arm,skin,-.31f*s,-.94f,-.51f,.28f,.46f,.38f,-s*20);
        }
        Part(g,shirt,0,3.06f,0,2.21f,2.06f,1.25f,0,"cone",8);
        Oval(g,shirt,0,3.54f,0,2.82f,1.28f,1.53f);
        Drum(g,skin,0,4.23f,0,.78f,1.22f,.78f);
        for(int s=-1;s<=1;s+=2){
            Part(g,hr?Cream:Gold,.42f*s,3.94f,-.6f,.62f,.57f,.13f,38*s);
            Part(g,hr?Gold:Ink,.44f*s,3.37f,-.81f,.13f,1.61f,.13f,-33*s);
        }
        Part(g,White,0,2.52f,-.93f,1.13f,.77f,.12f,4);
        Part(g,Rust,-.3f,2.52f,-1,.28f,.37f,.07f,4);
        Part(g,Ink,.18f,2.61f,-1,.51f,.082f,.05f,4);
        Part(g,greyInk,.14f,2.44f,-1,.4f,.061f,.04f,4);
        var h=a.head=Group("Face",g,0,5.51f,0);
        Oval(h,hair,0,.43f,.28f,2.85f,2.96f,2.32f);
        if(hr){
            Oval(h,hair,0,-.31f,.63f,3.13f,3.25f,1.89f);
            Oval(h,hair,.91f,1.49f,.72f,1.48f,1.51f,1.63f);
            Oval(h,"533345",.91f,1.61f,.48f,1.24f,1.24f,1.35f);
            Oval(h,Rust,.78f,1.32f,-.23f,1.34f,.26f,.69f,-34);
        }
        Oval(h,skin,0,0,-.06f,hr?2.68f:2.92f,2.66f,2.11f);
        Oval(h,skin,0,-.62f,-.16f,hr?2.34f:2.51f,1.62f,1.71f);
        for(int s=-1;s<=1;s+=2){
            Oval(h,skin,1.31f*s,-.07f,0,.55f,.86f,.42f);
            Oval(h,"a74f47",1.36f*s,-.05f,-.16f,.23f,.46f,.14f);
            if(hr){
                Oval(h,Gold,1.39f*s,-.48f,-.12f,.28f,.37f,.24f);
                Oval(h,hair,1.18f*s,.55f,-.48f,.48f,1.58f,.83f,12*s);
            }
            var e=a.eyes[(s+1)/2]=Group("Eyes",h,.54f*s,.09f,-.97f);
            Oval(e,hr?Plum:Gold,0,0,.044f,1.125f,hr?1.17f:1.03f,.59f);
            Oval(e,White,0,0,-.024f,.96f,hr?1.01f:.87f,.57f);
            Oval(e,Ink,-s*.09f,-.025f,-.283f,hr?.38f:.26f,hr?.46f:.34f,.16f);
            Oval(e,White,-s*.09f-.057f,.062f,-.359f,.093f,.108f,.06f);
            Part(h,hair,s*.56f,.73f+(s>0?.066f:0),-.98f,.78f,hr?.126f:.19f,.17f,hr?-7*s:s*9);
            Oval(h,"c45544",s*.81f,-.5f,-.91f,.43f,.2f,.16f);
        }
        if(hr){
            Oval(h,hair,-.55f,1.21f,-.74f,1.82f,.75f,.76f,23);
            Oval(h,hair,.74f,1.15f,-.71f,1.37f,.72f,.73f,-25);
        }else{
            Drum(h,Rust,0,1.23f,0,3.14f,.76f,2.52f);
            Oval(h,Rust,0,1.54f,0,3.13f,.95f,2.49f);
            Oval(h,"ba352d",0,.99f,-.85f,3.05f,.25f,2.41f);
            Part(h,Gold,0,1.42f,-1.26f,.44f,.44f,.06f,45);
            for(int i=0;i<11;i++)Oval(h,Hair,(i-5)*.14f,-1.07f+.019f*(i-5)*(i-5),-.9f,.073f,.12f,.08f,i*6);
        }
        Oval(h,"ed8458",0,-.31f,-1.17f,hr?.47f:.67f,.48f,hr?.52f:.79f);
        a.mouth=Oval(h,Hair,0,-.76f,-1.03f,.58f,.16f,.12f,hr?-5:4);
        return a;
    }
    const string greyInk="586977";
    void CopyShop(Transform p)
    {
        Part(p,Dark,-3.85f,6.64f,3.52f,6.7f,1.66f,.38f,-3);
        Sign(p,"COPY CAT",-3.85f,6.61f,3.25f,1.05f,Gold).localRotation=Quaternion.Euler(0,0,-3);
        for(int i=0;i<3;i++)
        {
            Part(p,"8a4739",5.7f,2.28f+i*1.86f,3.07f,5.22f,.23f,1.51f);
            for(int j=0;j<8;j++){
                float x=3.57f+j*.59f,y=3.08f+i*1.86f;
                Part(p,new[]{Plum,Rust,Gold,Teal}[(i+j)%4],x,y,3,.54f,1.46f,1.11f);
                Part(p,Cream,x,y+.12f,2.43f,.31f,.64f,.053f);
            }
        }
        beni=Person(p,false);
        Part(p,"884638",0,1.14f,-2,18,2.28f,2.7f);
        Part(p,"d88c52",0,2.43f,-2,18,.32f,2.84f);
        var printer=Group("Printer",p,-2.62f,2.61f,-1.94f);
        Part(printer,"d4dbcb",0,.89f,0,3.49f,1.76f,1.86f);
        Part(printer,Dark,0,1.14f,-.94f,2.87f,.62f,.095f);
        Part(printer,Ink,0,1.89f,0,3.64f,.3f,1.97f);
        Part(printer,"4fdba300",1.32f,1.88f,-1,.33f,.119f,.045f);
        Part(printer,White,-.15f,2.34f,.45f,2.01f,1.11f,.22f).localRotation=Quaternion.Euler(18,0,0);
        printout=Group("Fresh CV",printer,0,1.15f,-1);
        Part(printout,White,0,-.52f,0,1.85f,1.32f,.044f);
        for(int i=0;i<4;i++)Part(printout,i==0?Rust:Ink,0,-.11f-.2f*i,-.034f,i==0?.75f:1.41f,.069f,.032f);
        for(int k=0;k<7;k++)Part(p,k%3==0?Gold:White,4.42f,2.68f+k*.16f,-1.67f,1.99f,.14f,1.67f,-2);
    }

    void Passage(Transform p)
    {
        for(int j=-9;j<=9;j++)Part(p,"315859",j,1.42f,3.77f,.96f,2.83f,.14f);
        Part(p,Gold,0,2.86f,3.62f,20,.13f,.15f);
        DoorFrame(p,4.26f,"86433a");
        Part(p,Dark,4.26f,5.39f,2.98f,2.68f,1.48f,.15f);
        Sign(p,"704",4.26f,5.59f,2.88f,.72f,Gold);
        Sign(p,"GUNTUR",4.26f,4.99f,2.88f,.36f,Cream);
        DoorFrame(p,-4.46f,Teal);
        Part(p,Dark,-4.46f,5.33f,2.97f,2.92f,1.09f,.18f);
        Sign(p,"WC",-4.46f,5.34f,2.84f,.76f,White);
        floorNumber=Group("Floor directory",p,-.2f,5.71f,3.73f);
        Sign(floorNumber,"07",0,0,0,2.12f,White);
        Part(floorNumber,Gold,0,-1.42f,0,2.24f,.126f,.12f);
        for(int s=-1;s<=1;s+=2)
            Part(floorNumber,Gold,.93f,-1.42f+s*.15f,0,.52f,.14f,.14f,-s*42);
        Plant(p,-7.44f,1.63f,1.25f);
        Plant(p,7.34f,2,.88f);
        nara=Person(p,true);
    }
    void Bathroom(Transform p)
    {
        for(int i=-10;i<=10;i++)
            Part(p,"80aaa1",i,4.62f,3.82f,.034f,9.25f,.04f);
        for(int i=0;i<10;i++)
            Part(p,"80aaa1",0,i,3.81f,21,.034f,.04f);
        Part(p,"245d66",0,3,3.71f,21,.6f,.14f);
        for(int j=-1;j<=1;j++){
            float x=j*5.2f;
            Part(p,Teal,x,5.84f,3.62f,4.6f,4.61f,.32f);
            Part(p,"92c5c800",x,5.84f,3.4f,4.29f,4.31f,.12f);
            for(int k=0;k<2;k++)Part(p,"bcdbda00",x-.87f+k*.64f,5.86f,3.31f,k==0?.37f:.16f,4.31f,.034f,-24);
            Part(p,"fffadd00",x,8.39f,3.06f,4.54f,.22f,.53f);
            Part(p,White,x,2.29f,1.54f,4.81f,.49f,3.47f);
            Oval(p,White,x,2.69f,1.22f,3.71f,.71f,2.52f);
            Oval(p,"83b2b3",x,2.87f,1.22f,3.16f,.41f,2.07f);
            Drum(p,greyInk,x,3.23f,2.48f,.24f,1.47f,.24f);
            Part(p,greyInk,x,3.91f,2.05f,.27f,.24f,1.01f);
        }
        tapDrop=Oval(p,"c8f7ff",0,3.6f,1.65f,.088f,.154f,.09f);
        foreach(var label in new[]{"WC   /   W","WC   /   M","WC   /   ALL"}){
            var sign=Group("Restroom",p,-5.02f,5.84f,3.04f);
            bathroomSigns.Add(sign);
            Part(sign,Ink,0,0,0,3.53f,1.24f,.15f);
            Sign(sign,label,0,0,-.14f,.55f,White);
        }
    }
}
