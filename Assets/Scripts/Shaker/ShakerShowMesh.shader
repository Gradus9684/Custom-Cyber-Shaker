Shader "ComputeShader/ShakerShowMesh"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MaskTex ("Mask Texture", 2D) = "white" {}
        _Flipbook ("Flipbook", Vector) = (1,1,0,0)
        [HDR]_Color ("Color", Color) = (1,1,1,1)
        [Enum(Add, 1, AlphaBlend, 10)] _DstBlend ("Alpha Blend Mode", float) = 10
    }
    SubShader
    {
        // No culling or depth
        Cull Off ZWrite Off ZTest Lequal
        Blend One [_DstBlend]
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma instancing_options procedural:setup

            #pragma shader_feature Use_WorldPos
            #pragma shader_feature Use_Id
            #pragma shader_feature Use_Rotate

            #include "UnityCG.cginc"

            struct Particle
            {
                uint3 gridPosition;
                float3 position;
                float3 velocity;
            };

            struct appdata
            {
                uint id : SV_VertexID;
                float2 uv : TEXCOORD0;
                float4 vertex : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            StructuredBuffer<Particle> particles;
            StructuredBuffer<float3> rotations;
            float4 gridSize;
            float4 worldRect;
            float _Size;
            float _ShowSize;

            sampler2D _MainTex;
            sampler2D _MaskTex;
            float4 _MainTex_ST;
            float4 _Color;
            float4 _Flipbook; // x: col, y: row, z: startframe, w: fps

            void setup()
            {
        #ifdef UNITY_PROCEDURAL_INSTANCING_ENABLED
                Particle p = particles[unity_InstanceID];
                float3 worldPos = p.gridPosition;
                worldPos.xyz /= gridSize.x - 1;
                worldPos.xy -= float2(0.5, 0.5 / gridSize.x * gridSize.y);
                worldPos.xyz *= _ShowSize;
                worldPos.xy += (worldRect.zw + worldRect.xy) * 0.5;
                unity_ObjectToWorld = 0.0;
                unity_ObjectToWorld._m03_m13_m23_m33 = float4(worldPos, 1.0);
                unity_ObjectToWorld._m00_m11_m22 = _Size;
                unity_WorldToObject = 0.0;
                unity_WorldToObject._m00 = unity_InstanceID;
                unity_WorldToObject._m01 = length(p.velocity);
        #endif
            }

            float2 getUVFromID(int id)
            {
                float x = id % (int)gridSize.x / gridSize.x;
                float y = id / (int)(gridSize.x * gridSize.z) / gridSize.y ;
                return float2(x, y);
            }

            float2 getUVFromWorldPos(float3 worldPos)
            {
                float2 uv = worldPos.xy / _ShowSize + 0.5;
                return uv;
            }

            float2 getFlipbookUV(float2 uv, int id)
            {
                float totalFrame = _Flipbook.x * _Flipbook.y;
                float frame = frac(_Time.y * _Flipbook.w / totalFrame + frac(sin(id * 12.9898) * 43758.5453)) * totalFrame + _Flipbook.z;
                frame = floor(fmod(frame, totalFrame) + _Flipbook.z);
                float2 index = float2(fmod(frame, _Flipbook.x), _Flipbook.x - floor(frame / _Flipbook.x) - 1);
                uv /= float2(_Flipbook.x, _Flipbook.y);
                uv += index / float2(_Flipbook.x, _Flipbook.y);
                return uv;
            }

            float4x4 getRotationFromEuler(float3 euler)
            {
                float cx = cos(euler.x); float sx = sin(euler.x);
                float cy = cos(euler.y); float sy = sin(euler.y);
                float cz = cos(euler.z); float sz = sin(euler.z);
                return float4x4
                (
                    cy * cz,                 -cy * sz,                sy,       0,
                    sx * sy * cz + cx * sz,  -sx * sy * sz + cx * cz, -sx * cy, 0,
                    -cx * sy * cz + sx * sz, cx * sy * sz + sx * cz,  cx * cy,  0,
                    0,                       0,                       0,        1
                );
            }

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);

                int id = (int)unity_WorldToObject._m00;

        #if defined(Use_Rotate)
                float3 noise = rotations[id];
                v.vertex = mul(getRotationFromEuler(noise * 6.2831), v.vertex);
        #endif
                

                o.pos = UnityObjectToClipPos(v.vertex);
        #if   defined(Use_WorldPos)
                o.uv.zw = TRANSFORM_TEX(getUVFromWorldPos(mul(unity_ObjectToWorld, v.vertex).xyz), _MainTex);
        #elif defined(Use_Id)
                o.uv.zw = TRANSFORM_TEX(getUVFromID(id), _MainTex);
        #else
                o.uv.zw = TRANSFORM_TEX(getFlipbookUV(v.uv, id), _MainTex);
        #endif
                o.uv.xy = v.uv;
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                int id = (int)unity_WorldToObject._m00;
                float3 noise = rotations[id];
                float4 rotation = mul(getRotationFromEuler(noise * 6.2831), float4(0,0,1,1));
                float angleSimilarity = dot(rotation.xyz, float3(0,1,0));
                float4 col = tex2D(_MainTex, i.uv.zw);
                col *= _Color;
                col.rgb *= pow(angleSimilarity + 0.2, 3) + 0.8;
                col.a *= tex2D(_MaskTex, i.uv.xy).r;
                col.rgb *= col.a;
                return col;
            }
            ENDCG
        }
    }
}
