Shader "Hyperland/Daystar" {
 SubShader { Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct v2f {float4 pos:SV_POSITION; float3 normal:TEXCOORD0;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.normal=UnityObjectToWorldNormal(v.normal);return o;}
 fixed4 frag(v2f i):SV_Target {
     float3 n=normalize(i.normal);
     float3 light=normalize(float3(-.4,.83,-.52));
     float facet=saturate(dot(n,light)*.58+.42);
     float glint=pow(saturate(dot(n,normalize(light+UNITY_MATRIX_V[2].xyz))),14);
     return fixed4(lerp(float3(1,.64,.035),float3(1,.96,.28),facet)+glint*float3(.18,.32,.82),1);
 }
 ENDCG
 }}
}
