Shader "Custom/FireMovement"{
    Properties{
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainTexture] _BaseMap("Base Map", 2D) = "white" {}
    }

    SubShader{
    	Cull Back
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass{
        	Cull Back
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

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN){
                Varyings OUT;
                //float2x2 transform = float2x2(_CosTime.w, -_SinTime.w, _SinTime.w, _CosTime.w);
                float3 np = IN.positionOS.xyz;
                //np.z*=(_SinTime.w+2)*.5;
                //np.xz = mul(np.xz, transform);
                //if (abs(IN.positionOS.y)!=0){
                //	np.xyz = IN.positionOS.xyz;
                //}

               	OUT.positionHCS = TransformObjectToHClip(np);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target{
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv) * _BaseColor;
                return color;
            }
            ENDHLSL
        }
    }
}
