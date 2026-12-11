Shader "Hidden/SurfaceDataMapCompressor"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment surfaceDataMapCompressor

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            sampler2D _MainTex;

            fixed4 surfaceDataMapCompressor (v2f i) : SV_Target
            {
                uint packedByte = 0;
                
                //water mask
                uint waterValue = (uint)(tex2D(_MainTex, i.uv).r * 255 + 0.5);
                bool isWater = (waterValue & 1u) == 1u;
                
                packedByte |= (isWater ? 1u : 0u);

                float normalizedPackedByte = float(packedByte) / 255;

                return float4(normalizedPackedByte, 0, 0, 0);
            }
            ENDCG
        }
    }
}
