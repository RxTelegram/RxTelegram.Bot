using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Utils.MultiType;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes a gift received and owned by a user or a chat.
/// </summary>
public abstract class OwnedGift : IMultiTypeClassByType<OwnedGiftType>
{
    /// <summary>
    /// Type of the gift
    /// </summary>
    public abstract OwnedGiftType Type { get; set; }
}
