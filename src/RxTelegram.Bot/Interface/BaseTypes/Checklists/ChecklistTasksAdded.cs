using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a service message about tasks added to a checklist.
/// </summary>
public class ChecklistTasksAdded
{
    /// <summary>
    /// Optional. Message containing the checklist to which the tasks were added
    /// </summary>
    public Message ChecklistMessage { get; set; }

    /// <summary>
    /// List of tasks added to the checklist
    /// </summary>
    public List<ChecklistTask> Tasks { get; set; }
}
