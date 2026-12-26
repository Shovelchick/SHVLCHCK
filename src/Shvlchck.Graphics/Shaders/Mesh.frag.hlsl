// Colors one pixel of a mesh. Textures and colors are premultiplied, which means the color is already scaled by alpha.
// SDL's rules for Direct3D 12: the textures and samplers of a fragment shader are in space2.

Texture2D<float4> MeshTexture : register(t0, space2);
SamplerState MeshSampler : register(s0, space2);

struct MeshCorner
{
    // With smooth edges, the middle of a pixel can be outside the triangle. A centroid is always inside, so that the edge
    // does not show the other side of the texture. With one sample for each pixel, it is the middle.
    centroid float2 TextureCoordinates : TEXCOORD0;
    centroid float4 Color : TEXCOORD1;
};

float4 main(MeshCorner input) : SV_Target0
{
    return MeshTexture.Sample(MeshSampler, input.TextureCoordinates) * input.Color;
}
