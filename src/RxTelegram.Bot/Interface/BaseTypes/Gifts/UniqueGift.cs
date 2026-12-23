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

    /// <summary>
    /// Identifier of the regular gift from which the gift was upgraded
    /// </summary>
    public string GiftId { get; set; }

    /// <summary>
    /// Optional. True, if the gift is assigned from the TON blockchain and can't be resold or transferred in Telegram
    /// </summary>
    public bool? IsFromBlockchain { get; set; }

    /// <summary>
    /// Optional. True, if the original regular gift was exclusively purchaseable by Telegram Premium subscribers
    /// </summary>
    public bool? IsPremium { get; set; }

    /// <summary>
    /// Optional. The color scheme that can be used by the gift's owner
    /// </summary>
    public UniqueGiftColors Colors { get; set; }

    /// <summary>
    /// Optional. True, if the gift was used to craft another gift and isn't available anymore
    /// </summary>
    public bool? IsBurned { get; set; }
}
