namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes the creation, token update, or owner update of a bot that is managed by the current bot.
/// </summary>
public class ManagedBotUpdated
{
    /// <summary>
    /// User that created the bot
    /// </summary>
    public User User { get; set; }

    /// <summary>
    /// Information about the bot
    /// </summary>
    public User Bot { get; set; }
}
