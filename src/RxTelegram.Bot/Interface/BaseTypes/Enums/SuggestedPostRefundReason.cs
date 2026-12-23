namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

/// <summary>
/// Reason for the refund of a suggested post.
/// </summary>
public enum SuggestedPostRefundReason
{
    /// <summary>
    /// The post was deleted within 24 hours of being posted or removed from scheduled messages
    /// </summary>
    PostDeleted,

    /// <summary>
    /// The payer refunded their payment
    /// </summary>
    PaymentRefunded
}
