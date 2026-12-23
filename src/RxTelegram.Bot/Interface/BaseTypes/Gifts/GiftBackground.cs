namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Describes the background of a gift.
/// </summary>
public class GiftBackground
{
    /// <summary>
    /// Center color of the background in RGB format
    /// </summary>
    public int CenterColor { get; set; }

    /// <summary>
    /// Edge color of the background in RGB format
    /// </summary>
    public int EdgeColor { get; set; }

    /// <summary>
    /// Text color of the background in RGB format
    /// </summary>
    public int TextColor { get; set; }
}
