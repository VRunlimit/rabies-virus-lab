Shader "VirusLab/Backdrop"
{
    Properties
    {
        _TopColor ("Top Color", Color) = (0.030, 0.095, 0.115, 1)
        _HorizonColor ("Horizon Color", Color) = (0.012, 0.042, 0.052, 1)
        _BottomColor ("Bottom Color", Color) = (0.003, 0.008, 0.010, 1)
        _GlowColor ("Glow Color", Color) = (0.085, 0.300, 0.260, 1)
        _GlowStrength ("Glow Strength", Range(0, 2)) = 1.35
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }

        Pass
        {
            Name "Backdrop"
            Tags { "LightMode" = "UniversalForward" }
            Cull Front
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TopColor;
                half4 _HorizonColor;
                half4 _BottomColor;
                half4 _GlowColor;
                half _GlowStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 dirOS : TEXCOORD0;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.dirOS = normalize(v.positionOS.xyz);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 d = normalize(i.dirOS);
                half3 col;
                if (d.y >= 0.0h)
                    col = lerp(_HorizonColor.rgb, _TopColor.rgb, saturate(d.y * 1.25h));
                else
                    col = lerp(_HorizonColor.rgb, _BottomColor.rgb, saturate(-d.y * 1.6h));

                // soft studio glow behind the model (+Z from the default camera)
                half back = saturate(d.z);
                col += _GlowColor.rgb * pow(back, 5.0h) * _GlowStrength;

                return half4(col, 1.0h);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
