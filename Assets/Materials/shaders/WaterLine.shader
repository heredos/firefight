Shader "Custom/WaterLine"{
    Properties{
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [SubColor] _SubColor("Sub Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader{
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass{
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes{
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct Varyings{
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                half4 _SubColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN){
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target{
            	float coef = sin((IN.uv.x+_Time*20-sin((IN.uv.y)*12)*0.1)*10)*0.5+0.5;
             	coef = floor(coef+0.5);
             	float4 color;
               	color = _BaseColor*coef+_SubColor*(1-coef);
                return color;
            }
            ENDHLSL
        }
    }
}
