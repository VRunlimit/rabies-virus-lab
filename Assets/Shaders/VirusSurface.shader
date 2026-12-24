Shader "VirusLab/VirusSurface"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.2, 0.6, 0.85, 1)
        _RimColor ("Rim Color", Color) = (0.6, 0.9, 1, 1)
        _FillColor ("Fill Color", Color) = (0.22, 0.42, 0.70, 1)
        _RimPower ("Rim Power", Range(0.5, 8)) = 3
        _RimStrength ("Rim Strength", Range(0, 3)) = 0.5
        _SpecStrength ("Specular Strength", Range(0, 2)) = 0.35
        _Emission ("Emission", Color) = (0, 0, 0, 1)
        _SectionEnabled ("Section Enabled", Float) = 0
        _SectionPos ("Section Position", Float) = 10
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half4 _FillColor;
                half4 _Emission;
                half _RimPower;
                half _RimStrength;
                half _SpecStrength;
                float _SectionEnabled;
                float _SectionPos;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                float3 viewDirWS : TEXCOORD1;
                float3 positionOS : TEXCOORD2;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                VertexPositionInputs p = GetVertexPositionInputs(v.positionOS.xyz);
                o.positionCS = p.positionCS;
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.viewDirWS = GetWorldSpaceViewDir(p.positionWS);
                o.positionOS = v.positionOS.xyz;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                if (_SectionEnabled > 0.5 && i.positionOS.z < _SectionPos) discard;

                float3 n = normalize(i.normalWS);
                float3 v = normalize(i.viewDirWS);
                Light mainLight = GetMainLight();
                half3 L = mainLight.direction; // already normalized by URP GetMainLight

                half ndl = dot(n, L);
                half wrap = saturate((ndl + 0.35h) / 1.35h);

                half rim = pow(1.0h - saturate(dot(n, v)), _RimPower) * _RimStrength;

                float3 h = normalize(L + v);
                half specBase = saturate(dot(n, h));
                half s2 = specBase * specBase;
                half s4 = s2 * s2;
                half s8 = s4 * s4;
                half s16 = s8 * s8;
                half s32 = s16 * s16;
                // exact integer powers without pow(): x^64 and x^14
                half specTight = (s32 * s32) * _SpecStrength;
                half specWide = (s8 * s4 * s2) * _SpecStrength * 0.22h;

                // cool studio fill from the opposite side gives the volume more shape
                const half3 fillDir = half3(-0.4467h, 0.2978h, -0.8437h);
                half fill = saturate(dot(n, fillDir) * 0.5h + 0.5h);

                // hemisphere ambient: cool light from above, dark bounce from below
                half hemi = n.y * 0.5h + 0.5h;
                half3 amb = lerp(half3(0.030h, 0.050h, 0.060h), half3(0.085h, 0.135h, 0.150h), hemi);

                half3 col = _BaseColor.rgb * (wrap * mainLight.color + amb + fill * _FillColor.rgb * 0.55h)
                          + _RimColor.rgb * rim * (0.65h + 0.35h * saturate(ndl + 0.5h))
                          + mainLight.color * (specTight + specWide)
                          + _Emission.rgb;
                return half4(col, 1.0h);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            ZWrite On
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _RimColor;
                half4 _FillColor;
                half4 _Emission;
                half _RimPower;
                half _RimStrength;
                half _SpecStrength;
                float _SectionEnabled;
                float _SectionPos;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionOS : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.positionOS = v.positionOS.xyz;
                return o;
            }

            half frag(Varyings i) : SV_Target
            {
                if (_SectionEnabled > 0.5 && i.positionOS.z < _SectionPos) discard;
                return 0;
            }
            ENDHLSL
        }
    }
    Fallback Off
}
