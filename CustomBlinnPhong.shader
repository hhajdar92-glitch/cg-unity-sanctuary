Shader "Custom/BlinnPhongLit"
{
    Properties
    {
        _BaseColor ("Base Color", Color) = (0.75, 0.7, 0.6, 1)
        _SpecColor ("Specular Color", Color) = (1, 0.95, 0.85, 1)
        _Shininess ("Shininess", Range(4, 128)) = 32
        _BumpMap ("Normal Map", 2D) = "bump" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes { float4 positionOS : POSITION; float3 normalOS : NORMAL; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionHCS : SV_POSITION; float3 normalWS : TEXCOORD0; float3 posWS : TEXCOORD1; float2 uv : TEXCOORD2; };

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _SpecColor;
                float _Shininess;
                float4 _BumpMap_ST;
            CBUFFER_END

            TEXTURE2D(_BumpMap); SAMPLER(sampler_BumpMap);

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                VertexPositionInputs pos = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionHCS = pos.positionCS;
                OUT.posWS = pos.positionWS;
                OUT.normalWS = TransformObjectToWorldNormal(IN.normalOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BumpMap);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                Light mainLight = GetMainLight();
                float3 N = normalize(IN.normalWS);
                float3 L = normalize(mainLight.direction);
                float3 V = normalize(GetCameraPositionWS() - IN.posWS);
                float3 H = normalize(L + V);

                float NdotL = saturate(dot(N, L));
                float spec = pow(saturate(dot(N, H)), _Shininess);

                float3 color = _BaseColor.rgb * mainLight.color * NdotL
                             + _SpecColor.rgb * mainLight.color * spec * 0.6
                             + _BaseColor.rgb * 0.15;
                return half4(color, 1.0);
            }
            ENDHLSL
        }
    }
}