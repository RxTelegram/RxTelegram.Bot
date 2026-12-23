using System.Collections.Generic;
using RxTelegram.Bot.Interface.Stickers;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Describes a service message about a regular gift that was sent or received.
/// </summary>
public class GiftInfo
{
    /// <summary>
    /// Information about the gift
    /// </summary>
    public Gift Gift { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the received gift for the bot;
    /// only present for gifts received on behalf of business accounts
    /// </summary>
    public string OwnedGiftId { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that can be claimed by the receiver by converting the gift;
    /// omitted if conversion to Telegram Stars is impossible
    /// </summary>
    public int? ConvertStarCount { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that were prepaid by the sender for the ability to upgrade the gift
    /// </summary>
    public int? PrepaidUpgradeStarCount { get; set; }

    /// <summary>
    /// Optional. True, if the gift can be upgraded to a unique gift
    /// </summary>
    public bool? CanBeUpgraded { get; set; }

    /// <summary>
    /// Optional. Text of the message that was added to the gift
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the text
    /// </summary>
    public List<MessageEntity> Entities { get; set; }

    /// <summary>
    /// Optional. True, if the sender and gift text are shown only to the gift receiver;
    /// otherwise, everyone will be able to see them
    /// </summary>
    public bool? IsPrivate { get; set; }

    /// <summary>
    /// Optional. True, if the gift's upgrade was purchased after the gift was sent
    /// </summary>
    public bool? IsUpgradeSeparate { get; set; }

    /// <summary>
    /// Optional. Unique number reserved for this gift when upgraded
    /// </summary>
    public int? UniqueGiftNumber { get; set; }
}
