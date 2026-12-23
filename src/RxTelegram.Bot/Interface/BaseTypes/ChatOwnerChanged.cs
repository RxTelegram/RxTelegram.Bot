namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a service message about an ownership change in the chat.
/// </summary>
public class ChatOwnerChanged
{
    /// <summary>
    /// The new owner of the chat
    /// </summary>
    public User NewOwner { get; set; }
}
