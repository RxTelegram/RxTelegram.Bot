namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// This object describes the colors of the backdrop of a unique gift.
/// </summary>
public class UniqueGiftBackdropColors
{
    /// <summary>
    /// The color in the center of the backdrop in RGB format
    /// </summary>
    public int CenterColor { get; set; }

    /// <summary>
    /// The color on the edges of the backdrop in RGB format
    /// </summary>
    public int EdgeColor { get; set; }

    /// <summary>
    /// The color to be applied to the symbol in RGB format
    /// </summary>
    public int SymbolColor { get; set; }

    /// <summary>
    /// The color for the text on the backdrop in RGB format
    /// </summary>
    public int TextColor { get; set; }
}
