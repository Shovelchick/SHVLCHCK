// Colors one pixel of a mesh. Textures and colors are premultiplied, which means the color is already scaled by alpha.
// SDL's rules for Direct3D 12: the textures and samplers of a fragment shader are in space2.

Texture2D<float4> MeshTexture : register(t0, space2);
SamplerState MeshSampler : register(s0, space2);

struct MeshCorner
{
    float2 TextureCoordinates : TEXCOORD0;
    float4 Color : TEXCOORD1;
};

float4 main(MeshCorner input) : SV_Target0
{
    return MeshTexture.Sample(MeshSampler, input.TextureCoordinates) * input.Color;
}
