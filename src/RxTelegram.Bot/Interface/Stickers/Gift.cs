using RxTelegram.Bot.Interface.BaseTypes.Gifts;
using RxTelegram.Bot.Interface.BaseTypes;

namespace RxTelegram.Bot.Interface.Stickers;

/// <summary>
/// This object represents a gift that can be sent by the bot.
/// </summary>
public class Gift
{
    /// <summary>
    /// Unique identifier of the gift
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// The sticker that represents the gift
    /// </summary>
    public Sticker Sticker { get; set; }

    /// <summary>
    /// The number of Telegram Stars that must be paid to send the sticker
    /// </summary>
    public int StarCount { get; set; }

    /// <summary>
    /// Optional. The number of Telegram Stars that must be paid to upgrade the gift to a unique one
    /// </summary>
    public int? UpgradeStarCount { get; set; }

    /// <summary>
    /// Optional. The total number of the gifts of this type that can be sent; for limited gifts only
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Optional. The number of remaining gifts of this type that can be sent; for limited gifts only
    /// </summary>
    public int RemainingCount { get; set; }

    /// <summary>
    /// Optional. Information about the chat that published the gift
    /// </summary>
    public Chat PublisherChat { get; set; }

    /// <summary>
    /// Optional. The total number of gifts of this type that can be sent by the bot; for limited gifts only
    /// </summary>
    public int? PersonalTotalCount { get; set; }

    /// <summary>
    /// Optional. The number of remaining gifts of this type that can be sent by the bot; for limited gifts only
    /// </summary>
    public int? PersonalRemainingCount { get; set; }

    /// <summary>
    /// Optional. True, if only Telegram Premium subscribers can receive the gift
    /// </summary>
    public bool? IsPremium { get; set; }

    /// <summary>
    /// Optional. True, if the gift can be used (after being upgraded) to customize a user's appearance
    /// </summary>
    public bool? HasColors { get; set; }

    /// <summary>
    /// Optional. Background of the gift
    /// </summary>
    public GiftBackground Background { get; set; }

    /// <summary>
    /// Optional. The total number of different unique gifts that can be obtained by upgrading the gift
    /// </summary>
    public int? UniqueGiftVariantCount { get; set; }
}
