using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Confirms a subscription command.
/// </summary>
internal sealed class BitbaseAcknowledgement
{
    /// <summary>
    /// [<c>id</c>] Correlates the command.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = default!;

    /// <summary>
    /// [<c>code</c>] Indicates success when zero.
    /// </summary>
    [JsonPropertyName("code")]
    public required int Code { get; init; }

    /// <summary>
    /// [<c>msg</c>] Describes the outcome.
    /// </summary>
    [JsonPropertyName("msg")]
    public string Message { get; init; } = default!;

    /// <summary>
    /// [<c>method</c>] Gives the action when echoed by the gateway.
    /// </summary>
    [JsonPropertyName("method")]
    public string? Method { get; init; }

    /// <summary>
    /// [<c>sessionId</c>] Identifies the futures connection.
    /// </summary>
    [JsonPropertyName("sessionId")]
    public string? SessionId { get; init; }
}
