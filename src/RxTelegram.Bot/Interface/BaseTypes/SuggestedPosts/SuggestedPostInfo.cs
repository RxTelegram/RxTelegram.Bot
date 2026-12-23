using RxTelegram.Bot.Interface.BaseTypes.Enums;
using System;

namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Contains information about a suggested post.
/// </summary>
public class SuggestedPostInfo
{
    /// <summary>
    /// State of the suggested post
    /// </summary>
    public SuggestedPostState State { get; set; }

    /// <summary>
    /// Optional. Proposed price of the post. If omitted, the post is unpaid
    /// </summary>
    public SuggestedPostPrice Price { get; set; }

    /// <summary>
    /// Optional. Proposed send date of the post
    /// </summary>
    public DateTime? SendDate { get; set; }
}
