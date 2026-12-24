using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shvlchck.Core;

/// <summary>
/// Lets data files use the names of an enum, such as "flat" for <c>View.Flat</c>. Put
/// <c>[JsonConverter(typeof(DataEnumConverter&lt;View&gt;))]</c> on the enum.
/// </summary>
/// <typeparam name="TEnum">The enum.</typeparam>
public sealed class DataEnumConverter<TEnum>() : JsonStringEnumConverter<TEnum>(JsonNamingPolicy.CamelCase, allowIntegerValues: false)
    where TEnum : struct, Enum;
