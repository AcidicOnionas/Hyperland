Shader "Hyperland/PaperSky" {
 Properties { _High("Sky",Color)=(.20,.32,.42,1) _Low("Horizon",Color)=(.65,.75,.72,1)
 _Season("Landscape",Float)=0 _Drift("Parallax",Vector)=(0,0,0,0) }
 SubShader { Tags {"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox"}
 Cull Off ZWrite Off
 Pass {CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 float4 _Low,_High,_Drift; float _Season;
 struct v2f{float4 pos:SV_POSITION;float4 screen:TEXCOORD0;};
 v2f vert(appdata_base v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.screen=ComputeScreenPos(o.pos);return o;}
 float hills(float x,float frequency,float phase){
 return .54*sin(x*frequency+phase)+.30*sin(x*frequency*2.1+phase*.57)+.16*cos(x*frequency*3.3-phase);
 }
 fixed4 frag(v2f i):SV_Target{
 float2 uv=i.screen.xy/i.screen.w;
 float aspect=_ScreenParams.x/_ScreenParams.y;
 float x=(uv.x-.5)*aspect,phase=_Season*1.37;
 float3 haze=lerp(_Low.rgb,float3(.86,.92,.94),.25);
 float3 col=lerp(haze,_High.rgb,smoothstep(-.06,1.12,uv.y));
 float2 sunUV=float2((uv.x-.77)*aspect+_Drift.x*.13,uv.y-.74+_Drift.y+.045*sin(phase));
 float sun=length(sunUV), aa=max(fwidth(sun),.0008);
 col+=float3(.105,.08,.055)*exp(-sun*5.2);
 col+=float3(.17,.14,.095)*(1-smoothstep(.044-aa,.044+aa,sun));
 // Loose banks of high cloud and three hills at different distances.
 float cloudY=.59+.10*hills(x+_Drift.x*.25+_Time.y*.0015,3.3,phase);
 float cloud=exp(-abs(uv.y-cloudY)*21)*(.5+.5*sin(x*3.7+phase));
 col=lerp(col,haze,.16*cloud);
 float f=.32+.065*hills(x+_Drift.x*.45,3.1,phase);
 float m=.23+.075*hills(x+_Drift.x*.85,4.8,phase+.75);
 float n=.12+.087*hills(x+_Drift.x*1.4,5.5,phase+2.1);
 col=lerp(col,lerp(haze,_High.rgb,.24),.27*(1-smoothstep(f-.007,f+.007,uv.y)));
 col=lerp(col,lerp(haze,_High.rgb,.38),.22*(1-smoothstep(m-.004,m+.004,uv.y)));
 col=lerp(col,lerp(haze,_High.rgb,.53),.27*(1-smoothstep(n-.002,n+.002,uv.y)));
 // Small stable dither keeps broad gradients smooth on 8-bit demo displays.
 float noise=frac(52.9829189*frac(dot(i.pos.xy,float2(.06711056,.00583715))))-.5;
 return float4(col+noise/420,1);}
 ENDCG}
 }}
