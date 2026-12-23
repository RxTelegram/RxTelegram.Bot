using RxTelegram.Bot.Interface.Story.Enums;
using RxTelegram.Bot.Utils.MultiType;

namespace RxTelegram.Bot.Interface.Story;

/// <summary>
/// Describes the type of a clickable area on a story.
/// </summary>
public abstract class StoryAreaType : IMultiTypeClassByType<StoryAreaTypes>
{
    /// <summary>
    /// Type of the area
    /// </summary>
    public abstract StoryAreaTypes Type { get; set; }
}
