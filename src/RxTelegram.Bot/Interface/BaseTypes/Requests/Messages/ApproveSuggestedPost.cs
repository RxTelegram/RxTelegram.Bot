using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;
using System;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;

/// <summary>
/// Use this method to approve a suggested post in a direct messages chat.
/// </summary>
public class ApproveSuggestedPost : BaseRequest
{
    /// <summary>
    /// Identifier of the suggested post message; ChatId is the direct messages chat
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// Optional. When the post is expected to be published; omit if already specified by the suggestion
    /// </summary>
    public DateTime? SendDate { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
