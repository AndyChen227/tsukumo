// Final step of the desktop view: averages the oversampled character picture
// down to window size and writes colour the way the Windows compositor wants
// it (multiplied by alpha after gamma), so edges get no white or black halo.
Shader "Hidden/Tsukumo/DesktopPresent"
{
    Properties { _MainTex ("Source", 2D) = "black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always Blend Off ColorMask RGBA

        CGINCLUDE
        #pragma target 4.5
        #include "UnityCG.cginc"

        sampler2D _MainTex;
        float4 _MainTex_TexelSize;
        int _Oversample;

        float4 Average(float2 uv)
        {
            int n = max(1, _Oversample);
            float4 sum = 0;
            [loop] for (int y = 0; y < n; y++)
            [loop] for (int x = 0; x < n; x++)
            {
                float2 offset = float2(x, y) - (n - 1) * 0.5;
                sum += tex2Dlod(_MainTex, float4(uv + offset * _MainTex_TexelSize.xy, 0, 0));
            }
            return sum / (n * n);
        }
        ENDCG

        Pass
        {
            Name "Present"
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag(v2f_img i) : SV_Target
            {
                float4 c = Average(i.uv);
                float alpha = saturate(c.a);
                if (alpha <= 0.001) return 0;
                float3 color = saturate(c.rgb / alpha);
                #ifndef UNITY_COLORSPACE_GAMMA
                    color = LinearToGammaSpace(color) * alpha;
                    color = GammaToLinearSpace(color);
                #else
                    color *= alpha;
                #endif
                return float4(color, alpha);
            }
            ENDCG
        }

        Pass
        {
            Name "Mask"
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            float4 frag(v2f_img i) : SV_Target { return Average(i.uv).aaaa; }
            ENDCG
        }
    }
    Fallback Off
}
