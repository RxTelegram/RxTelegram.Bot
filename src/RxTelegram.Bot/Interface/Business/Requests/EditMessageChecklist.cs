using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Checklists;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.Business.Requests;

/// <summary>
/// Use this method to edit a checklist on behalf of a connected business account.
/// </summary>
public class EditMessageChecklist : BaseBusinessRequest
{
    /// <summary>
    /// Unique identifier for the target chat
    /// </summary>
    public ChatId ChatId { get; set; }

    /// <summary>
    /// Unique identifier for the target message
    /// </summary>
    public int MessageId { get; set; }

    /// <summary>
    /// The checklist
    /// </summary>
    public InputChecklist Checklist { get; set; }

    /// <summary>
    /// Optional. The new inline keyboard for the message
    /// </summary>
    public InlineKeyboardMarkup ReplyMarkup { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
