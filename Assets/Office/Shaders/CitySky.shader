// The sky over the city: a gradient, the sun and its glow, drifting clouds, and stars at night.
Shader "Office/City Sky"
{
    Properties
    {
        _Top ("Top", Color) = (0.16, 0.36, 0.70, 1)
        _Horizon ("Horizon", Color) = (0.68, 0.80, 0.90, 1)
        _Glow ("Glow around the sun", Color) = (1, 0.9, 0.75, 1)
        _Cloud ("Clouds in the light", Color) = (1, 1, 1, 1)
        _Shade ("Clouds in the shade", Color) = (0.62, 0.69, 0.78, 1)
        _Sun ("Towards the sun", Vector) = (0, 1, 0, 0)
        _Disc ("Strength of the sun", Float) = 12
        _Stars ("Stars", Range(0, 1)) = 0
        _Cover ("Cloud cover", Range(0, 1)) = 0.45
    }
    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
            half4 _Top, _Horizon, _Glow, _Cloud, _Shade;
            float4 _Sun;
            float _Disc, _Stars, _Cover;
            CBUFFER_END

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 way : TEXCOORD0;
            };

            Varyings vert(float4 vertex : POSITION)
            {
                Varyings o;
                o.position = TransformObjectToHClip(vertex.xyz);
                o.way = vertex.xyz;
                return o;
            }

            float Hash(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float Noise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }

            float Clouds(float2 p)
            {
                float sum = 0, size = 0.5;
                for (int i = 0; i < 5; i++)
                {
                    sum += Noise(p) * size;
                    p = mul(float2x2(1.6, 1.2, -1.2, 1.6), p);
                    size *= 0.5;
                }
                return sum;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float3 way = normalize(i.way);
                float3 sun = normalize(_Sun.xyz);
                float up = saturate(way.y);
                float3 color = lerp(_Horizon.rgb, _Top.rgb, 1 - pow(1 - up, 3.2));
                float near = saturate(dot(way, sun));
                float glow = pow(near, 6) * 0.35 + pow(near, 60) * 0.5;
                color += _Glow.rgb * glow * (0.35 + 0.65 * pow(1 - up, 2));

                if (_Stars > 0.01 && way.y > 0.02)
                {
                    float2 grid = way.xz / (way.y + 0.35) * 90;
                    float star = Hash(floor(grid));
                    float spot = saturate(1 - length(frac(grid) - 0.5) * 3.2);
                    color += step(0.985, star) * spot * _Stars * (0.4 + 0.6 * Hash(floor(grid) + 7));
                }
                color += _Glow.rgb * smoothstep(0.99955, 0.9998, dot(way, sun)) * _Disc;

                if (way.y > 0.01)
                {
                    float2 at = way.xz / (way.y + 0.12) * 1.1 + _Time.y * float2(0.004, 0.0015);
                    float here = Clouds(at);
                    float edge = 0.78 - _Cover * 0.5;
                    float cover = smoothstep(edge, edge + 0.2, here) * smoothstep(0.01, 0.2, way.y);
                    float thick = smoothstep(edge, edge + 0.38, here + (here - Clouds(at + sun.xz * 0.12)) * 1.5);
                    float3 cloud = lerp(_Cloud.rgb, _Shade.rgb, thick) + _Glow.rgb * pow(near, 8) * 0.5;
                    color = lerp(color, cloud, cover * 0.88);
                }
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
