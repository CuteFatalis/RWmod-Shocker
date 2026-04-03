Shader "Unlit/SonarTerrainView"
{
    Properties
    {
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
        //_ShockerMidgroundTex ("Base (RGB) Trans (A)", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Transparent"
                "IgnoreProjector"="True"
                "Queue" = "Transparent"
        }
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha      
        GrabPass{"_GrabTexture"}    

        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct v2f
            {
                float4 pos : SV_POSITION;
				float4 grabPos : TEXCOORD0;
				float2 uv : TEXCOORD1;
                float4 col : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _LevelTex;
            sampler2D _ShockerMidgroundTex;
            float4 _ShockerMidgroundTex_TexelSize;
            sampler2D _NoiseTex2;
            sampler2D _GrabTexture;

            uniform float _RAIN;
            uniform float4 _spriteRect;
            uniform float2 _screenSize;
            uniform float _waterDepth;
            uniform float _hologramThreshold;

            float EdgeTest(float2 uv)
            {
                float2 texSize = float2(_ShockerMidgroundTex_TexelSize.x, _ShockerMidgroundTex_TexelSize.y);
                if(
                tex2D(_ShockerMidgroundTex, uv).a == 0 && 
                (tex2D(_ShockerMidgroundTex, uv + float2(0,1) * texSize).a > 0.9||
                tex2D(_ShockerMidgroundTex, uv - float2(0,1) * texSize).a > 0.9||
                tex2D(_ShockerMidgroundTex, uv + float2(1,0) * texSize).a > 0.9||
                tex2D(_ShockerMidgroundTex, uv - float2(1,0) * texSize).a > 0.9
                ))
                {
                    return 1;
                }
                return 0;
            }

            v2f vert (appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.uv = TRANSFORM_TEX (v.texcoord, _MainTex);
                o.col = v.color;
                return o;
            }

            #if defined(SHADER_API_PSSL)
            half DepthAtTextCoord(half2 txc, half2 grabPos)
            #else
            half DepthAtTextCoord(half2 txc, half2 grabPos) : FLOAT
            #endif
            {
	            half4 texcol = tex2D(_LevelTex, txc);
                half d = fmod(round(texcol.x * 255)-1, 30.0)/30.0;
	            if(texcol.x == 1.0 && texcol.y == 1.0 && texcol.z == 1.0) d = 1.0;
	            if (d > 6.0/30.0)
                {
		            half4 grabColor = tex2D(_GrabTexture, half2(grabPos.x, grabPos.y));
			        if(grabColor.x > 1.0/255.0 || grabColor.y != 0.0 || grabColor.z != 0.0) 
				        return 6.0/30.0;
	            }
	            return d;
            }

            float angle (float2 pos)
            {
                float mag = pow(pow(pos.x, 2) + pow(pos.y,2),0.5);
                return acos(pos.y/mag)/UNITY_PI * 180;
            }

            float magnitude (float2 pos)
            {
                return pow(pow(pos.x, 2) + pow(pos.y,2),0.5);
            }

            fixed4 frag (v2f i) : SV_Target
            {                                 
                fixed2 pos = i.uv - fixed2(0.5,0.5);
                fixed mag = magnitude(pos);
                if(mag > 0.5) return (0,0,0,0);

                float2 textCoord = float2(floor(i.grabPos.x*_screenSize.x)/_screenSize.x, floor(i.grabPos.y *_screenSize.y)/_screenSize.y);
               textCoord.x -= _spriteRect.x;
               textCoord.y -= _spriteRect.y;
               textCoord.x /= _spriteRect.z - _spriteRect.x;
               textCoord.y /= _spriteRect.w - _spriteRect.y;

                float light = 0;

                float centerDist = clamp(distance(half2(0.5, 0.5), i.uv)*2 + (1.0-i.col.w), 0, 1);

                half dpth = DepthAtTextCoord(textCoord, i.grabPos);
                if(dpth >= 0.999) return half4(0,0,0,0);

                if(dpth > 0.03 && (floor(i.uv.x * 300) % 20 == 10 || floor(i.uv.y * 300) % 20 == 10))
                light = 0.35;

                dpth = DepthAtTextCoord(textCoord, i.grabPos);


                if((dpth > 2.0/30.0 && dpth < 9.0/30.0) || (dpth > 14.0/30.0 && dpth < 17.0/30.0)|| (dpth > 22.0/30.0 && dpth < 24.0/30.0))
                {
	                if(DepthAtTextCoord(textCoord + half2(-1.0/1400, 0), i.grabPos+ half2(-1.0/_screenSize.x, 0)) > dpth
	                ||DepthAtTextCoord(textCoord + half2(1.0/1400, 0), i.grabPos+ half2(1.0/_screenSize.x, 0)) > dpth
	                ||DepthAtTextCoord(textCoord + half2(0, 1.0/800), i.grabPos+ half2(0, 1.0/_screenSize.y)) > dpth
	                ||DepthAtTextCoord(textCoord + half2(0, -1.0/800), i.grabPos+ half2(0, -1.0/_screenSize.y)) > dpth)
	                    light = dpth < 9.0/30.0 ? 1 : 0.35;
	                centerDist = pow(centerDist, 2);
                }
                if(EdgeTest(textCoord) > 0) light = 1;

                half h = tex2D(_NoiseTex2, half2(textCoord.x*4, textCoord.y*8 - _RAIN*10)).x*2;
                h -= pow(i.col.w, 2) * (1.0-pow(centerDist, 2));
                if(fmod( round((textCoord.y - _RAIN*0.15) * 400) , 3 ) == 0)
                h += lerp(0.6, 0.15, light);// * (1-i.col.w *light);

                if(h > _hologramThreshold*i.col.w)
                return half4(0,0,0,0);

                light *= 1.0-0.1f * centerDist;

			    return half4(0.6, 0.6, 0.6,light);
            }
            ENDCG
        }
    }
}
