namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes the price of a suggested post.
/// </summary>
public class SuggestedPostPrice
{
    /// <summary>
    /// Currency in which the post will be paid: “XTR” for Telegram Stars or “TON” for TON grams
    /// </summary>
    public string Currency { get; set; }

    /// <summary>
    /// The amount in the smallest units of the currency, i.e. Telegram Stars or nanograms
    /// </summary>
    public long Amount { get; set; }
}
