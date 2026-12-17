using System.Text.Json;
using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Preserves the native spot and futures response codes.
/// </summary>
internal sealed class BitbaseResponse<T>
{
    /// <summary>
    /// [<c>rc</c>] Gives the spot result code.
    /// </summary>
    [JsonPropertyName("rc")]
    public int? SpotCode { get; init; }

    /// <summary>
    /// [<c>mc</c>] Gives the spot message code.
    /// </summary>
    [JsonPropertyName("mc")]
    public string? SpotMessage { get; init; }

    /// <summary>
    /// [<c>ma</c>] Contains optional spot message arguments.
    /// </summary>
    [JsonPropertyName("ma")]
    public JsonElement[]? SpotArguments { get; init; }

    /// <summary>
    /// [<c>returnCode</c>] Gives the futures result code.
    /// </summary>
    [JsonPropertyName("returnCode")]
    public int? FuturesCode { get; init; }

    /// <summary>
    /// [<c>msgInfo</c>] Gives the futures response message.
    /// </summary>
    [JsonPropertyName("msgInfo")]
    public string? FuturesMessage { get; init; }

    /// <summary>
    /// [<c>error</c>] Gives the futures rejection details.
    /// </summary>
    [JsonPropertyName("error")]
    public BitbaseError? Error { get; init; }

    /// <summary>
    /// [<c>result</c>] Contains the requested market data.
    /// </summary>
    [JsonPropertyName("result")]
    public T? Result { get; init; }
}
