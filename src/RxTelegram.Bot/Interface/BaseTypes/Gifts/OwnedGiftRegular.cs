using System;
using System.Collections.Generic;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.Stickers;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Describes a regular gift owned by a user or a chat.
/// </summary>
public class OwnedGiftRegular : OwnedGift
{
    /// <summary>
    /// Type of the gift, always “regular”
    /// </summary>
    public override OwnedGiftType Type { get; set; } = OwnedGiftType.Regular;

    /// <summary>
    /// Information about the regular gift
    /// </summary>
    public Gift Gift { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the gift for the bot; for gifts received on behalf of business accounts only
    /// </summary>
    public string OwnedGiftId { get; set; }

    /// <summary>
    /// Optional. Sender of the gift if it is a known user
    /// </summary>
    public User SenderUser { get; set; }

    /// <summary>
    /// Date the gift was sent in Unix time
    /// </summary>
    public DateTime SendDate { get; set; }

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
    /// Optional. True, if the gift is displayed on the account's profile page;
    /// for gifts received on behalf of business accounts only
    /// </summary>
    public bool? IsSaved { get; set; }

    /// <summary>
    /// Optional. True, if the gift can be upgraded to a unique gift;
    /// for gifts received on behalf of business accounts only
    /// </summary>
    public bool? CanBeUpgraded { get; set; }

    /// <summary>
    /// Optional. True, if the gift was refunded and isn't available anymore
    /// </summary>
    public bool? WasRefunded { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that can be claimed by the receiver instead of the gift;
    /// omitted if the gift cannot be converted to Telegram Stars
    /// </summary>
    public int? ConvertStarCount { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that were paid for the ability to upgrade the gift
    /// </summary>
    public int? PrepaidUpgradeStarCount { get; set; }

    /// <summary>
    /// Optional. True, if the gift's upgrade was purchased after the gift was sent
    /// </summary>
    public bool? IsUpgradeSeparate { get; set; }

    /// <summary>
    /// Optional. Unique number reserved for this gift when upgraded
    /// </summary>
    public int? UniqueGiftNumber { get; set; }
}
