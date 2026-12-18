using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Internal;

/// <summary>
/// Preserves the native futures response codes.
/// </summary>
internal sealed class BitbaseResponse<T>
{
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
