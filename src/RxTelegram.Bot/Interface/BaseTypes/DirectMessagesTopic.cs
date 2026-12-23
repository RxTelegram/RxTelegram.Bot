namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a topic of a direct messages chat.
/// </summary>
public class DirectMessagesTopic
{
    /// <summary>
    /// Unique identifier of the topic
    /// </summary>
    public long TopicId { get; set; }

    /// <summary>
    /// Optional. Information about the user that created the topic
    /// </summary>
    public User User { get; set; }
}
