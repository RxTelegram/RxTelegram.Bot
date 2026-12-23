using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Users;

/// <summary>
/// Returns the token of a managed bot.
/// </summary>
public class GetManagedBotToken : BaseValidation
{
    /// <summary>
    /// User identifier of the managed bot
    /// </summary>
    public long UserId { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
