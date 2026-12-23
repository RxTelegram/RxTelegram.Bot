using RxTelegram.Bot.Interface.BaseTypes.Enums;
using System.Collections.Generic;

namespace RxTelegram.Bot.Interface.BaseTypes.Checklists;

/// <summary>
/// Describes a task to add to a checklist.
/// </summary>
public class InputChecklistTask
{
    /// <summary>
    /// Unique identifier of the task; must be positive and unique among all task identifiers currently present in the checklist
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Text of the task; 1-100 characters after entities parsing
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Optional. Mode for parsing entities in the text
    /// </summary>
    public ParseMode? ParseMode { get; set; }

    /// <summary>
    /// Optional. Special entities that appear in the text, which can be specified instead of parse_mode
    /// </summary>
    public List<MessageEntity> TextEntities { get; set; }
}
