using RxTelegram.Bot.Interface.BaseTypes.Enums;

namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes a service message about a payment refund for a suggested post.
/// </summary>
public class SuggestedPostRefunded
{
    /// <summary>
    /// Optional. Message containing the suggested post
    /// </summary>
    public Message SuggestedPostMessage { get; set; }

    /// <summary>
    /// Reason for the refund
    /// </summary>
    public SuggestedPostRefundReason Reason { get; set; }
}
