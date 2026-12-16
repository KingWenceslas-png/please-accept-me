Shader "Interview/Office" {
Properties { _Color ("Tint", Color) = (1,1,1,1) }
SubShader {
 Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct data { float4 vertex:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
 float4 _Color;
 data vert(appdata_base v) {
    data o;
    o.vertex=UnityObjectToClipPos(v.vertex);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.normal=UnityObjectToWorldNormal(v.normal);
    return o;
 }
 fixed4 frag(data i):SV_Target {
    float3 n=normalize(i.normal);
    float3 p=i.world;
    float sun=saturate(dot(n,normalize(float3(-.62,.82,-.52))));
    float rim=saturate(dot(n,normalize(float3(.7,.42,.65))));
    float stripe=smoothstep(.65,.76,sin((p.y+p.x*.21+p.z*.29)*13));
    float back=smoothstep(1.5,3.6,p.z);
    float3 light=float3(.53,.60,.65)+sun*float3(.68,.62,.49)+rim*float3(.43,.6,.52);
    light+=float3(.28,.19,.08)*saturate(1-length((p-float3(.2,.4,-1.5))*.34));
    light+=back*stripe*.21;
    float3 col=_Color.rgb*light;
    col=lerp(col,_Color.rgb,_Color.a<.5 ? 1:0);
    col=lerp(col,col*float3(.72,.86,.84)+float3(.025,.055,.05),back);
    float2 uv=i.vertex.xy/_ScreenParams.xy;
    col*=1-.45*dot(uv-.5,uv-.5);
    float noise=frac(52.982*frac(dot(i.vertex.xy,float2(.06711056,.00583715))));
    return float4(col+(noise-.5)*.021,1);
 }
 ENDCG
 }
}
}
