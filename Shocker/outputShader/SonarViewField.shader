Shader "Unlit/SonarViewField"
{
    Properties
    {
        _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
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
        GrabPass{"_GrabTex"}        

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
                fixed4 col : COLOR;
            };

            sampler2D _GrabTex;
            sampler2D _MainTex;
            float4 _GrabTex_ST;

            v2f vert (appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.pos);
                o.uv = v.texcoord;
                o.col = v.color;
                return o;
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

                fixed4 grabColor = tex2Dproj(_GrabTex,i.grabPos);  
                
                fixed alpha = clamp(0,1,i.col.w - lerp(0,1,10 * (mag - 0.4)));                
                fixed4 finalCol = fixed4(clamp(0,1,1000 * grabColor.x),clamp(0,1,1000 * grabColor.y),clamp(0,1,1000 * grabColor.z),alpha);
                if(finalCol.x + finalCol.y + finalCol.z > 2.7) return(0,0,0,0);

			    return finalCol;
            }
            ENDCG
        }
    }
}
