namespace RxTelegram.Bot.Interface.Payments;

/// <summary>
/// Describes a service message about a change in the price of direct messages sent to a channel chat.
/// </summary>
public class DirectMessagePriceChanged
{
    /// <summary>
    /// True, if direct messages are enabled for the channel chat
    /// </summary>
    public bool AreDirectMessagesEnabled { get; set; }

    /// <summary>
    /// Optional. The new number of Telegram Stars that must be paid by users for each direct message sent to the channel
    /// </summary>
    public int? DirectMessageStarCount { get; set; }
}
