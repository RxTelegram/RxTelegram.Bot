namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes a service message about the rejection of a suggested post.
/// </summary>
public class SuggestedPostDeclined
{
    /// <summary>
    /// Optional. Message containing the suggested post
    /// </summary>
    public Message SuggestedPostMessage { get; set; }

    /// <summary>
    /// Optional. Comment with which the post was declined
    /// </summary>
    public string Comment { get; set; }
}
