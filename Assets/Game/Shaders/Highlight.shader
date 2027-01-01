// Контур вокруг предметов, с которыми можно взаимодействовать. Рисуется проходом HighlightRendererFeature.
Shader "Game/Highlight"
{
    Properties
    {
        [Header(Aimed object)]
        [HDR] _AimedColor ("Цвет под прицелом", Color) = (1, 0.75, 0.3, 1)
        _AimedFill ("Заливка под прицелом", Range(0, 1)) = 0.1
        _StrongFill ("Усиленная заливка", Range(0, 1)) = 0.2

        [Header(Nearby objects)]
        [HDR] _NearbyColor ("Цвет рядом", Color) = (1, 0.9, 0.7, 0.45)
        _NearbyFill ("Заливка рядом", Range(0, 1)) = 0

        [Header(Outline)]
        _Width ("Толщина контура, пикселей при 1080p", Range(0, 16)) = 5
        _Softness ("Мягкость края", Range(0, 1)) = 0.7

        [Header(Pulse)]
        _PulseSpeed ("Скорость пульсации, раз в секунду", Range(0, 4)) = 0.6
        _PulseStrength ("Сила пульсации", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _AimedColor;
            half4 _NearbyColor;
            half _AimedFill;
            half _StrongFill;
            half _NearbyFill;
            float _Width;
            half _Softness;
            float _PulseSpeed;
            half _PulseStrength;
        CBUFFER_END

        struct MaskAttributes
        {
            float3 positionOS : POSITION;
            UNITY_VERTEX_INPUT_INSTANCE_ID
        };

        float4 MaskVertex(MaskAttributes input) : SV_POSITION
        {
            UNITY_SETUP_INSTANCE_ID(input);
            return TransformObjectToHClip(input.positionOS);
        }
        ENDHLSL

        // 0: силуэты предметов рядом — зелёный канал маски
        Pass
        {
            Name "MaskNearby"
            ZTest LEqual
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            half4 Fragment() : SV_Target
            {
                return half4(0, 1, 0, 0);
            }
            ENDHLSL
        }

        // 1: силуэт предмета под прицелом — красный канал маски
        Pass
        {
            Name "MaskAimed"
            ZTest LEqual
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            half4 Fragment() : SV_Target
            {
                return half4(1, 0, 0, 0);
            }
            ENDHLSL
        }

        // 2: силуэт с усиленной заливкой — красный и синий каналы маски
        Pass
        {
            Name "MaskStrong"
            ZTest LEqual
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex MaskVertex
            #pragma fragment Fragment
            #pragma multi_compile_instancing

            half4 Fragment() : SV_Target
            {
                return half4(1, 0, 1, 0);
            }
            ENDHLSL
        }

        // 3: контур и заливка поверх изображения
        Pass
        {
            Name "Composite"
            ZTest Always
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Fragment

            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            #define RINGS 4
            #define DIRECTIONS 12
            #define REFERENCE_HEIGHT 1080.0

            half3 SampleMask(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0).rgb;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 uv = input.texcoord;
                half3 inside = SampleMask(uv);
                half2 outline = 0;
                float2 radius = _BlitTexture_TexelSize.xy * _Width * _BlitTexture_TexelSize.w / REFERENCE_HEIGHT;

                [unroll]
                for (int ring = 1; ring <= RINGS; ring++)
                {
                    float distance = ring / (float)RINGS;
                    half fade = lerp(1.0, 1.0 - (ring - 1) / (float)RINGS, _Softness);

                    [unroll]
                    for (int i = 0; i < DIRECTIONS; i++)
                    {
                        // Сдвиг на полшага между кольцами скрывает лучи.
                        float angle = (i + 0.5 * (ring & 1)) * TWO_PI / DIRECTIONS;
                        float2 offset = float2(cos(angle), sin(angle)) * radius * distance;
                        outline = max(outline, SampleMask(uv + offset).rg * fade);
                    }
                }

                outline = saturate(outline - inside.rg);

                half pulse = 1.0 - _PulseStrength * (0.5 + 0.5 * sin(_Time.y * _PulseSpeed * TWO_PI));
                half fill = lerp(_AimedFill, _StrongFill, inside.b);
                half aimed = saturate(outline.r + inside.r * fill) * _AimedColor.a * pulse;
                half nearby = saturate(outline.g + inside.g * _NearbyFill) * _NearbyColor.a * pulse * (1.0 - inside.r);

                half alpha = max(aimed, nearby);
                half3 color = lerp(_NearbyColor.rgb, _AimedColor.rgb, aimed / max(aimed + nearby, 0.0001));

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
