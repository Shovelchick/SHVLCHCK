namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Every number that a pose consists of. Each one moves from key pose to key pose on its own.</summary>
internal enum PoseChannel
{
    HipsX,
    HipsY,
    Turn,
    HipTwist,
    ShoulderTwist,
    Lean,
    Curl,
    Shrug,
    HeadTilt,
    HeadTurn,
    EyesClosed,
    NearFootX,
    NearFootY,
    NearFootTilt,
    FarFootX,
    FarFootY,
    FarFootTilt,
    NearArmSwing,
    NearArmBend,
    NearArmOut,
    FarArmSwing,
    FarArmBend,
    FarArmOut,

    /// <summary>The near hand on the shovel, from the near shoulder.</summary>
    ShovelHandX,
    ShovelHandY,

    /// <summary>The tip of the shovel, from the ground between the feet.</summary>
    ShovelTipX,
    ShovelTipY,

    /// <summary>Which of the two places counts: 0 for the hand and 1 for the tip.</summary>
    ShovelIsPlacedByTip,
    ShovelAngle,
    NearGripAt,
    NearGripHold,
    FarGripAt,
    FarGripHold,
    AirX,
    AirY,
}
