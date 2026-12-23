namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a service message about the creation of a bot that will be managed by the current bot.
/// </summary>
public class ManagedBotCreated
{
    /// <summary>
    /// Information about the bot
    /// </summary>
    public User Bot { get; set; }
}
