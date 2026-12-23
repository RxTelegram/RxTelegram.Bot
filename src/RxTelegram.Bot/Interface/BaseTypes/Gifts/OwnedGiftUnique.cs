using System;
using RxTelegram.Bot.Interface.BaseTypes.Enums;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Describes a unique gift received and owned by a user or a chat.
/// </summary>
public class OwnedGiftUnique : OwnedGift
{
    /// <summary>
    /// Type of the gift, always “unique”
    /// </summary>
    public override OwnedGiftType Type { get; set; } = OwnedGiftType.Unique;

    /// <summary>
    /// Information about the unique gift
    /// </summary>
    public UniqueGift Gift { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the received gift for the bot;
    /// for gifts received on behalf of business accounts only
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
    /// Optional. True, if the gift is displayed on the account's profile page;
    /// for gifts received on behalf of business accounts only
    /// </summary>
    public bool? IsSaved { get; set; }

    /// <summary>
    /// Optional. True, if the gift can be transferred to another owner;
    /// for gifts received on behalf of business accounts only
    /// </summary>
    public bool? CanBeTransferred { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that must be paid to transfer the gift;
    /// omitted if the bot cannot transfer the gift
    /// </summary>
    public int? TransferStarCount { get; set; }

    /// <summary>
    /// Optional. Point in time when the gift can be transferred. If it is in the past, then the gift can be transferred now
    /// </summary>
    public DateTime? NextTransferDate { get; set; }
}
