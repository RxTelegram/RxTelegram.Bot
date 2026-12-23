using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;

/// <summary>
/// Use this method to decline a suggested post in a direct messages chat.
/// </summary>
public class DeclineSuggestedPost : BaseRequest
{
    /// <summary>
    /// Identifier of the suggested post message; ChatId is the direct messages chat
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// Optional. Comment for the creator of the suggested post; 0-128 characters
    /// </summary>
    public string Comment { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
