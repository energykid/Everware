#include "../Utilities.fxh"
#include "../Paint.fxh"

sampler uImage0 : register(s0);

float2 ScreenPosition;
float2 ScreenResolution;

float4 ShineColor;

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

texture Paintmap;
sampler2D PaintmapSampler = sampler_state
{
    Texture = (Paintmap);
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
bool edgePixel(float2 coords, float2 pixSize, sampler smp)
{
    float2 offsets[4] = {
        float2(0, 1),
        float2(1, 0),
        float2(0, -1),
        float2(-1, 0)
    };
    float4 zero = float4(0.0, 0.0, 0.0, 0.0);
    if (tex2D(smp, coords).a < 0.1) return false;
    return equals(tex2D(smp, coords + (pixSize * offsets[0])), zero) ||
        equals(tex2D(smp, coords + (pixSize * offsets[1])), zero) ||
            equals(tex2D(smp, coords + (pixSize * offsets[2])), zero) ||
                equals(tex2D(smp, coords + (pixSize * offsets[3])), zero);
}

float4 Effect(float2 coords : TEXCOORD0, float4 color : COLOR0) : COLOR0
{
    float4 light = tex2D(LightmapSampler, coords);
    
    float4 paint = tex2D(PaintmapSampler, coords);
    
    float4 col = tex2D(uImage0, coords);
    
    float2 crackFactor = float2(1.0, 1.0) / CrackResolution * ScreenResolution;
    float4 col2 = tex2D(CrackSampler, (coords * crackFactor) + (ScreenPosition * crackFactor));
    
    float2 shineFactor = float2(1.0, 1.0) / ShineResolution * ScreenResolution;
    float4 shine = tex2D(ShineSampler, (coords * shineFactor) + (ScreenPosition * shineFactor / 1.5));
    
    float4 baseCompositeLightColor = float4(0.0, 0.0, 0.0, 0.0);
    float4 compositeLightColor = float4(0.0, 0.0, 0.0, 0.0);
    
    float2 pixelLength = float2(1.0, 1.0) / ScreenResolution * 2.0;
    float2 clampedCoords = pixelateCoords(coords, ScreenResolution / 2.0);
    
    float2 offsets[3] = {
        float2(0, -1),
        float2(-1, 0),
        float2(1, 0)
    };
    
    float2 lightingOffset = float2(1.0, 1.0) / ScreenResolution * 4.0;

    for (int i = 0; i < 3; i++)
    {
        float factor = 0.5;
        if (i >= 1) factor = 0.2;
        if (edgePixel(coords + (offsets[i] * pixelLength), pixelLength, uImage0) && tex2D(uImage0, coords).a == 1.0)
        {
            compositeLightColor = lerp(compositeLightColor, tex2D(LightmapSampler, coords + (lightingOffset * offsets[i])), factor);
            compositeLightColor = lerp(compositeLightColor, tex2D(LightmapSampler, coords + (lightingOffset * offsets[i] * 2.0)), factor);
            compositeLightColor = lerp(compositeLightColor, tex2D(LightmapSampler, coords + (lightingOffset * offsets[i] * 4.0)), factor);
            compositeLightColor = lerp(compositeLightColor, tex2D(LightmapSampler, coords + (lightingOffset * offsets[i] * 7.0)), factor);
        }
    }
    
    compositeLightColor.r *= 0.65;
    compositeLightColor.g *= 0.65;
    
    if (edgePixel(coords, pixelLength, uImage0)) compositeLightColor = baseCompositeLightColor;
    
    col2 = parsePaint(col2, paint);
    
    col = lerp(col, float4(0.2, 0.2, 0.5, col.a), avg(compositeLightColor.rgb));
    
    if (col.a < 1.0) return float4(0.0, 0.0, 0.0, 0.0);
    return col * light * float4(col2.r, col2.g, col2.b, 1.0) + parsePaint(shine * ShineColor * light, paint) + compositeLightColor;
}

technique Shader
{
    pass Glow
    {
        PixelShader = compile ps_3_0 Effect();
    }
}