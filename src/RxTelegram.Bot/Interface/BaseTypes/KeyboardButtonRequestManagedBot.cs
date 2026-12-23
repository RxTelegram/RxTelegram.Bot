namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Defines the parameters for the creation of a managed bot.
/// </summary>
public class KeyboardButtonRequestManagedBot
{
    /// <summary>
    /// Signed 32-bit identifier of the request; must be unique within the message
    /// </summary>
    public int RequestId { get; set; }

    /// <summary>
    /// Optional. Suggested name for the bot
    /// </summary>
    public string SuggestedName { get; set; }

    /// <summary>
    /// Optional. Suggested username for the bot
    /// </summary>
    public string SuggestedUsername { get; set; }
}
