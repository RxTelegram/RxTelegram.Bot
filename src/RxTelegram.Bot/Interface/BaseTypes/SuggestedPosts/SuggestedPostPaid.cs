namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes a service message about a successful payment for a suggested post.
/// </summary>
public class SuggestedPostPaid
{
    /// <summary>
    /// Optional. Message containing the suggested post
    /// </summary>
    public Message SuggestedPostMessage { get; set; }

    /// <summary>
    /// Currency of the payment: “XTR” for Telegram Stars or “TON” for TON grams
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// Optional. Amount received by the channel in nanograms; for payments in TON grams only
    /// </summary>
    public long? Amount { get; set; }

    /// <summary>
    /// Optional. Amount of Telegram Stars received by the channel; for payments in Telegram Stars only
    /// </summary>
    public StarAmount StarAmount { get; set; }
}
