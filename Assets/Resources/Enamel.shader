Shader "Hyperland/Enamel" {
 Properties { _Color("Pigment",Color)=(1,1,1,1) _Finish("Surface finish",Float)=0 }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "../Illustration.cginc"
 half4 _Color;half _Finish;
 float4 _Min4,_Max4,_RowX,_RowY,_RowZ,_RowW,_Passage,_PipGround;
 struct v2f{float4 pos:SV_POSITION;half3 n:TEXCOORD0;float4 coord:TEXCOORD1;float4 worldDepth:TEXCOORD2;};
 v2f vert(appdata_base v){
     v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);
     o.worldDepth=float4(mul(unity_ObjectToWorld,v.vertex).xyz,-UnityObjectToViewPos(v.vertex).z);
     float3 p=v.vertex.xyz;o.coord=float4(dot(p,_RowX.xyz),dot(p,_RowY.xyz),dot(p,_RowZ.xyz),dot(p,_RowW.xyz));return o;
 }
 half4 frag(v2f i):SV_Target{
     half3 n=normalize(i.n);
     half3 ink=AtlasInk(_Color.rgb,n,i.worldDepth.w,i.worldDepth.y);
     float4 d=max(min(i.coord-_Min4,_Max4-i.coord),0);
     float inset=min(d.x,d.z);
     float fillet=1-smoothstep(.005,.012+fwidth(inset),abs(inset-.075));
     ink=lerp(ink,half3(.98,.88,.66),fillet*saturate(n.y)*step(1.5,_Finish)*.46);
     if(_Passage.z>0 && d.y<.02 && abs(i.coord.y-_Max4.y)<.02){
         float across=_Passage.x<1 ? i.coord.z-(.5*(_Min4.z+_Max4.z)) : i.coord.x-(.5*(_Min4.x+_Max4.x));
         float along=_Passage.y*(_Passage.x<1?i.coord.x:i.coord.z);
         float chevron=abs(frac(along*2.6+abs(across)*2.3+.5)-.5);
         float mark=(1-smoothstep(.035,.06+fwidth(chevron),chevron))*(1-smoothstep(.10,.14,abs(across)));
         ink=lerp(ink,half3(.49,.31,.13),mark*_Passage.z*.86);
     }
     // A narrow painted lip separates the copings from their shaded reveals.
     float coping=1-smoothstep(.025,.045+fwidth(d.y),_Max4.y-i.coord.y);
     ink=lerp(ink,half3(.94,.89,.79),.28*coping*(1-abs(n.y)));
     float3 rel=i.worldDepth.xyz-_PipGround.xyz;
     float2 ellipse=(rel.xz-float2(.035,.015))*float2(2.8,3.6);
     float contact=exp2(-2.6*dot(ellipse,ellipse))*(1-smoothstep(.04,.32,abs(rel.y)))*saturate(n.y);
     return half4(ink*(1-contact*half3(.20,.17,.13)),1);
 }
 ENDCG
 }}
}
