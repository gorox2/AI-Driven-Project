Shader "CaveOfGold/Valley"
{
    Properties
    {
        _MainTex ("Town", 2D) = "white" {}
        _Forest ("Forest", 2D) = "white" {}
        _Width ("Span in metres", Float) = 320
        _Transition ("Ravine start", Float) = 400
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);
            TEXTURE2D(_Forest);
            SAMPLER(sampler_Forest);
            CBUFFER_START(UnityPerMaterial)
                float _Width;
                float _Transition;
            CBUFFER_END
            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float height : TEXCOORD1;
            };
            Varyings Vertex(float3 position : POSITION, float2 uv : TEXCOORD0)
            {
                Varyings output;
                output.position = TransformObjectToHClip(position);
                output.uv = uv;
                output.height = TransformWorldToView(TransformObjectToWorld(position)).y;
                return output;
            }
            half4 Fragment(Varyings input) : SV_Target
            {
                float x = (input.uv.x - 0.5) * _Width;
                float u = 1.0 - abs(frac((x + 20.0) / 80.0) * 2.0 - 1.0);
                float2 uv = float2(u, input.uv.y);
                half4 town = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                half4 forest = SAMPLE_TEXTURE2D(_Forest, sampler_Forest, uv + float2(0, 0.06));
                half4 layer = lerp(town, forest, smoothstep(_Transition - 4.0, _Transition + 4.0, x));
                float ground = smoothstep(-4.9, -3.5, input.height);
                layer.rgb *= lerp(0.58, 1.0, ground);
                return layer;
            }
            ENDHLSL
        }
    }
}
