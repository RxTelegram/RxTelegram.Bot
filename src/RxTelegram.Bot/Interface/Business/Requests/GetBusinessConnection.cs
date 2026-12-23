using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.Business.Requests;

/// <summary>
/// Use this method to get information about the connection of the bot with a business account.
/// Returns a <see cref="BusinessConnection"/> object on success.
/// </summary>
public class GetBusinessConnection : BaseBusinessRequest
{
    protected override IValidationResult Validate() => this.CreateValidation();
}
