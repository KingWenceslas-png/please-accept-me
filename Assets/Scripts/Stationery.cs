using UnityEngine;
using Hiring;
using System.Collections.Generic;

public sealed partial class Interview
{
    const int W=1440,H=810;
    static Color Paint(string hex)
    {
        ColorUtility.TryParseHtmlString("#"+hex,out var color);
        return color;
    }
    static readonly Color ink=Paint("122c2f"), paper=Paint("fff3d6"), tea=Paint("e7dcbc"),
        mint=Paint("91d9ba"), green=Paint("146056"), yellow=Paint("ffca43"), orange=Paint("f15536"),
        brick=Paint("af3527"), grey=Paint("4e6357"), shade=Paint("081b1edb");
    Font display, body;
    Texture2D fade;
    readonly Dictionary<int,GUIStyle> styles=new Dictionary<int,GUIStyle>();
    GUIStyle field;
    void LoadArt()
    {
        display=Resources.Load<Font>("Anton");
        body=Resources.Load<Font>("Lato");
        fade=new Texture2D(256,1);
        for(int i=0;i<256;i++) fade.SetPixel(i,0,new Color(.033f,.115f,.128f,1-Mathf.SmoothStep(.06f,1,i/255f)));
        fade.wrapMode=TextureWrapMode.Clamp;
        fade.Apply();
    }

    GUIStyle Type(int size,bool bold,TextAnchor anchor)
    {
        int key=size*100+(int)anchor+(bold?10:0);
        if(styles.TryGetValue(key,out var s)) return s;
        s=new GUIStyle {font=bold?display:body,fontSize=size,wordWrap=true,
            alignment=anchor,clipping=TextClipping.Clip,richText=false};
        s.normal.textColor=Color.white;
        styles.Add(key,s);
        return s;
    }
    void Label(float x,float y,float w,float h,string text,int size,Color color,
        bool bold=false,TextAnchor anchor=TextAnchor.MiddleLeft)
    {
        if(Event.current.type!=EventType.Repaint) return;
        var style=Type(size,bold,anchor);
        var content=new GUIContent(text);
        while(size>12 && style.CalcHeight(content,w)>h+2) style=Type(--size,bold,anchor);
        GUI.color=color;
        GUI.Label(new Rect(x,y,w,h),content,style);
        GUI.color=Color.white;
    }
    void Center(float x,float y,float w,float h,string text,int size,Color color,bool bold=false)
        =>Label(x,y,w,h,text,size,color,bold,TextAnchor.MiddleCenter);

