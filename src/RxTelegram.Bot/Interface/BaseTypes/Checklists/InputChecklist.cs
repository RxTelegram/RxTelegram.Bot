using RxTelegram.Bot.Interface.BaseTypes.Enums;
using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a checklist to create.
/// </summary>
public class InputChecklist
{
    /// <summary>
    /// Title of the checklist; 1-255 characters after entities parsing
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// Optional. Mode for parsing entities in the title
    /// </summary>
    public ParseMode? ParseMode { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the title, which can be specified instead of parse_mode
    /// </summary>
    public List<MessageEntity> TitleEntities { get; set; }

    /// <summary>
    /// List of 1-30 tasks in the checklist
    /// </summary>
    public List<InputChecklistTask> Tasks { get; set; }

    /// <summary>
    /// Optional. Pass True if other users can add tasks to the checklist
    /// </summary>
    public bool? OthersCanAddTasks { get; set; }

    /// <summary>
    /// Optional. Pass True if other users can mark tasks as done or not done in the checklist
    /// </summary>
    public bool? OthersCanMarkTasksAsDone { get; set; }
}
