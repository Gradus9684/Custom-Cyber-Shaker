Shader "Custom/Ruler"
{
    Properties
    {

    }
    SubShader
    {
        // No culling or depth
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" }
        LOD 100
        Cull Off
        ZWrite Off
        ZTest LEqual
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 worldPos : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                float4 worldPos = mul(unity_ObjectToWorld, v.vertex);
                o.worldPos = worldPos;
                return o;
            }

            bool nearLine(float multiplier, float2 pos)
            {
                float2 scaled = pos * multiplier;
                if (abs(scaled.x - round(scaled.x)) < 0.01 * multiplier ||
                    abs(scaled.y - round(scaled.y)) < 0.01 * multiplier)
                {
                    return true;
                }
                return false;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = fixed4(0,0,0,0);
                if (nearLine(5, i.worldPos.xy)) col = fixed4(1,1,1,1) * 0.1;
                if (nearLine(1, i.worldPos.xy)) col = fixed4(1,1,1,1) * 0.25;
                col *= 1 / (length(i.worldPos.xy) * 0.5 + 1);
                return col;
            }
            ENDCG
        }
    }
}
