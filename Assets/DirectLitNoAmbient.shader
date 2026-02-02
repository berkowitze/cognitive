Shader "Universal Render Pipeline/DirectLitNoAmbient"
{
    Properties
    {
        _BaseMap("Base Map", 2D) = "white" {}
        _BaseColor("Base Color", Color) = (1,1,1,1)
        _BumpMap("Normal Map", 2D) = "bump" {}
        _BumpScale("Normal Scale", Float) = 1.0
        [HDR]_EmissionColor("Emission Color", Color) = (0,0,0,1)
        _EmissionMap("Emission Map", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fragment _ _LIGHT_LAYERS
            
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/SpaceTransforms.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 tangentOS  : TANGENT;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float3 normalWS   : TEXCOORD1;
                float2 uv         : TEXCOORD2;
                float3 tangentWS  : TEXCOORD3;
                float3 bitangentWS: TEXCOORD4;
            };

            sampler2D _BaseMap;
            float4 _BaseMap_ST;
            float4 _BaseColor;
            sampler2D _BumpMap;
            float4 _BumpMap_ST;
            float _BumpScale;
            sampler2D _EmissionMap;
            float4 _EmissionMap_ST;
            float4 _EmissionColor;

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.normalWS   = normalize(TransformObjectToWorldNormal(IN.normalOS));
                OUT.tangentWS  = normalize(TransformObjectToWorldDir(IN.tangentOS.xyz));
                OUT.bitangentWS = normalize(cross(OUT.normalWS, OUT.tangentWS) * IN.tangentOS.w);
                OUT.positionCS = TransformWorldToHClip(OUT.positionWS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                return OUT;
            }

            float4 frag(Varyings IN) : SV_Target
            {
                // Sample normal map and unpack
                float3 normalTS = UnpackNormalScale(tex2D(_BumpMap, IN.uv), _BumpScale);
                
                // Transform normal from tangent space to world space
                float3 N = normalize(normalTS.x * IN.tangentWS + normalTS.y * IN.bitangentWS + normalTS.z * IN.normalWS);
                float3 V = normalize(_WorldSpaceCameraPos - IN.positionWS);

                // Minimal but CORRECT InputData setup for URP direct lighting
            InputData inputData;
            ZERO_INITIALIZE(InputData, inputData);

            inputData.positionWS = IN.positionWS;
            inputData.normalWS = N;
            inputData.viewDirectionWS = V;

            // REQUIRED for correct attenuation of additional lights
            #ifdef _ADDITIONAL_LIGHTS
            inputData.shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
            #endif

            // Disable all indirect light (no ambient, no GI, no reflections)
            inputData.bakedGI = float3(0,0,0);

            // Optional but avoids NaN fog in some configs
            inputData.fogCoord = ComputeFogFactor(IN.positionCS.z);
                float3 albedo = tex2D(_BaseMap, IN.uv).rgb * _BaseColor.rgb;
                float3 color = 0;

                // MAIN LIGHT with shadow and layer support
                #if defined(_MAIN_LIGHT_SHADOWS) || defined(_MAIN_LIGHT_SHADOWS_CASCADE)
                    float4 shadowCoord = TransformWorldToShadowCoord(IN.positionWS);
                    Light mainLight = GetMainLight(shadowCoord);
                #else
                    Light mainLight = GetMainLight();
                #endif
                
                if (mainLight.color.r + mainLight.color.g + mainLight.color.b > 0.0001)
                {
                    float NdotL = saturate(dot(N, mainLight.direction));
                    color += NdotL * mainLight.color * mainLight.shadowAttenuation;
                }

                // ADDITIONAL POINT + SPOT LIGHTS with layer support
                uint count = GetAdditionalLightsCount();
                #if defined(_LIGHT_LAYERS)
                uint meshRenderingLayers = GetMeshRenderingLayer();
                #endif
                
                for (uint i = 0; i < count; i++)
                {
                    Light light = GetAdditionalLight(i, inputData.positionWS);
                    
                    #if defined(_LIGHT_LAYERS)
                        // Filter by rendering layers
                        if ((light.layerMask & meshRenderingLayers) == 0)
                            continue;
                    #endif

                    float NdotL = saturate(dot(N, light.direction));
                    float atten = light.distanceAttenuation * light.shadowAttenuation;

                    color += NdotL * light.color * atten;
                }

                // Add emissive contribution
                float3 emission = tex2D(_EmissionMap, IN.uv).rgb * _EmissionColor.rgb;
                
                return float4(color * albedo + emission, 1.0);
            }
            ENDHLSL
        }
    }
}
