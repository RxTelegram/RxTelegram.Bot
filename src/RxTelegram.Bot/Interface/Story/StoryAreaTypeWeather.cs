using RxTelegram.Bot.Interface.Story.Enums;

namespace RxTelegram.Bot.Interface.Story;

/// <summary>
/// Describes a story area containing weather information. Currently, a story can have up to 3 weather areas.
/// </summary>
public class StoryAreaTypeWeather : StoryAreaType
{
    /// <summary>
    /// Type of the area, always "weather"
    /// </summary>
    public override StoryAreaTypes Type { get; set; } = StoryAreaTypes.Weather;

    /// <summary>
    /// Temperature, in degree Celsius
    /// </summary>
    public float Temperature { get; set; }

    /// <summary>
    /// Emoji representing the weather
    /// </summary>
    public string Emoji { get; set; }

    /// <summary>
    /// A color of the area background in the ARGB format
    /// </summary>
    public int BackgroundColor { get; set; }
}
