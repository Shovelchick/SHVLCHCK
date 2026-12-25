// Places one corner of a lit mesh in the world, and says which way the surface faces there.
// SDL's rules for Direct3D 12: inputs are named TEXCOORD<location>, and the uniform buffers of a vertex shader are in space1.

cbuffer Scene : register(b0, space1)
{
    float4x4 WorldToClip;
};

cbuffer Placement : register(b1, space1)
{
    // These come from MeshUniforms.cs, in the same order.
    float4x4 MeshToWorld;
    float4 Tint;
    float4x4 NormalToWorld;
};

struct MeshInput
{
    // These come from GpuMeshVertex.cs, in the same order.
    float3 Position : TEXCOORD0;
    float2 TextureCoordinates : TEXCOORD1;
    float4 Color : TEXCOORD2;
    float3 Normal : TEXCOORD3;
};

struct LitCorner
{
    // With smooth edges, the middle of a pixel can be outside the triangle. A centroid is always inside, so that the edge
    // does not show the other side of the texture. With one sample for each pixel, it is the middle.
    centroid float2 TextureCoordinates : TEXCOORD0;
    centroid float4 Color : TEXCOORD1;
    centroid float3 Normal : TEXCOORD2;
    centroid float3 WorldPosition : TEXCOORD3;
    float4 Position : SV_Position;
};

LitCorner main(MeshInput input)
{
    float4 color = input.Color * Tint;
    float4 worldPosition = mul(MeshToWorld, float4(input.Position, 1.0));

    LitCorner output;
    output.Position = mul(WorldToClip, worldPosition);
    output.TextureCoordinates = input.TextureCoordinates;
    output.Color = float4(color.rgb * color.a, color.a);
    output.Normal = mul(NormalToWorld, float4(input.Normal, 0.0)).xyz;
    output.WorldPosition = worldPosition.xyz;
    return output;
}
