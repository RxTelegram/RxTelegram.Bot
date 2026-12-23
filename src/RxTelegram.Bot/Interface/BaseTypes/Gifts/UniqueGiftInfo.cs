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
    /// “transfer” for gifts transferred from other users or channels, “resale” for gifts bought from other users, “gifted_upgrade” for upgrades purchased after the gift was sent,
    /// or “offer” for gifts bought or sold through gift purchase offers.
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
    /// Optional. Point in time when the gift can be transferred. If it is in the past, then the gift can be transferred now
    /// </summary>
    public DateTime? NextTransferDate { get; set; }

    /// <summary>
    /// Optional. For gifts bought from other users, the currency of the payment: “XTR” for Telegram Stars or “TON” for TON grams
    /// </summary>
    public string LastResaleCurrency { get; set; }

    /// <summary>
    /// Optional. For gifts bought from other users, the price paid in either Telegram Stars or nanograms
    /// </summary>
    public long? LastResaleAmount { get; set; }
}
