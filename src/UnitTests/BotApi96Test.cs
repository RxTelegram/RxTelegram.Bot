using System;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Attachments;
using RxTelegram.Bot.Interface.Setup;

namespace RxTelegram.Bot.UnitTests;

[TestFixture]
public class BotApi96Test
{
    private static SendPoll Quiz(params int[] correct) =>
        new SendPoll
        {
            ChatId = 1L,
            Question = "question",
            Type = PollType.Quiz,
            Options = new[] { new InputPollOption { Text = "a" }, new InputPollOption { Text = "b" } },
            CorrectOptionIds = correct
        };

    [Test]
    public void QuizNeedsACorrectOption()
    {
        Assert.That(Quiz().IsValid(), Is.False);
        Assert.That(Quiz(0, 1).IsValid(), Is.True);
    }

    [Test]
    public void PollAndManagedBotUpdateAreDeserialized()
    {
        var update = JsonConvert.DeserializeObject<Update>(
            "{\"poll\":{\"correct_option_ids\":[0,1],\"options\":[{\"persistent_id\":\"p\",\"addition_date\":1000}]}," +
            "\"managed_bot\":{\"bot\":{\"id\":5}}}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(update.Poll.CorrectOptionIds, Is.EqualTo(new[] { 0, 1 }));
        Assert.That(update.ManagedBot.Bot.Id, Is.EqualTo(5));
    }

    [Test]
    public void ManagedBotIsAnAllowedUpdateValue() =>
        Assert.That(JsonConvert.SerializeObject(UpdateType.ManagedBot, BaseTelegramBot.JsonSerializerSettings),
                    Is.EqualTo("\"managed_bot\""));
}
