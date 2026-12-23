using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;
using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;

/// <summary>
/// Streams a partial message to a user while the message is being generated.
/// </summary>
public class SendMessageDraft : BaseRequest
{
    /// <summary>
    /// Optional. Unique identifier for the target message thread
    /// </summary>
    public int? MessageThreadId { get; set; }

    /// <summary>
    /// Unique identifier of the message draft; must be non-zero
    /// </summary>
    public int DraftId { get; set; }

    /// <summary>
    /// Text of the message to be sent, 1-4096 characters after entities parsing
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Optional. Mode for parsing entities in the message text
    /// </summary>
    public ParseMode? ParseMode { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the message text
    /// </summary>
    public List<MessageEntity> Entities { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
