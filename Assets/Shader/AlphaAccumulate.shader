Shader "Custom/AlphaAccumulate Blended" {
    Properties {
        _MainTex ("Texture", 2D) = "white" {}
        [HDR]_Color ("Color", Color) = (1,1,1,1)
        [Enum(Add, 1, AlphaBlend, 10)] _DstBlend ("Alpha Blend Mode", float) = 10
        [Toggle]_ColorOverride ("ColorOverride", Int) = 0
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" }
        LOD 100
        Cull Off
        ZWrite Off
        ZTest LEqual

        Pass {

            // 颜色混合：传统透明模式，alpha混合：叠加模式
            Blend One [_DstBlend], One OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            int _ColorOverride;

            v2f vert (appdata v) {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color * i.color;
                if(_ColorOverride)col.rgb = _Color.rgb;
                col.rgb *= col.a;
                return col;
            }
            ENDCG
        }
    }
}