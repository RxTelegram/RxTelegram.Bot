using RxTelegram.Bot.Interface.BaseTypes.Gifts;
using RxTelegram.Bot.Utils.MultiType;

namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

public enum OwnedGiftType
{
    [ImplementationType(typeof(OwnedGiftRegular))]
    Regular,

    [ImplementationType(typeof(OwnedGiftUnique))]
    Unique
}
