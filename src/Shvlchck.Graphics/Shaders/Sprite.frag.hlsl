// Colors one pixel of a sprite. Textures and tints are premultiplied, which means the color is already scaled by alpha.
// SDL's rules for Direct3D 12: the textures and samplers of a fragment shader are in space2.

Texture2D<float4> SheetTexture : register(t0, space2);
SamplerState SheetSampler : register(s0, space2);

struct SpriteCorner
{
    float2 TextureCoordinates : TEXCOORD0;
    nointerpolation float4 TextureArea : TEXCOORD1;
    float4 Tint : TEXCOORD2;
};

float4 main(SpriteCorner input) : SV_Target0
{
    // Stays half a pixel inside the region, so that smoothing never picks up a neighbor on the same sheet.
    float2 sheetSize;
    SheetTexture.GetDimensions(sheetSize.x, sheetSize.y);
    float2 halfPixel = 0.5 / sheetSize;
    float2 coordinates = clamp(
        input.TextureCoordinates,
        input.TextureArea.xy + halfPixel,
        input.TextureArea.zw - halfPixel);

    return SheetTexture.Sample(SheetSampler, coordinates) * input.Tint;
}
