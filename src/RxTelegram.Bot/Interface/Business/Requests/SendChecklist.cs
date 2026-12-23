using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Checklists;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.Business.Requests;

/// <summary>
/// Use this method to send a checklist on behalf of a connected business account.
/// </summary>
public class SendChecklist : BaseBusinessRequest
{
    /// <summary>
    /// Unique identifier for the target chat
    /// </summary>
    public ChatId ChatId { get; set; }

    /// <summary>
    /// The checklist
    /// </summary>
    public InputChecklist Checklist { get; set; }

    /// <summary>
    /// Optional. Sends the message silently
    /// </summary>
    public bool? DisableNotification { get; set; }

    /// <summary>
    /// Optional. Protects the contents of the sent message from forwarding and saving
    /// </summary>
    public bool? ProtectContent { get; set; }

    /// <summary>
    /// Optional. Unique identifier of the message effect to be added to the message
    /// </summary>
    public string MessageEffectId { get; set; }

    /// <summary>
    /// Optional. Description of the message to reply to
    /// </summary>
    public ReplyParameters ReplyParameters { get; set; }

    /// <summary>
    /// Optional. An inline keyboard
    /// </summary>
    public InlineKeyboardMarkup ReplyMarkup { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
