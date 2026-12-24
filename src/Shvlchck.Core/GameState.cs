using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Nodes;
using Shvlchck.Core.Data;

namespace Shvlchck.Core;

/// <summary>What a game says about itself, as names with values. The run command writes it as JSON.</summary>
/// <remarks>
/// Add what someone who cannot see the picture needs to know, such as the score, the screen that is shown and where things
/// are. Names are usually in camelCase, such as "ballSpeed".
/// </remarks>
public sealed class GameState
{
    private readonly JsonObject values = [];

    /// <summary>Adds a text.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The text, or null when there is none.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, string? value)
    {
        AddNode(name, JsonValue.Create(value));
    }

    /// <summary>Adds a yes or no.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The value.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, bool value)
    {
        AddNode(name, JsonValue.Create(value));
    }

    /// <summary>Adds a whole number.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The number.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, long value)
    {
        AddNode(name, JsonValue.Create(value));
    }

    /// <summary>Adds a number. All its digits are kept, so that two states can be compared exactly.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The number. One that is not an ordinary number is written as a text, such as "NaN".</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, float value)
    {
        AddNode(name, ToNode(value));
    }

    /// <summary>Adds a number. All its digits are kept, so that two states can be compared exactly.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The number. One that is not an ordinary number is written as a text, such as "NaN".</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, double value)
    {
        AddNode(name, double.IsFinite(value) ? JsonValue.Create(value) : value.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Adds a place or a size, as a group with "x" and "y".</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The value.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, Vector2 value)
    {
        AddNode(name, new JsonObject { ["x"] = ToNode(value.X), ["y"] = ToNode(value.Y) });
    }

    /// <summary>Adds a place or a size, as a group with "x", "y" and "z".</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The value.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add(string name, Vector3 value)
    {
        AddNode(name, new JsonObject { ["x"] = ToNode(value.X), ["y"] = ToNode(value.Y), ["z"] = ToNode(value.Z) });
    }

    /// <summary>Adds the name of an enum's value in camelCase, such as "gameOver" for <c>Screen.GameOver</c>.</summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="value">The value.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void Add<TEnum>(string name, TEnum value)
        where TEnum : struct, Enum
    {
        AddNode(name, JsonValue.Create(JsonNamingPolicy.CamelCase.ConvertName(value.ToString())));
    }

    /// <summary>Adds a group with values of its own, such as everything about the player.</summary>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <returns>The new group, which is empty. Add its values to it.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public GameState AddGroup(string name)
    {
        GameState group = new();
        AddGroup(name, group);
        return group;
    }

    /// <summary>Adds a group that is ready. It can be added only once.</summary>
    internal void AddGroup(string name, GameState group)
    {
        AddNode(name, group.values);
    }

    /// <summary>Adds a list of things, such as all enemies.</summary>
    /// <typeparam name="T">The type of the things.</typeparam>
    /// <param name="name">The name, which nothing else in this group has.</param>
    /// <param name="items">The things, in an order that does not change from run to run.</param>
    /// <param name="addItem">Adds the values of one thing to the group that it gets.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the name is empty or already used.
    /// </exception>
    public void AddList<T>(string name, IEnumerable<T> items, Action<GameState, T> addItem)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(addItem);
        JsonArray list = [];
        AddNode(name, list);

        foreach (T item in items)
        {
            GameState group = new();
            addItem(group, item);
            list.Add((JsonNode)group.values);
        }
    }

    /// <summary>Gives everything as JSON. The same state always gives the same text.</summary>
    /// <returns>The JSON.</returns>
    public string ToJson()
    {
        return ReadableJson.Write(values);
    }

    internal bool IsEmpty => values.Count == 0;

    private static JsonNode ToNode(float value)
    {
        return float.IsFinite(value) ? JsonValue.Create(value) : value.ToString(CultureInfo.InvariantCulture);
    }

    private void AddNode(string name, JsonNode? value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (!values.TryAdd(name, value))
        {
            throw new ArgumentException($"The state already has a value named '{name}'. Choose another name.", nameof(name));
        }
    }
}
