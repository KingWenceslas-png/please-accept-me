using System.IO;
using UnityEditor;
using UnityEngine;

public static class Badge
{
    [MenuItem("Interview/Regenerate icon")]
    public static void Make()
    {
        var icon=new Texture2D(512,512,TextureFormat.RGBA32,false);
        Color32 ink=new Color32(17,43,45,255), gold=new Color32(255,195,55,255),
            coral=new Color32(245,81,52,255), cream=new Color32(255,244,214,255);
        // A rubber stamp and two eyes, on a square employee badge.
        for(int j=0;j<512;j++)
        for(int i=0;i<512;i++)
        {
            float u=i-256,v=j-256;
            float x=.985f*u+.174f*v,y=.985f*v-.174f*u;
            float a=Mathf.Abs(x);
            float r=Mathf.Max(0,Mathf.Abs(u)-164),s=Mathf.Max(0,Mathf.Abs(v)-164);
            Color32 c=r*r+s*s>90*90?new Color32(0,0,0,0):ink;
            if(r*r+s*s<69*69)c=gold;
            if(a<175 && y>-160 && y<-119)c=coral;
            if(a<190 && y>-128 && y<-49)c=ink;
            if(a<67 && y>-64 && y<69)c=ink;
            float eye=(a-67)*(a-67)+(y-85)*(y-85);
            if(eye<94*94)c=ink;
            if(eye<76*76)c=cream;
            if((a-54)*(a-54)+(y-67)*(y-67)<29*29)c=ink;
            if(x*x+(y-13)*(y-13)<43*43)c=coral;
            icon.SetPixel(i,j,c);
        }
        icon.Apply();
        const string path="Assets/Badge.png";
        File.WriteAllBytes(path,icon.EncodeToPNG());
        Object.DestroyImmediate(icon);
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{AssetDatabase.LoadAssetAtPath<Texture2D>(path)},IconKind.Any);
        AssetDatabase.SaveAssets();
    }
}
