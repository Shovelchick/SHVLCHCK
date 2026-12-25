using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Music.Settings;

/// <summary>How a song should feel. 0 leaves it as it was composed.</summary>
[method: JsonConstructor]
internal readonly record struct Mood(
    [property: DataValue("From -1 for slow and thin to 1 for fast and busy.", Minimum = -1, Maximum = 1)] float Energy = 0,
    [property: DataValue("From -1 for relaxed to 1 for driving.", Minimum = -1, Maximum = 1)] float Tension = 0,
    [property: DataValue("From -1 for dark to 1 for bright.", Minimum = -1, Maximum = 1)] float Brightness = 0);
