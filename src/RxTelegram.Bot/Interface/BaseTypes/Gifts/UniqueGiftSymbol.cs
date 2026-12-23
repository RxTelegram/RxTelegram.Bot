using RxTelegram.Bot.Interface.Stickers;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes the symbol shown on the pattern of a unique gift.
/// </summary>
public class UniqueGiftSymbol
{
    /// <summary>
    /// Name of the symbol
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
}
