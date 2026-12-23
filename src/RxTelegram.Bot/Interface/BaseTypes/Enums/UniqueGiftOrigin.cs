namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

/// <summary>
/// Origin of a unique gift.
/// </summary>
public enum UniqueGiftOrigin
{
    /// <summary>
    /// The gift was upgraded from a regular gift
    /// </summary>
    Upgrade,

    /// <summary>
    /// The gift was transferred from another user
    /// </summary>
    Transfer,

    /// <summary>
    /// The gift was bought from another user
    /// </summary>
    Resale,

    /// <summary>
    /// An upgrade purchased after the gift was sent
    /// </summary>
    GiftedUpgrade,

    /// <summary>
    /// The gift was bought or sold through a gift purchase offer
    /// </summary>
    Offer
}
