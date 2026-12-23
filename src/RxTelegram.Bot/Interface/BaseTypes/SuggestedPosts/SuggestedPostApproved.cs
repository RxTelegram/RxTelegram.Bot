using System;

namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Describes a service message about the approval of a suggested post.
/// </summary>
public class SuggestedPostApproved
{
    /// <summary>
    /// Optional. Message containing the suggested post
    /// </summary>
    public Message SuggestedPostMessage { get; set; }

    /// <summary>
    /// Optional. Amount paid for the post
    /// </summary>
    public SuggestedPostPrice Price { get; set; }

    /// <summary>
    /// Date when the post will be published
    /// </summary>
    public DateTime SendDate { get; set; }
}
