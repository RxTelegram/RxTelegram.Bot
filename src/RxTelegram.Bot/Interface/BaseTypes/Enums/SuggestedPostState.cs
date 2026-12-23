namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

/// <summary>
/// State of a suggested post.
/// </summary>
public enum SuggestedPostState
{
    /// <summary>
    /// Not yet approved or declined
    /// </summary>
    Pending,

    /// <summary>
    /// Approved
    /// </summary>
    Approved,

    /// <summary>
    /// Declined
    /// </summary>
    Declined
}
