Shader "Unlit/ShockerGrabShader"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Transparent"
                "IgnoreProjector"="True"
                "Queue" = "Transparent" }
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
            
            sampler2D _GrabTex;
            float4 _GrabTex_ST;
            sampler2D _MainTex;

            struct v2f
            {
                float2 uv : TEXCOORD0;   
                float4 grabPos : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

                             
            v2f vert (appdata_full v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.grabPos = ComputeGrabScreenPos(o.vertex);
                o.uv = v.texcoord;
                return o;
            }

            fixed4 frag (v2f i) : SV_TARGET
            {
                float4 finCol = tex2D(_GrabTex, i.grabPos/i.grabPos.w);
                //if(finCol.a < 1.0) return float4(0,0,0,0);
                if(finCol.x == 0.00000000000 && finCol.y == 0.00000000000 && finCol.z == 0.00000000000 && finCol.w == 0.00000000000) return float4(0,0,0,0);
                return finCol;
            }
            ENDCG
        }
    }
}
