using RxTelegram.Bot.Utils.MultiType;

namespace RxTelegram.Bot.Interface.Story.Enums;

public enum StoryAreaTypes
{
    [ImplementationType(typeof(StoryAreaTypeLocation))]
    Location,

    [ImplementationType(typeof(StoryAreaTypeSuggestedReaction))]
    SuggestedReaction,

    [ImplementationType(typeof(StoryAreaTypeLink))]
    Link,

    [ImplementationType(typeof(StoryAreaTypeWeather))]
    Weather,

    [ImplementationType(typeof(StoryAreaTypeUniqueGift))]
    UniqueGift
}
