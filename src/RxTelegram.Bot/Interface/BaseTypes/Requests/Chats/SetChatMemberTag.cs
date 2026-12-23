using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Chats;

/// <summary>
/// Sets a tag for a regular member in a group or a supergroup.
/// </summary>
public class SetChatMemberTag : BaseRequest
{
    /// <summary>
    /// Unique identifier of the target user
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Optional. New tag for the member; 0-16 characters, emoji are not allowed
    /// </summary>
    public string Tag { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
