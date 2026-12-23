namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes the backdrop of a unique gift.
/// </summary>
public class UniqueGiftBackdrop
{
    /// <summary>
    /// Name of the backdrop
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Colors of the backdrop
    /// </summary>
    public UniqueGiftBackdropColors Colors { get; set; }

    /// <summary>
    /// The number of unique gifts that receive this backdrop for every 1000 gifts upgraded
    /// </summary>
    public int RarityPerMille { get; set; }
}
