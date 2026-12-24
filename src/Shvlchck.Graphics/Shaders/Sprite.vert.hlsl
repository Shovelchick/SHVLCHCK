// Makes one sprite from four corners. Every sprite in a batch is one instance, so the graphics card builds the corners.
// SDL's rules for Direct3D 12: inputs are named TEXCOORD<location>, and the uniform buffers of a vertex shader are in space1.

cbuffer Scene : register(b0, space1)
{
    // These come from SceneUniforms.cs, in the same order.
    float4x4 WorldToClip;

    // Which way the right side and the top of a sprite point, for each SpriteFacing.
    float4 RightOf[3];
    float4 UpOf[3];
};

struct SpriteInput
{
    // These come from SpriteInstance.cs, in the same order.
    float3 Center : TEXCOORD0;
    float Rotation : TEXCOORD1;
    float2 Size : TEXCOORD2;
    float4 TextureArea : TEXCOORD3;
    float4 Tint : TEXCOORD4;
    uint Facing : TEXCOORD5;
    uint CornerNumber : SV_VertexID;
};

struct SpriteCorner
{
    float2 TextureCoordinates : TEXCOORD0;
    nointerpolation float4 TextureArea : TEXCOORD1;
    float4 Tint : TEXCOORD2;
    float4 Position : SV_Position;
};

SpriteCorner main(SpriteInput input)
{
    // The four corners in the order of a triangle strip: bottom left, bottom right, top left, top right.
    float2 corner = float2(input.CornerNumber & 1, input.CornerNumber >> 1);
    float2 offset = (corner - 0.5) * input.Size;

    float sine;
    float cosine;
    sincos(input.Rotation, sine, cosine);
    float2 turned = float2(
        (offset.x * cosine) - (offset.y * sine),
        (offset.x * sine) + (offset.y * cosine));

    float3 position = input.Center + (RightOf[input.Facing].xyz * turned.x) + (UpOf[input.Facing].xyz * turned.y);

    SpriteCorner output;
    output.Position = mul(WorldToClip, float4(position, 1.0));

    // Y points up in the world and down in a texture.
    output.TextureCoordinates = lerp(input.TextureArea.xy, input.TextureArea.zw, float2(corner.x, 1.0 - corner.y));
    output.TextureArea = input.TextureArea;
    output.Tint = float4(input.Tint.rgb * input.Tint.a, input.Tint.a);
    return output;
}
