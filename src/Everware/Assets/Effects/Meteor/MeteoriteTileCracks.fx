#include "../Utilities.fxh"

sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

float Progress;

float2 ScreenPosition;
float2 ScreenResolution;

float2 NoiseScale;
float2 NoiseResolution;

float4 OutlineColor1;
float4 OutlineColor2;

float4 DodgeColor;
float4 DodgeColor2;

float4 CrackColors[3];

texture Lightmap;
sampler2D LightmapSampler = sampler_state
{
    Texture = (Lightmap);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = POINT;
    MinFilter = POINT;
    Mipfilter = POINT;
};

texture CrackTexture;
float2 CrackResolution;
sampler2D CrackSampler = sampler_state
{
    Texture = (CrackTexture);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = LINEAR;
    MinFilter = LINEAR;
    Mipfilter = LINEAR;
};

texture NoiseTexture;
sampler2D NoiseSampler = sampler_state
{
    Texture = (NoiseTexture);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = LINEAR;
    MinFilter = LINEAR;
    Mipfilter = LINEAR;
};


bool equals(float4 col1, float4 col2)
{
    return col1.r == col2.r && col1.g == col2.g && col1.b == col2.b && col1.a == col2.a;
}

float4 Effect(float2 coords : TEXCOORD0, float4 color : COLOR0) : COLOR0
{
    float4 light = tex2D(LightmapSampler, coords);
    
    float4 col = tex2D(uImage0, coords);
    
    float2 factor = float2(1.0, 1.0) / NoiseResolution * ScreenResolution;
    float2 crackFactor = float2(1.0, 1.0) / CrackResolution * ScreenResolution;
    
    float4 noise = tex2D(CrackSampler, pixelateCoords((coords * crackFactor) + (ScreenPosition * crackFactor), ScreenResolution / crackFactor / 2.0));
    
    float4 noise2 = tex2D(NoiseSampler, pixelateCoords((coords * factor) + (ScreenPosition * factor) + float2(0.0, Progress), ScreenResolution / factor / 2.0));
    noise2 *= tex2D(CrackSampler, pixelateCoords((coords * crackFactor) + (ScreenPosition * crackFactor) + float2(0.0, -Progress / 1.5), ScreenResolution / crackFactor / 2.0));
    
    float4 noise3 = tex2D(NoiseSampler, (coords * float2(3.0, 3.0)) + (ScreenPosition * factor) + float2(0.0, Progress));
    
    float noiseThresholds[3] = {0.4, 0.6, 0.8};
    
    float xx = 0.015;
    xx *= 1.0;

    float yy = xx + 0.006;
    float yy2 = xx + 0.012;
    
    if (col.a == 1.0 && !equals(col, DodgeColor) && !equals(col, DodgeColor2))
    {
        float4 add = float4(noise3.r * 0.35, noise3.r * 0.35, noise3.r * 0.1, 0.0);
        for (int i = 0; i < 3; i++)
        {
            if (xx > 0.01)
            {
                if (noise.r > noiseThresholds[i] - xx && noise.r < noiseThresholds[i] + xx)
                {
                    float aa = floor(lerp(2.5, 0.0, abs(noiseThresholds[i] - noise.r) / xx));
                    aa = lerp(aa, 3.0, noise2.r);
                    aa = clamp(aa, 0.0, 2.0);
                    return CrackColors[floor(aa)] + add;
                }
            }
            if (noise.r > noiseThresholds[i] - yy && noise.r < noiseThresholds[i] + yy)
            {
                return (OutlineColor2) * light;
            }
            if (noise.r > noiseThresholds[i] - yy2 && noise.r < noiseThresholds[i] + yy2)
            {
                return (OutlineColor1 - add) * light;
            }
        }
    }

    return col * light * float4(1.0, 1.0, 1.0, 1.0);
}

technique Shader
{
    pass Glow
    {
        PixelShader = compile ps_3_0 Effect();
    }
}