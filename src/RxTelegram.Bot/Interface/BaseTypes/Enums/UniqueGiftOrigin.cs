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
    Transfer
}
