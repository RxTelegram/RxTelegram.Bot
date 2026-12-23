using RxTelegram.Bot.Interface.Story.Enums;

namespace RxTelegram.Bot.Interface.Story;

/// <summary>
/// Describes a story area pointing to a unique gift. Currently, a story can have at most 1 unique gift area.
/// </summary>
public class StoryAreaTypeUniqueGift : StoryAreaType
{
    /// <summary>
    /// Type of the area, always "unique_gift"
    /// </summary>
    public override StoryAreaTypes Type { get; set; } = StoryAreaTypes.UniqueGift;

    /// <summary>
    /// Unique name of the gift
    /// </summary>
    public string Name { get; set; }
}
