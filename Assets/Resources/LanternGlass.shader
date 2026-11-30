Shader "Hyperland/LanternGlass" {
 Properties { _Tint("Glass",Color)=(.62,.89,.87,.13) }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Pass {
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "../Illustration.cginc"
 float4 _Tint;
 struct v2f {float4 pos:SV_POSITION;float3 normal:TEXCOORD0;float2 depthHeight:TEXCOORD1;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.normal=UnityObjectToWorldNormal(v.normal);
 o.depthHeight=float2(-UnityObjectToViewPos(v.vertex).z,mul(unity_ObjectToWorld,v.vertex).y);return o;}
 fixed4 frag(v2f i):SV_Target{
 half3 n=normalize(i.normal);
 return fixed4(AtlasInk(_Tint.rgb,n,i.depthHeight.x,i.depthHeight.y),_Tint.a+.09*(1-abs(n.y)));}
 ENDCG
 }
 }
}
