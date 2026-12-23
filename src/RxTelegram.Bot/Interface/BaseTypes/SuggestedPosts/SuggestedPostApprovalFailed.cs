namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes a service message about the failed approval of a suggested post.
/// </summary>
public class SuggestedPostApprovalFailed
{
    /// <summary>
    /// Optional. Message containing the suggested post
    /// </summary>
    public Message SuggestedPostMessage { get; set; }

    /// <summary>
    /// Expected price of the post
    /// </summary>
    public SuggestedPostPrice Price { get; set; }
}
