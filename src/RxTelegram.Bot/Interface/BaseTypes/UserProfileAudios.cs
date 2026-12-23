using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Represents the audios displayed on a user's profile.
/// </summary>
public class UserProfileAudios
{
    /// <summary>
    /// Total number of profile audios for the target user
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Requested profile audios
    /// </summary>
    public List<Audio> Audios { get; set; }
}
