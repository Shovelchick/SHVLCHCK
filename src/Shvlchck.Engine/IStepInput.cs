using Shvlchck.Core;

namespace Shvlchck.Engine;

/// <summary>Where the input of each simulation step comes from.</summary>
internal interface IStepInput
{
    /// <summary>True when there is no input for another step, because a recording ended.</summary>
    bool IsFinished { get; }

    /// <summary>Moves on to the next step and gives its input.</summary>
    InputState Next();
}
