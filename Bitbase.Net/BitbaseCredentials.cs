using CryptoExchange.Net.Authentication;

namespace Bitbase.Net;

/// <summary>
/// Carries client-specific credentials for CryptoExchange.Net. Public requests never send them.
/// </summary>
public sealed class BitbaseCredentials(HMACCredential credential) : ApiCredentials
{
    private readonly HMACCredential _credential = credential ?? throw new ArgumentNullException(nameof(credential));

    /// <inheritdoc />
    public override ApiCredentials Copy() => new BitbaseCredentials(new HMACCredential(_credential.Key, _credential.Secret));

    /// <inheritdoc />
    public override void Validate() => _credential.Validate();
}
