using System;
using RxTelegram.Bot.Interface.BaseTypes.Enums;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Describes a service message about a unique gift that was sent or received.
/// </summary>
public class UniqueGiftInfo
{
    /// <summary>
    /// Information about the gift
    /// </summary>
    public UniqueGift Gift { get; set; }

    /// <summary>
    /// Origin of the gift. Currently, either “upgrade” for gifts upgraded from regular gifts,
    /// “transfer” for gifts transferred from other users or channels, or “resale” for gifts bought from other users.
    /// </summary>
    public UniqueGiftOrigin Origin { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the received gift for the bot;
    /// only present for gifts received on behalf of business accounts
    /// </summary>
    public string OwnedGiftId { get; set; }

    /// <summary>
    /// Optional. Number of Telegram Stars that must be paid to transfer the gift;
    /// omitted if the bot cannot transfer the gift
    /// </summary>
    public int? TransferStarCount { get; set; }

    /// <summary>
    /// Optional. For gifts bought from other users, the price paid for the gift
    /// </summary>
    public int? LastResaleStarCount { get; set; }

    /// <summary>
    /// Optional. Point in time when the gift can be transferred. If it is in the past, then the gift can be transferred now
    /// </summary>
    public DateTime? NextTransferDate { get; set; }
}
