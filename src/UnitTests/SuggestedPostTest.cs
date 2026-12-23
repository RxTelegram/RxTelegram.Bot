using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Exceptions;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;
using RxTelegram.Bot.Interface.BaseTypes.SuggestedPosts;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests;

/// <summary>
/// Covers direct messages topics and suggested posts introduced with Bot API 9.2.
/// </summary>
[TestFixture]
public class SuggestedPostTest
{
    private RecordingHttpMessageHandler _handler;
    private TelegramBot _bot;

    [SetUp]
    public void TestInitialize()
    {
        _handler = RecordingHttpMessageHandler.Ok();
        _handler.ResultJson = "true";
        _bot = new TelegramBot(new BotInfo("123456:ABC-DEFG1234ghIkl-zyx57W2v1u123ew11"), _handler);
    }

    private static int CountRequestsWith(string property) =>
        typeof(TelegramBot).Assembly.GetExportedTypes()
                           .Where(x => x.Name.StartsWith("Send") || x.Name.StartsWith("Copy") || x.Name.StartsWith("Forward"))
                           .Count(x => x.GetProperty(property, BindingFlags.Public | BindingFlags.Instance) != null);

    [Test]
    public void EveryListedRequestHasTheNewParameters()
    {
        Assert.That(CountRequestsWith("DirectMessagesTopicId"), Is.EqualTo(20));
        Assert.That(CountRequestsWith("SuggestedPostParameters"), Is.EqualTo(17));
    }

    [Test]
    public async Task SuggestedPostParametersAreSerialized()
    {
        _handler.ResultJson = "{}";

        await _bot.SendMessage(new SendMessage
                               {
                                   ChatId = 1L,
                                   Text = "text",
                                   DirectMessagesTopicId = 5,
                                   SuggestedPostParameters = new SuggestedPostParameters
                                                             {
                                                                 Price = new SuggestedPostPrice { Currency = "XTR", Amount = 5 },
                                                                 SendDate = DateTime.UnixEpoch.AddSeconds(1000)
                                                             }
                               });

        Assert.That(_handler.LastRequest.Body, Does.Contain("\"direct_messages_topic_id\": 5"));
        Assert.That(_handler.LastRequest.Body, Does.Contain("\"send_date\": 1000"));
    }

    [Test]
    public void TooLongDeclineCommentIsRejected() =>
        Assert.ThrowsAsync<RequestValidationException>(() => _bot.DeclineSuggestedPost(new DeclineSuggestedPost
                                                                                       {
                                                                                           ChatId = 1L,
                                                                                           MessageId = 1,
                                                                                           Comment = new string('a', 129)
                                                                                       }));

    [Test]
    public void ServiceMessagesAreDeserialized()
    {
        var message = JsonConvert.DeserializeObject<Message>(
            "{\"suggested_post_info\":{\"state\":\"approved\"}," +
            "\"suggested_post_refunded\":{\"reason\":\"post_deleted\"}," +
            "\"direct_messages_topic\":{\"topic_id\":4503599627370495}}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(message.SuggestedPostInfo.State, Is.EqualTo(SuggestedPostState.Approved));
        Assert.That(message.SuggestedPostRefunded.Reason, Is.EqualTo(SuggestedPostRefundReason.PostDeleted));
        Assert.That(message.DirectMessagesTopic.TopicId, Is.EqualTo(4503599627370495));
    }
}
