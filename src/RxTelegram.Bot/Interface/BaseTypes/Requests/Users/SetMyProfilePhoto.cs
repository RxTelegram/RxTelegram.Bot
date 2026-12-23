using RxTelegram.Bot.Interface.BaseTypes.InputMedia;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Users;

/// <summary>
/// Changes the profile photo of the bot.
/// </summary>
public class SetMyProfilePhoto : BaseValidation
{
    /// <summary>
    /// The new profile photo to set
    /// </summary>
    public InputProfilePhoto Photo { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
