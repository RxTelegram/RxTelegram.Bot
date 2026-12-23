using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.BaseTypes.Requests.Users;

/// <summary>
/// Returns the list of profile audios of a user.
/// </summary>
public class GetUserProfileAudios : BaseValidation
{
    /// <summary>
    /// Unique identifier of the target user
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Optional. Sequential number of the first audio to be returned
    /// </summary>
    public int? Offset { get; set; }

    /// <summary>
    /// Optional. Limits the number of audios to be retrieved; 1-100, defaults to 100
    /// </summary>
    public int? Limit { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
