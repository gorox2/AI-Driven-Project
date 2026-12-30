Shader "CaveOfGold/Distance"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Varyings
            {
                float4 position : SV_POSITION;
                half4 tint : COLOR;
            };

            Varyings Vertex(float3 position : POSITION, half4 tint : COLOR)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.tint = tint;
                return output;
            }

            half4 Fragment(Varyings input) : SV_Target
            {
                return input.tint;
            }
            ENDHLSL
        }
    }
}
