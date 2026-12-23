namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a video file of a specific quality.
/// </summary>
public class VideoQuality : FileBase
{
    /// <summary>
    /// Video width
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// Video height
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// Codec that was used to encode the video, for example “h264”, “h265”, or “av01”
    /// </summary>
    public string Codec { get; set; }
}
