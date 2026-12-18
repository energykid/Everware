#include "../Utilities.fxh"

sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

float Progress;
float2 NoiseScale;

float2 Resolution;
float2 Resolution2;
float2 ScreenPosition;

float4 StreakColor;
float4 VeinColor;

texture NoiseTexture;
sampler2D NoiseSampler = sampler_state
{
    Texture = (NoiseTexture);
    AddressU = WRAP;
    AddressV = WRAP;
    MagFilter = POINT;
    MinFilter = POINT;
    Mipfilter = POINT;
};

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

float4 GlowEffect(float2 coords : TEXCOORD0, float4 color : COLOR0) : COLOR0
{
    float2 offset = ScreenPosition / Resolution;

    float2 NoiseScale2 = float2(8.0, 5.0);

    float p = Progress / 100;

    float4 c = float4(color.r, color.g, color.b, 0.0);

    float4 col = tex2D(uImage0, coords);
    float4 lC = tex2D(LightmapSampler, coords);
    float4 light = lerp(lC, float4(1.0, 1.0, 1.0, 1.0), avg(lC.rgb));
    
    float2 a = pixelateCoords(coords * NoiseScale, Resolution / NoiseScale) + float2(0.0, p);
    
    float2 aa1 = pixelateCoords(ScreenPosition * NoiseScale, Resolution / NoiseScale);
    
    float4 col1 = tex2D(NoiseSampler, pixelateCoords(a, Resolution) + aa1);
    
    col1.r *= 1.25;
    
    float4 finalCol = col * pow(abs(0.5 + col1.r), 4.0) * lerp(c, float4(1.0, 1.0, 1.0, 0.0), color.r + color.g + color.b / 3.0);
    finalCol.a = 0.0;
    
    finalCol *= 0.5;
    
    if (col1.r > 0.75)
        return (col * (light * VeinColor)) + (finalCol * StreakColor);
        
    return col * (light * VeinColor);
}

technique GlowShader
{
    pass Glow
    {
        PixelShader = compile ps_3_0 GlowEffect();
    }
}