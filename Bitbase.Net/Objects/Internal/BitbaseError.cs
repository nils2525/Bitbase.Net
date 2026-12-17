using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Describes a public gateway rejection.
/// </summary>
internal sealed class BitbaseError
{
    /// <summary>
    /// [<c>code</c>] Gives the native error code.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; init; }

    /// <summary>
    /// [<c>msg</c>] Explains the error.
    /// </summary>
    [JsonPropertyName("msg")]
    public string? Message { get; init; }

    /// <summary>
    /// [<c>args</c>] Gives message parameters.
    /// </summary>
    [JsonPropertyName("args")]
    public JsonElement[]? Arguments { get; init; }
}
