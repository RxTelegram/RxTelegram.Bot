using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Exceptions;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Checklists;
using RxTelegram.Bot.Interface.Business.Requests;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests;

/// <summary>
/// Covers the checklists introduced with Bot API 9.1.
/// </summary>
[TestFixture]
public class ChecklistTest
{
    private RecordingHttpMessageHandler _handler;
    private TelegramBot _bot;

    [SetUp]
    public void TestInitialize()
    {
        _handler = RecordingHttpMessageHandler.Ok();
        _handler.ResultJson = "{}";
        _bot = new TelegramBot(new BotInfo("123456:ABC-DEFG1234ghIkl-zyx57W2v1u123ew11"), _handler);
    }

    private static SendChecklist Request(params InputChecklistTask[] tasks) =>
        new SendChecklist
        {
            BusinessConnectionId = "connection",
            ChatId = 1L,
            Checklist = new InputChecklist { Title = "title", Tasks = tasks.ToList() }
        };

    private static InputChecklistTask Task_(int id) => new InputChecklistTask { Id = id, Text = "task" };

    [Test]
    public async Task ChecklistIsSerialized()
    {
        await _bot.SendChecklist(Request(Task_(1)));

        Assert.That(_handler.LastRequest.Body, Does.Contain("\"tasks\""));
        Assert.That(_handler.LastRequest.Body, Does.Not.Contain("parse_mode"));
    }

    private static IEnumerable<InputChecklistTask[]> InvalidTasks()
    {
        yield return [];
        yield return Enumerable.Range(1, 31).Select(Task_).ToArray();
        yield return [Task_(1), Task_(1)];
        yield return [Task_(0)];
        yield return [new InputChecklistTask { Id = 1 }];
    }

    [TestCaseSource(nameof(InvalidTasks))]
    public void InvalidTasksAreRejected(InputChecklistTask[] tasks) =>
        Assert.ThrowsAsync<RequestValidationException>(() => _bot.SendChecklist(Request(tasks)));

    [Test]
    public void ChecklistServiceMessageIsDeserialized()
    {
        var message = JsonConvert.DeserializeObject<Message>(
            "{\"checklist_tasks_done\":{\"marked_as_done_task_ids\":[2]}," +
            "\"direct_message_price_changed\":{\"are_direct_messages_enabled\":true,\"direct_message_star_count\":5}}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(message.ChecklistTasksDone.MarkedAsDoneTaskIds, Is.EqualTo(new[] { 2 }));
        Assert.That(message.DirectMessagePriceChanged.DirectMessageStarCount, Is.EqualTo(5));
    }
}
