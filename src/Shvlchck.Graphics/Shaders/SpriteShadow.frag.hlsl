// Draws a sprite into the shadow map, which keeps only how near to the light the sprite is.
// SDL's rules for Direct3D 12: the textures and samplers of a fragment shader are in space2.

Texture2D<float4> SheetTexture : register(t0, space2);
SamplerState SheetSampler : register(s0, space2);

struct SpriteCorner
{
    float2 TextureCoordinates : TEXCOORD0;
    nointerpolation float4 TextureArea : TEXCOORD1;
    float4 Tint : TEXCOORD2;
};

void main(SpriteCorner input)
{
    // Stays half a pixel inside the region, as in Sprite.frag.hlsl.
    float2 sheetSize;
    SheetTexture.GetDimensions(sheetSize.x, sheetSize.y);
    float2 halfPixel = 0.5 / sheetSize;
    float2 coordinates = clamp(
        input.TextureCoordinates,
        input.TextureArea.xy + halfPixel,
        input.TextureArea.zw - halfPixel);

    // A shadow map has no half shadows, so a point of the sprite either throws one or not.
    clip((SheetTexture.Sample(SheetSampler, coordinates).a * input.Tint.a) - 0.5);
}
