sampler uImage0 : register(s0);
sampler uImage1 : register(s1);

float4 ColorEffect(float2 coords : TEXCOORD0, float4 color : COLOR0) : COLOR0
{
    float4 col = tex2D(uImage0, coords);
    
    return float4(color.rgb, col.a);
}
technique ColorShader
{
    pass ColorEffect
    {
        PixelShader = compile ps_2_0 ColorEffect();
    }
}
