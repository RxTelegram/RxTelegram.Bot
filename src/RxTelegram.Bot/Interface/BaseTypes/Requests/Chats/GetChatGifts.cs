using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Chats;

/// <summary>
/// Returns the gifts owned by a chat.
/// </summary>
public class GetChatGifts : BaseRequest
{
    /// <summary>
    /// Optional. Pass True to exclude gifts that aren't saved to the chat's profile page
    /// </summary>
    public bool? ExcludeUnsaved { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude gifts that are saved to the chat's profile page
    /// </summary>
    public bool? ExcludeSaved { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude gifts that can be purchased an unlimited number of times
    /// </summary>
    public bool? ExcludeUnlimited { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude gifts that can be purchased a limited number of times and can be upgraded to unique
    /// </summary>
    public bool? ExcludeLimitedUpgradable { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude gifts that can be purchased a limited number of times and can't be upgraded to unique
    /// </summary>
    public bool? ExcludeLimitedNonUpgradable { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude gifts that were assigned from the TON blockchain and can't be resold or transferred in Telegram
    /// </summary>
    public bool? ExcludeFromBlockchain { get; set; }

    /// <summary>
    /// Optional. Pass True to exclude unique gifts
    /// </summary>
    public bool? ExcludeUnique { get; set; }

    /// <summary>
    /// Optional. Pass True to sort results by gift price instead of send date
    /// </summary>
    public bool? SortByPrice { get; set; }

    /// <summary>
    /// Optional. Offset of the first entry to return, as received from the previous request
    /// </summary>
    public string Offset { get; set; }

    /// <summary>
    /// Optional. The maximum number of gifts to be returned; 1-100
    /// </summary>
    public int? Limit { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
