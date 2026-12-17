using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Subscribes or unsubscribes a batch on one connection.
/// </summary>
internal sealed class BitbaseRequest
{
    /// <summary>
    /// [<c>id</c>] Correlates the response.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; } = default!;

    /// <summary>
    /// [<c>method</c>] Specifies the action.
    /// </summary>
    [JsonPropertyName("method")]
    public required string Method { get; init; } = default!;

    /// <summary>
    /// [<c>params</c>] Lists the exact wire topics.
    /// </summary>
    [JsonPropertyName("params")]
    public required string[] Topics { get; init; } = default!;
}
