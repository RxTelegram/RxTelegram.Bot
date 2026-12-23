using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;

namespace RxTelegram.Bot.UnitTests;

[TestFixture]
public class BotApi94Test
{
    [Test]
    public void ButtonStyleIsSerialized()
    {
        var json = JsonConvert.SerializeObject(new InlineKeyboardButton { Text = "a", Style = ButtonStyle.Danger },
                                               BaseTelegramBot.JsonSerializerSettings);

        Assert.That(json, Does.Contain("\"style\":\"danger\""));
        Assert.That(json, Does.Not.Contain("icon_custom_emoji_id"));
    }

    [Test]
    public void ServiceMessagesAndQualitiesAreDeserialized()
    {
        var message = JsonConvert.DeserializeObject<Message>(
            "{\"chat_owner_changed\":{\"new_owner\":{\"id\":7}},\"video\":{\"qualities\":[{\"file_id\":\"f\",\"codec\":\"h264\"}]}}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(message.ChatOwnerChanged.NewOwner.Id, Is.EqualTo(7));
        Assert.That(message.Video.Qualities[0].FileId, Is.EqualTo("f"));
    }
}
