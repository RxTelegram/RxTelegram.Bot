using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.Stickers;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes the model of a unique gift.
/// </summary>
public class UniqueGiftModel
{
    /// <summary>
    /// Name of the model
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// The sticker that represents the unique gift
    /// </summary>
    public Sticker Sticker { get; set; }

    /// <summary>
    /// The number of unique gifts that receive this model for every 1000 gifts upgraded
    /// </summary>
    public int RarityPerMille { get; set; }

    /// <summary>
    /// Optional. Rarity of the model if it is a crafted model
    /// </summary>
    public UniqueGiftModelRarity? Rarity { get; set; }
}
