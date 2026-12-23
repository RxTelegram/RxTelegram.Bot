using System;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Chats;

namespace RxTelegram.Bot.UnitTests;

[TestFixture]
public class BotApi95Test
{
    [Test]
    public void DateTimeEntityIsDeserialized()
    {
        var entity = JsonConvert.DeserializeObject<MessageEntity>("{\"type\":\"date_time\",\"unix_time\":1000,\"date_time_format\":\"r\"}",
                                                                  BaseTelegramBot.JsonSerializerSettings);

        Assert.That(entity.Type, Is.EqualTo(MessageEntityType.DateTime));
        Assert.That(entity.UnixTime, Is.EqualTo(DateTime.UnixEpoch.AddSeconds(1000)));
    }

    [TestCase(null, true)]
    [TestCase("1234567890123456", true)]
    [TestCase("12345678901234567", false)]
    public void TagLengthIsLimited(string tag, bool valid) =>
        Assert.That(new SetChatMemberTag { ChatId = 1L, UserId = 1, Tag = tag }.IsValid(), Is.EqualTo(valid));
}
