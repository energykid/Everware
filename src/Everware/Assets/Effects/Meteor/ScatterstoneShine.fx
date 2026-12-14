#include "../Utilities.fxh"

sampler uImage0 : register(s0);

float2 ScreenPosition;
float2 ScreenResolution;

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

texture ShineTexture;
float2 ShineResolution;
sampler2D ShineSampler = sampler_state
{
    Texture = (ShineTexture);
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
    
    float2 crackFactor = float2(1.0, 1.0) / CrackResolution * ScreenResolution;
    float4 col2 = tex2D(CrackSampler, (coords * crackFactor) + (ScreenPosition * crackFactor));
    
    float2 shineFactor = float2(1.0, 1.0) / ShineResolution * ScreenResolution;
    float4 shine = tex2D(ShineSampler, (coords * shineFactor) + (ScreenPosition * shineFactor / 1.5));
    
    if (col.a < 1.0) return float4(0.0, 0.0, 0.0, 0.0);
    return col * float4(col2.r, col2.g, col2.b, 1.0) + (shine * float4(0.2, 0.2, 0.35, 1.0));
}

technique Shader
{
    pass Glow
    {
        PixelShader = compile ps_3_0 Effect();
    }
}