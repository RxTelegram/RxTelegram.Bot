using System;
using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// This object contains information about one answer option in a poll.
/// </summary>
public class PollOption
{
    /// <summary>
    /// Option text, 1-100 characters
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the option text. Currently, only custom emoji entities are allowed in poll option texts
    /// </summary>
    public List<MessageEntity> TextEntities { get; set; }

    /// <summary>
    /// Number of users that voted for this option
    /// </summary>
    public int VoterCount { get; set; }

    /// <summary>
    /// Unique identifier of the option, persistent on option addition and deletion
    /// </summary>
    public string PersistentId { get; set; }

    /// <summary>
    /// Optional. User who added the option; omitted if the option wasn't added by a user
    /// </summary>
    public User AddedByUser { get; set; }

    /// <summary>
    /// Optional. Chat that added the option; omitted if the option wasn't added by a chat
    /// </summary>
    public Chat AddedByChat { get; set; }

    /// <summary>
    /// Optional. Point in time when the option was added
    /// </summary>
    public DateTime? AdditionDate { get; set; }
}
