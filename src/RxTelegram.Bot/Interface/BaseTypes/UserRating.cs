namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes the rating of a user based on their Telegram Star spendings.
/// </summary>
public class UserRating
{
    /// <summary>
    /// Current level of the user
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// Numerical value of the rating
    /// </summary>
    public int Rating { get; set; }

    /// <summary>
    /// The rating value required to get the current level
    /// </summary>
    public int CurrentLevelRating { get; set; }

    /// <summary>
    /// Optional. The rating value required to get to the next level
    /// </summary>
    public int? NextLevelRating { get; set; }
}
