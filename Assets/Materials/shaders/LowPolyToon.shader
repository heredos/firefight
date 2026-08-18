Shader "Custom/LowPolyToon" {
    Properties {
        _Albedo("Albedo Color", Color) = (1, 1, 1, 1)
        _ShadowColor("Shadow Color", Color) = (0.3, 0.3, 0.4, 1)
        _ShadowStep("Shadow Step", Range(0, 1)) = 0.5
        _Steps("Toon Steps", Range(2, 8)) = 3
        _RimColor("Rim Color", Color) = (1, 1, 1, 1)
        _RimIntensity("Rim Intensity", Range(0, 1)) = 0.2
        _RimPower("Rim Power", Range(1, 8)) = 3
    }
    SubShader {
        Pass {
            Name "ToonForward"
            Tags {
                "RenderType" = "Opaque"
                "RenderPipeline" = "UniversalPipeline"
                "LightMode" = "UniversalForward"
            }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
            };

            struct Varyings {
                float4 positionHCS : SV_POSITION;
                nointerpolation float3 normalWS : TEXCOORD0;
                nointerpolation float3 viewDirWS : TEXCOORD1;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _Albedo;
                half4 _ShadowColor;
                float _ShadowStep;
                float _Steps;
                half4 _RimColor;
                float _RimIntensity;
                float _RimPower;
            CBUFFER_END

            Varyings vert(Attributes IN) {
                Varyings OUT;
                float3 positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.positionHCS = TransformWorldToHClip(positionWS);
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.viewDirWS = GetWorldSpaceNormalizeViewDir(positionWS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target {
                float3 N = normalize(IN.normalWS);
                float3 V = normalize(IN.viewDirWS);

                Light mainLight = GetMainLight();
                float3 L = mainLight.direction;
                half3 lightColor = mainLight.color * mainLight.distanceAttenuation;

                float NdotL = dot(N, L) * 0.5 + 0.5;

                float stepSize = 1.0 / _Steps;
                float quantized = floor(NdotL / stepSize) * stepSize;

                half3 toonFactor = lerp(_ShadowColor.rgb, 1.0, smoothstep(_ShadowStep - 0.1, _ShadowStep + 0.1, quantized));

                half3 finalColor = _Albedo.rgb * toonFactor * lightColor;

                half3 ambient = SampleSH(N) * _Albedo.rgb;
                finalColor += ambient * 0.2;

                float NdotV = saturate(dot(N, V));
                float fresnel = pow(1.0 - NdotV, _RimPower);
                finalColor += _RimColor.rgb * fresnel * _RimIntensity;

                return half4(finalColor, _Albedo.a);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Simple Lit"
}
