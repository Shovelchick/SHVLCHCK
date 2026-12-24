using System.Numerics;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>What the marble hit, from what the physics tell about a step.</summary>
public sealed class HitTests
{
    private static readonly Vector3 Slope = Vector3.Normalize(new Vector3(1f, 2f, 0f));

    [Fact]
    public void WhatWasTouchedDecidesTheKind()
    {
        Surface ground = CreateSurface(kick: 0f);
        Surface bumper = CreateSurface(kick: 9f);
        MovingSurface platform = new(ground, Vector3.Zero);
        Ball marble = new(0.5f, 30f);

        Assert.Equal(HitKind.Ground, GetKind(Vector3.UnitY, ground));
        Assert.Equal(HitKind.Ground, GetKind(Slope, ground));
        Assert.Equal(HitKind.Wall, GetKind(Vector3.UnitX, ground));
        Assert.Equal(HitKind.Bumper, GetKind(Vector3.UnitX, bumper));
        Assert.Equal(HitKind.Platform, GetKind(Vector3.UnitX, ground, platform));
        Assert.Equal(HitKind.Marble, GetKind(Vector3.UnitX, surface: null, otherBall: marble));
    }

    [Fact]
    public void OnlyTheHardestHitOfAKindCounts()
    {
        Surface ground = CreateSurface(kick: 0f);
        Contact[] contacts =
        [
            CreateContact(Vector3.UnitX, 1f, ground), CreateContact(Vector3.UnitY, 9f, ground),
            CreateContact(-Vector3.UnitX, 4f, ground), CreateContact(Vector3.UnitZ, 2f, ground),
        ];

        Assert.Equal((4f, -Vector3.UnitX), GetStrengthAndNormal(Hit.FindHardest(contacts, HitKind.Wall)!.Value));
        Assert.Equal((9f, Vector3.UnitY), GetStrengthAndNormal(Hit.FindHardest(contacts, HitKind.Ground)!.Value));
        Assert.Null(Hit.FindHardest(contacts, HitKind.Bumper));
        Assert.Null(Hit.FindHardest([], HitKind.Wall));
    }

    private static (float Strength, Vector3 Normal) GetStrengthAndNormal(Hit hit)
    {
        return (hit.Strength, hit.Normal);
    }

    private static HitKind GetKind(Vector3 normal, Surface? surface, MovingSurface? movingSurface = null, Ball? otherBall = null)
    {
        return Hit.From(new Contact(Vector3.Zero, normal, 1f, surface, movingSurface, otherBall)).Kind;
    }

    private static Contact CreateContact(Vector3 normal, float strength, Surface surface)
    {
        return new Contact(Vector3.Zero, normal, strength, surface, MovingSurface: null, OtherBall: null);
    }

    private static Surface CreateSurface(float kick)
    {
        SurfaceBuilder builder = new();
        builder.AddTriangle(Vector3.Zero, Vector3.UnitZ, Vector3.UnitX, new SurfaceMaterial { Friction = 1f, RollingResistance = 0f, Bounciness = 0f });
        return builder.Build(kick);
    }
}
