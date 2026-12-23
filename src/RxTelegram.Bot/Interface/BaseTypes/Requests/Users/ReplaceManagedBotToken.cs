using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Users;

/// <summary>
/// Revokes the current token of a managed bot and generates a new one.
/// </summary>
public class ReplaceManagedBotToken : BaseValidation
{
    /// <summary>
    /// User identifier of the managed bot
    /// </summary>
    public long UserId { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
