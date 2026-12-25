// Colors one pixel of a lit mesh. Textures and colors are premultiplied, which means the color is already scaled by alpha.
// SDL's rules for Direct3D 12: the textures and samplers of a fragment shader are in space2, and its uniform buffers in space3.

Texture2D<float4> MeshTexture : register(t0, space2);
SamplerState MeshSampler : register(s0, space2);
Texture2D<float> ShadowMap : register(t1, space2);
SamplerComparisonState ShadowSampler : register(s1, space2);

cbuffer Lighting : register(b0, space3)
{
    // These come from LightUniforms.cs, in the same order.
    float4x4 WorldToShadow;
    float3 TowardLight;
    float ShadowPixelSize; // In world units.
    float3 DirectLight;
    float Unused1;
    float3 AmbientLight;
    float Unused2;
};

struct LitCorner
{
    // With smooth edges, the middle of a pixel can be outside the triangle. A centroid is always inside, so that the edge
    // does not show the other side of the texture. With one sample for each pixel, it is the middle.
    centroid float2 TextureCoordinates : TEXCOORD0;
    centroid float4 Color : TEXCOORD1;
    centroid float3 Normal : TEXCOORD2;
    centroid float3 WorldPosition : TEXCOORD3;
};

// Shadows start to fade at this part of their distance.
static const float FadeStart = 0.9;

// The colors in textures are sRGB, a scale made for the eye. Light can only be added up and multiplied on a linear scale.
float3 ToLinear(float3 color)
{
    float3 dark = color / 12.92;
    float3 bright = pow((max(color, 0.04045) + 0.055) / 1.055, 2.4);
    return lerp(bright, dark, step(color, 0.04045));
}

float3 FromLinear(float3 color)
{
    float3 dark = color * 12.92;
    float3 bright = (1.055 * pow(max(color, 0.0031308), 1.0 / 2.4)) - 0.055;
    return lerp(bright, dark, step(color, 0.0031308));
}

// Gives how much of the light with a direction arrives: 0 in a shadow and 1 outside.
float FindLightThatArrives(float3 worldPosition, float3 normal, float facing)
{
    // One pixel of the shadow map covers a piece of the surface, whose far side would otherwise be in its own shadow. Looking
    // from a point a little above the surface prevents that. The more the light grazes the surface, the higher it must be.
    float grazing = sqrt(saturate(1.0 - (facing * facing)));
    float3 position = worldPosition + (normal * ShadowPixelSize * (0.5 + (3.0 * grazing)));
    float3 inShadowMap = mul(WorldToShadow, float4(position, 1.0)).xyz;

    // Y points up in the map's space and down in its texture.
    float2 center = float2(0.5 + (inShadowMap.x * 0.5), 0.5 - (inShadowMap.y * 0.5));
    float2 mapSize;
    ShadowMap.GetDimensions(mapSize.x, mapSize.y);

    float sum = 0.0;

    for (int y = -1; y <= 1; y++)
    {
        for (int x = -1; x <= 1; x++)
        {
            sum += ShadowMap.SampleCmpLevelZero(ShadowSampler, center + (float2(x, y) / mapSize), inShadowMap.z);
        }
    }

    // The map covers a ball around the camera's target, which has a radius of 1 here.
    float distanceFromTarget = length(float3(inShadowMap.xy, (inShadowMap.z * 2.0) - 1.0));
    float fade = saturate((distanceFromTarget - FadeStart) / (1.0 - FadeStart));
    return lerp(sum / 9.0, 1.0, fade);
}

float4 main(LitCorner input) : SV_Target0
{
    float4 color = MeshTexture.Sample(MeshSampler, input.TextureCoordinates) * input.Color;

    float3 normal = normalize(input.Normal);
    float facing = saturate(dot(normal, TowardLight));
    float arriving = FindLightThatArrives(input.WorldPosition, normal, facing);
    float3 light = AmbientLight + (DirectLight * facing * arriving);

    // The color must not be scaled by its alpha while the light changes it. The small number prevents a division by 0.
    float3 surface = ToLinear(color.rgb / max(color.a, 0.0001));
    return float4(FromLinear(saturate(surface * light)) * color.a, color.a);
}