    void Box(float x,float y,float w,float h,Color color,float radius=0)
    {
        if(Event.current.type!=EventType.Repaint) return;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,color,0,radius);
    }
    void Line(float x,float y,float x2,float y2,float thick,Color c)
    {
        if(Event.current.type!=EventType.Repaint) return;
        Matrix4x4 old=GUI.matrix;
        Rotate(Mathf.Atan2(y2-y,x2-x)*Mathf.Rad2Deg,x,y);
        Box(x,y-thick/2,Vector2.Distance(new Vector2(x,y),new Vector2(x2,y2)),thick,c);
        GUI.matrix=old;
    }
    // Apply the pivot in the same logical space as the paper, before window scaling.
    void Rotate(float angle,float x,float y)
    {
        var p=new Vector3(x,y,0);
        GUI.matrix=GUI.matrix*Matrix4x4.TRS(p,Quaternion.Euler(0,0,angle),Vector3.one)*Matrix4x4.Translate(-p);
    }
    void Mark(float x,float y,Color c)
    {
        Line(x,y,x+7,y+7,4,c);
        Line(x+6,y+7,x+20,y-9,4,c);
    }
    void Icon(float x,float y,int id,Color c)
    {
        switch(id){
            case 0:
                Box(x,y+2,13,7,c);Box(x,y+7,30,19,c,2); break;
            case 1:
                for(int j=0;j<3;j++) Box(x,y+j*9,26-j*4,4,c);
                break;
            case 2:
                Line(x,y+12,x+26,y+12,4,c);Line(x+16,y+2,x+27,y+13,4,c);Line(x+16,y+23,x+27,y+12,4,c);
                break;
            case 3:
                Line(x,y+12,x+26,y+12,4,c);Line(x+10,y+2,x,y+13,4,c);Line(x+10,y+23,x,y+12,4,c);
                break;
            case 4:
                Box(x,y,28,28,c,4);
                Box(x+5,y+5,5,5,ink,3);Box(x+18,y+18,5,5,ink,3);Box(x+11,y+11,5,5,ink,3);
                break;
        }
    }
    bool Hit(Rect r)
    {
        var e=Event.current;
        if(!r.Contains(e.mousePosition)) return false;
        if(e.type!=EventType.MouseDown || e.button!=0) return false;
        e.Use();
        GUI.FocusControl(null);
        Sound(false);
        return true;
    }
    bool Button(float x,float y,float w,float h,string title,Color bg,Color fg,int size=22,int icon=-1,bool bold=false)
    {
        Rect r=new Rect(x,y,w,h);
        bool over=r.Contains(Event.current.mousePosition);
        if(over) y-=3;
        Box(x,y+4,w,h,shade,5);
        Box(x,y,w,h,over?Color.Lerp(bg,Color.white,.19f):bg,5);
        if(icon>=0) Icon(x+18,y+h/2-13,icon,fg);
        Center(x+(icon>=0?44:6),y,w-(icon>=0?50:12),h,title,size,fg,bold);
        return Hit(r);
    }
    string InputLine(float x,float y,float w,float h,string value,string name,int limit)
    {
        Box(x,y,w,h,tea,4);
        field ??= new GUIStyle(Type(24,false,TextAnchor.MiddleLeft)){wordWrap=false};
        field.normal.textColor=field.focused.textColor=ink;
        GUI.skin.settings.cursorColor=ink;
        GUI.SetNextControlName(name);
        string result=GUI.TextField(new Rect(x+12,y,w-24,h),value,limit,field);
        Box(x,y+h-3,w,3,GUI.GetNameOfFocusedControl()==name?orange:grey);
        return result;
    }
    void Header(string title,string subtitle)
    {
        Box(57,54,882,725,shade,10);
        Box(48,35,878,720,yellow,8);
        Box(40,52,878,715,paper,7);
        Box(40,52,878,10,ink);
        Label(79,76,660,62,title,44,ink,true);
        Label(80,137,780,32,subtitle,20,grey);
        Box(80,184,797,2,ink);
        for(int j=0;j<3;j++) Box(54,220+215*j,12,12,grey,8);
    }
    void Note(string line)
    {
        var old=GUI.matrix;
        Rotate(2,1180,707);
        Box(970,650,432,134,shade,4);
        Box(962,641,432,134,yellow,4);
        Box(1110,628,133,26,Paint("f5eac6ba"));
        Center(981,658,392,95,line,23,ink);
        GUI.matrix=old;
    }
    void Logo()
    {
        var m=GUI.matrix;
        Rotate(-4,318,295);
        Label(97,99,480,202,"PLEASE",151,shade,true);
        Label(90,92,480,202,"PLEASE",151,paper,true);
        Box(84,285,557,141,shade,3);
        Box(76,275,557,141,orange,3);
        Center(82,257,545,171,"ACCEPT ME!",118,paper,true);
        for(int i=0;i<3;i++) Line(482+i*23,226+i*14,494+i*39,180+i*24,10,yellow);
        GUI.matrix=m;
    }
    void EmployeeBadge()
    {
        Box(936,693,260,68,shade,3);
        Box(930,688,260,68,yellow,3);
        Box(935,693,250,58,ink,3);
        Center(940,695,240,32,"MR. GUNTUR",24,paper,true);
        Center(940,726,240,18,L("HUMAN RESOURCES|PERSONALIA"),14,mint);
    }
    void Figure(string code,float cx,float cy,float unit)
    {
        if(code==null) return;
        if(code[0]=='C')
        {
            for(int j=0;j<6;j++){
                float x=cx+((j<4?j:1)-2)*unit,y=cy+((j==4?-1:j==5?1:0)-.5f)*unit;
                Box(x,y,unit-2,unit-2,green);
                Center(x,y,unit-2,unit-2,code[j+1].ToString(),24,paper);
            }
            return;
        }
        if(code.Length==4){
            for(int i=1;i<=3;i++) Figure("G"+code[i],cx+(i-2)*unit*4,cy,unit);
            return;
        }
        int[] ring={0,1,2,5,8,7,6,3};
        for(int i=0;i<9;i++)
        {
            float x=cx+(i%3-1.5f)*unit,y=cy+(i/3-1.5f)*unit;
            bool filled=code[0]=='T'?code[i+1]=='1':ring[code[1]-'0']==i;
            Box(x,y,unit-2,unit-2,filled?brick:Paint("c1b997"),code[0]=='T'?1:unit/2);
        }
    }
}
