namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a service message about the chat owner leaving the chat.
/// </summary>
public class ChatOwnerLeft
{
    /// <summary>
    /// Optional. The user who becomes the new owner of the chat if the previous owner does not return
    /// </summary>
    public User NewOwner { get; set; }
}
