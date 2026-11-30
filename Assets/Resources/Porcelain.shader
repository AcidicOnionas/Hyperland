Shader "Hyperland/Porcelain" {
 Properties { _Color("Pigment",Color)=(1,1,1,1) }
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "../Illustration.cginc"
 half4 _Color;
 struct app {float4 vertex:POSITION;float3 normal:NORMAL;half4 ink:COLOR;};
 struct v2f {float4 pos:SV_POSITION;half3 n:TEXCOORD0;float2 depthHeight:TEXCOORD1;half4 ink:COLOR;};
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.n=UnityObjectToWorldNormal(v.normal);
     o.depthHeight=float2(-UnityObjectToViewPos(v.vertex).z,mul(unity_ObjectToWorld,v.vertex).y);o.ink=v.ink;return o;}
 half4 frag(v2f i):SV_Target{return half4(AtlasInk(_Color.rgb,i.n,i.depthHeight.x,i.depthHeight.y),1);}
 ENDCG
 }}
}
