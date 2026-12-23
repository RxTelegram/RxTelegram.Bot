using RxTelegram.Bot.Interface.BaseTypes.Requests.Base;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.Validation;

namespace RxTelegram.Bot.Interface.Story.Requests;

/// <summary>
/// Reposts a story on behalf of a business account from another business account.
/// </summary>
public class RepostStory : BaseBusinessRequest
{
    /// <summary>
    /// Unique identifier of the chat which posted the story that should be reposted
    /// </summary>
    public long FromChatId { get; set; }

    /// <summary>
    /// Unique identifier of the story that should be reposted
    /// </summary>
    public int FromStoryId { get; set; }

    /// <summary>
    /// Period after which the story is moved to the archive, in seconds
    /// </summary>
    public int ActivePeriod { get; set; }

    /// <summary>
    /// Optional. Pass True to keep the story accessible after it expires
    /// </summary>
    public bool? PostToChatPage { get; set; }

    /// <summary>
    /// Optional. Pass True if the content of the story must be protected from forwarding and screenshotting
    /// </summary>
    public bool? ProtectContent { get; set; }

    protected override IValidationResult Validate() => this.CreateValidation();
}
