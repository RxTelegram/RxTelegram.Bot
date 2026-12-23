using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Users;

/// <summary>
/// Stores a keyboard button that can be used by a user within a Mini App.
/// </summary>
public class SavePreparedKeyboardButton : BaseValidation
{
    /// <summary>
    /// Unique identifier of the target user that can use the button
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// The button; must be of the type request_users, request_chat, or request_managed_bot
    /// </summary>
    public KeyboardButton Button { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
