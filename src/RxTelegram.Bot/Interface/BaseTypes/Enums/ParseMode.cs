using System.Runtime.Serialization;

namespace RxTelegram.Bot.Interface.BaseTypes.Enums;

/// <summary>
/// Formatting options, see https://core.telegram.org/bots/api#formatting-options
/// </summary>
public enum ParseMode
{
    // The names are set explicitly, the snake case naming strategy would turn MarkdownV2 into markdown_v2,
    // which Telegram rejects.
    [EnumMember(Value = "MarkdownV2")]
    MarkdownV2,

    [EnumMember(Value = "Markdown")]
    Markdown,

    [EnumMember(Value = "HTML")]
    HTML
}
