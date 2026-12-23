using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a service message about checklist tasks marked as done or not done.
/// </summary>
public class ChecklistTasksDone
{
    /// <summary>
    /// Optional. Message containing the checklist whose tasks were marked as done or not done
    /// </summary>
    public Message ChecklistMessage { get; set; }

    /// <summary>
    /// Optional. Identifiers of the tasks that were marked as done
    /// </summary>
    public List<int> MarkedAsDoneTaskIds { get; set; }

    /// <summary>
    /// Optional. Identifiers of the tasks that were marked as not done
    /// </summary>
    public List<int> MarkedAsNotDoneTaskIds { get; set; }
}
