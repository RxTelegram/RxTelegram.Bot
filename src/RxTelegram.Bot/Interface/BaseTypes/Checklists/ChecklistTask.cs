using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a task in a checklist.
/// </summary>
public class ChecklistTask
{
    /// <summary>
    /// Unique identifier of the task
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Text of the task
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the task text
    /// </summary>
    public List<MessageEntity> TextEntities { get; set; }

    /// <summary>
    /// Optional. User that completed the task; omitted if the task wasn't completed
    /// </summary>
    public User CompletedByUser { get; set; }

    /// <summary>
    /// Optional. Point in time (Unix timestamp) when the task was completed; 0 if the task wasn't completed
    /// </summary>
    public int? CompletionDate { get; set; }

    /// <summary>
    /// Optional. Chat that completed the task; omitted if the task wasn't completed by a chat
    /// </summary>
    public Chat CompletedByChat { get; set; }
}
