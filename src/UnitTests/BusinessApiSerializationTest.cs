using System.IO;
using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.InputMedia;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;
using RxTelegram.Bot.Interface.Business.Requests;
using RxTelegram.Bot.Interface.Payments;
using RxTelegram.Bot.Interface.Story.Requests;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests;

/// <summary>
/// Covers the wire format of the types introduced with Bot API 9.0.
/// </summary>
[TestFixture]
public class BusinessApiSerializationTest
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

    private static Stream FileStream() => new MemoryStream(new byte[] { 1, 2, 3, 4 });

    [Test]
    public async Task ProfilePhotoStreamIsUploadedAndReferenced()
    {
        await _bot.SetBusinessAccountProfilePhoto(new SetBusinessAccountProfilePhoto
                                                  {
                                                      BusinessConnectionId = "connection",
                                                      Photo = new InputProfilePhotoAnimated
                                                              {
                                                                  Animation = new MemoryStream(new byte[] { 1 }),
                                                                  MainFrameTimestamp = 1.5
                                                              }
                                                  });

        Assert.That(_handler.LastRequest.IsMultipart, Is.True);
        Assert.That(_handler.LastRequest.Body, Does.Contain("attach://"));
        Assert.That(_handler.LastRequest.Body, Does.Contain("\"main_frame_timestamp\":1.5"));
    }

    [Test]
    public async Task StoryVideoStreamIsUploadedAndReferenced()
    {
        _handler.ResultJson = "{}";

        await _bot.PostStory(new PostStory
                             {
                                 BusinessConnectionId = "connection",
                                 ActivePeriod = 86400,
                                 Content = new InputStoryContentVideo
                                           {
                                               Video = new Interface.BaseTypes.Requests.Attachments.InputFile(FileStream(), "story.mp4"),
                                               IsAnimation = true
                                           }
                             });

        Assert.That(_handler.LastRequest.IsMultipart, Is.True);
        Assert.That(_handler.LastRequest.Body, Does.Contain("attach://story.mp4"));
        Assert.That(_handler.LastRequest.Body, Does.Contain("\"is_animation\":true"));
    }

    [Test]
    public async Task UnsetTextParseModeIsNotSent()
    {
        await _bot.GiftPremiumSubscription(new GiftPremiumSubscription { UserId = 1, MonthCount = 3, StarCount = 1000 });

        Assert.That(_handler.LastRequest.Body, Does.Not.Contain("text_parse_mode"));
    }

    [Test]
    public async Task UsernameAndBioCanBeOmittedToRemoveThem()
    {
        await _bot.SetBusinessAccountUsername(new SetBusinessAccountUsername { BusinessConnectionId = "connection" });
        await _bot.SetBusinessAccountBio(new SetBusinessAccountBio { BusinessConnectionId = "connection" });

        Assert.That(_handler.LastRequest.Body, Does.Not.Contain("\"bio\""));
    }

    [Test]
    public void TransactionTypeIsDeserialized()
    {
        var partner = JsonConvert.DeserializeObject<TransactionPartnerUser>(
            "{\"type\":\"user\",\"transaction_type\":\"business_account_transfer\"}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(partner.TransactionType, Is.EqualTo(TransactionType.BusinessAccountTransfer));
    }
}
