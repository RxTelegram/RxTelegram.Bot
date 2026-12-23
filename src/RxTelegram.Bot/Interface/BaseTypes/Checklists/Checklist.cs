using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a checklist.
/// </summary>
public class Checklist
{
    /// <summary>
    /// Title of the checklist
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the checklist title
    /// </summary>
    public List<MessageEntity> TitleEntities { get; set; }

    /// <summary>
    /// List of tasks in the checklist
    /// </summary>
    public List<ChecklistTask> Tasks { get; set; }

    /// <summary>
    /// Optional. True, if users other than the creator of the list can add tasks to the list
    /// </summary>
    public bool? OthersCanAddTasks { get; set; }

    /// <summary>
    /// Optional. True, if users other than the creator of the list can mark tasks as done or not done
    /// </summary>
    public bool? OthersCanMarkTasksAsDone { get; set; }
}
