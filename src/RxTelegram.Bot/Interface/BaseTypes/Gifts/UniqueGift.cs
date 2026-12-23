namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes a unique gift that was upgraded from a regular gift.
/// </summary>
public class UniqueGift
{
    /// <summary>
    /// Human-readable name of the regular gift from which this unique gift was upgraded
    /// </summary>
    public string BaseName { get; set; }

    /// <summary>
    /// Unique name of the gift. This name can be used in https://t.me/nft/... links and story areas.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Unique number of the upgraded gift among gifts upgraded from the same regular gift
    /// </summary>
    public int Number { get; set; }

    /// <summary>
    /// Model of the gift
    /// </summary>
    public UniqueGiftModel Model { get; set; }

    /// <summary>
    /// Symbol of the gift
    /// </summary>
    public UniqueGiftSymbol Symbol { get; set; }

    /// <summary>
    /// Backdrop of the gift
    /// </summary>
    public UniqueGiftBackdrop Backdrop { get; set; }

    /// <summary>
    /// Optional. Information about the chat that published the gift
    /// </summary>
    public Chat PublisherChat { get; set; }
}
