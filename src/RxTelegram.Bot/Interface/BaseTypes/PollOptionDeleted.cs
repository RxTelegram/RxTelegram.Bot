using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes;

/// <summary>
/// Describes a service message about an option deleted from a poll.
/// </summary>
public class PollOptionDeleted
{
    /// <summary>
    /// Optional. Message containing the poll, if known
    /// </summary>
    public Message PollMessage { get; set; }

    /// <summary>
    /// Unique identifier of the option
    /// </summary>
    public string OptionPersistentId { get; set; }

    /// <summary>
    /// Option text
    /// </summary>
    public string OptionText { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the option text
    /// </summary>
    public List<MessageEntity> OptionTextEntities { get; set; }
}
