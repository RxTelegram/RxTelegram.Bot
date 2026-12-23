using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Gifts;

/// <summary>
/// Contains the color scheme for a user's name, message replies and link previews based on a unique gift.
/// </summary>
public class UniqueGiftColors
{
    /// <summary>
    /// Custom emoji identifier of the unique gift's model
    /// </summary>
    public string ModelCustomEmojiId { get; set; }

    /// <summary>
    /// Custom emoji identifier of the unique gift's symbol
    /// </summary>
    public string SymbolCustomEmojiId { get; set; }

    /// <summary>
    /// Main color used in light themes; RGB format
    /// </summary>
    public int LightThemeMainColor { get; set; }

    /// <summary>
    /// List of 1-3 additional colors used in light themes; RGB format
    /// </summary>
    public List<int> LightThemeOtherColors { get; set; }

    /// <summary>
    /// Main color used in dark themes; RGB format
    /// </summary>
    public int DarkThemeMainColor { get; set; }

    /// <summary>
    /// List of 1-3 additional colors used in dark themes; RGB format
    /// </summary>
    public List<int> DarkThemeOtherColors { get; set; }
}
