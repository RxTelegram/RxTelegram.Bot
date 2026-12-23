using System;

namespace RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;

/// <summary>
/// Contains parameters of a post that is being suggested by the bot.
/// </summary>
public class SuggestedPostParameters
{
    /// <summary>
    /// Optional. Proposed price for the post. If omitted, the post is unpaid
    /// </summary>
    public SuggestedPostPrice Price { get; set; }

    /// <summary>
    /// Optional. Proposed send date of the post; between 300 seconds and 30 days in the future
    /// </summary>
    public DateTime? SendDate { get; set; }
}
