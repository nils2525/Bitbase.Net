using System.Text.Json.Serialization;

namespace Bitbase.Net.Objects.Models;

/// <summary>
/// Describes a Bitbase asset and chain combination.
/// </summary>
public sealed class BitbaseNetwork
{
    /// <summary>
    /// [<c>id</c>] Identifies the route.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// [<c>currencyId</c>] Identifies the currency in the catalog.
    /// </summary>
    [JsonPropertyName("currencyId")]
    public required long CurrencyId { get; init; }

    /// <summary>
    /// [<c>currency</c>] Gives the native currency code.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency { get; init; }

    /// <summary>
    /// [<c>chainId</c>] Identifies the blockchain.
    /// </summary>
    [JsonPropertyName("chainId")]
    public required long ChainId { get; init; }

    /// <summary>
    /// [<c>chain</c>] Gives the displayed network name.
    /// </summary>
    [JsonPropertyName("chain")]
    public required string Chain { get; init; }

    /// <summary>
    /// [<c>protocol</c>] Identifies the token protocol when specified.
    /// </summary>
    [JsonPropertyName("protocol")]
    public string? Protocol { get; init; }

    /// <summary>
    /// [<c>weight</c>] Gives the network display priority.
    /// </summary>
    [JsonPropertyName("weight")]
    public int Weight { get; init; }

    /// <summary>
    /// [<c>isNeedMemo</c>] Indicates if an address also needs a memo.
    /// </summary>
    [JsonPropertyName("isNeedMemo")]
    public int RequiresMemo { get; init; }

    /// <summary>
    /// [<c>confirmations</c>] Gives the number of confirmations for a deposit.
    /// </summary>
    [JsonPropertyName("confirmations")]
    public int? Confirmations { get; init; }

    /// <summary>
    /// [<c>unlockConfirmations</c>] Gives the confirmations required to unlock funds.
    /// </summary>
    [JsonPropertyName("unlockConfirmations")]
    public int? UnlockConfirmations { get; init; }

    /// <summary>
    /// [<c>depositMinAmount</c>] Gives the minimum deposit.
    /// </summary>
    [JsonPropertyName("depositMinAmount")]
    public decimal? MinimumDeposit { get; init; }

    /// <summary>
    /// [<c>withdrawMinAmount</c>] Gives the minimum withdrawal.
    /// </summary>
    [JsonPropertyName("withdrawMinAmount")]
    public decimal? MinimumWithdrawal { get; init; }

    /// <summary>
    /// [<c>withdrawPrecision</c>] Gives the supported withdrawal precision.
    /// </summary>
    [JsonPropertyName("withdrawPrecision")]
    public int? WithdrawalPrecision { get; init; }

    /// <summary>
    /// [<c>depositStatus</c>] Indicates whether chain deposits are enabled.
    /// </summary>
    [JsonPropertyName("depositStatus")]
    public int? DepositStatus { get; init; }

    /// <summary>
    /// [<c>withdrawStatus</c>] Indicates whether chain withdrawals are enabled.
    /// </summary>
    [JsonPropertyName("withdrawStatus")]
    public int? WithdrawStatus { get; init; }

    /// <summary>
    /// [<c>relationDepositStatus</c>] Indicates whether this currency can be deposited on the chain.
    /// </summary>
    [JsonPropertyName("relationDepositStatus")]
    public int? RelationDepositStatus { get; init; }

    /// <summary>
    /// [<c>relationWithdrawStatus</c>] Indicates whether this currency can be withdrawn on the chain.
    /// </summary>
    [JsonPropertyName("relationWithdrawStatus")]
    public int? RelationWithdrawStatus { get; init; }

    /// <summary>
    /// [<c>contract</c>] Gives the token contract when applicable.
    /// </summary>
    [JsonPropertyName("contract")]
    public string? Contract { get; init; }

    /// <summary>
    /// [<c>supportDepositSpeed</c>] Indicates deposit acceleration support.
    /// </summary>
    [JsonPropertyName("supportDepositSpeed")]
    public int? SupportDepositSpeed { get; init; }

    /// <summary>
    /// [<c>tradeLink</c>] Gives the network transaction explorer prefix.
    /// </summary>
    [JsonPropertyName("tradeLink")]
    public string? TransactionLink { get; init; }

    /// <summary>
    /// [<c>blockLink</c>] Gives the network address explorer prefix.
    /// </summary>
    [JsonPropertyName("blockLink")]
    public string? AddressLink { get; init; }

    /// <summary>
    /// [<c>withdrawFeeCurrencyId</c>] Identifies the currency for withdrawal fees.
    /// </summary>
    [JsonPropertyName("withdrawFeeCurrencyId")]
    public long? WithdrawalFeeCurrencyId { get; init; }

    /// <summary>
    /// [<c>withdrawFeeCurrency</c>] Gives the fee currency code.
    /// </summary>
    [JsonPropertyName("withdrawFeeCurrency")]
    public string? WithdrawalFeeCurrency { get; init; }

    /// <summary>
    /// [<c>withdrawFeeAmount</c>] Gives the fixed withdrawal fee.
    /// </summary>
    [JsonPropertyName("withdrawFeeAmount")]
    public decimal? WithdrawalFeeAmount { get; init; }

    /// <summary>
    /// [<c>withdrawFeeRate</c>] Gives the variable withdrawal fee.
    /// </summary>
    [JsonPropertyName("withdrawFeeRate")]
    public decimal? WithdrawalFeeRate { get; init; }

    /// <summary>
    /// [<c>withdrawFeeUsdtAmount</c>] Gives the USDT value of the fee.
    /// </summary>
    [JsonPropertyName("withdrawFeeUsdtAmount")]
    public decimal? WithdrawalFeeUsdtAmount { get; init; }

    /// <summary>
    /// [<c>withdrawCloseReason</c>] Explains suspended withdrawals when provided.
    /// </summary>
    [JsonPropertyName("withdrawCloseReason")]
    public string? WithdrawCloseReason { get; init; }

    /// <summary>
    /// [<c>expectCostTime</c>] Gives the optional native processing time estimate.
    /// </summary>
    [JsonPropertyName("expectCostTime")]
    public System.Text.Json.JsonElement? ExpectedDuration { get; init; }
}
