using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.InputMedia;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Attachments;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests;

/// <summary>
/// Covers the file upload path: whether a request goes out as JSON or as multipart,
/// and how streams are turned into form parts and attach:// references.
/// </summary>
[TestFixture]
public class MultiPartJsonWriterTest
{
    private const string Token = "123456:ABC-DEFG1234ghIkl-zyx57W2v1u123ew11";

    private RecordingHttpMessageHandler _handler;
    private TelegramBot _bot;

    [SetUp]
    public void TestInitialize()
    {
        _handler = RecordingHttpMessageHandler.Ok();
        _bot = new TelegramBot(new BotInfo(Token), _handler);
    }

    private static Stream FileStream() => new MemoryStream(new byte[] { 1, 2, 3, 4 });

    [Test]
    public async Task RequestWithoutStreamIsSentAsJson()
    {
        _handler.ResultJson = "{}";

        await _bot.SendPhoto(new SendPhoto
                             {
                                 ChatId = 1L,
                                 Photo = new InputFile("existing-file-id")
                             });

        Assert.That(_handler.LastRequest.IsMultipart, Is.False);
        Assert.That(_handler.LastRequest.Body, Does.Contain("existing-file-id"));
    }

    [Test]
    public async Task StreamAtTopLevelBecomesItsOwnFormPart()
    {
        _handler.ResultJson = "{}";

        await _bot.SendPhoto(new SendPhoto
                             {
                                 ChatId = 1L,
                                 Photo = new InputFile(FileStream(), "picture.jpg")
                             });

        var request = _handler.LastRequest;
        Assert.Multiple(() =>
        {
            Assert.That(request.IsMultipart, Is.True, "A request carrying a stream must be sent as multipart.");
            Assert.That(request.MultipartFieldNames, Does.Contain("photo"));
            Assert.That(request.MultipartFileNames, Does.Contain("picture.jpg"));
            // A top level stream is referenced by its form field, not through attach://.
            Assert.That(request.Body, Does.Not.Contain("attach://"));
        });
    }

    [Test]
    public async Task NestedStreamIsReferencedByAttachUrl()
    {
        _handler.ResultJson = "[]";

        await _bot.SendMediaGroup(new SendMediaGroup
                                  {
                                      ChatId = 1L,
                                      Media = new List<BaseInputMedia>
                                              {
                                                  new InputMediaPhoto(FileStream(), "nested.jpg")
                                              }
                                  });

        var request = _handler.LastRequest;
        Assert.Multiple(() =>
        {
            Assert.That(request.IsMultipart, Is.True);
            // Nested streams cannot be a plain form field, so they are uploaded under their own
            // name and referenced from the JSON via attach://.
            Assert.That(request.Body, Does.Contain("attach://nested.jpg"));
            Assert.That(request.MultipartFieldNames, Does.Contain("nested.jpg"));
        });
    }

    [Test]
    public async Task StreamWithoutFileNameStillGetsAName()
    {
        _handler.ResultJson = "{}";

        await _bot.SendDocument(new SendDocument
                                {
                                    ChatId = 1L,
                                    Document = new InputFile(FileStream())
                                });

        var request = _handler.LastRequest;
        Assert.That(request.IsMultipart, Is.True);
        Assert.That(request.MultipartFileNames.Single(), Is.Not.Empty);
    }

    [Test]
    public async Task ScalarPropertiesSurviveTheMultipartPath()
    {
        _handler.ResultJson = "{}";

        await _bot.SendPhoto(new SendPhoto
                             {
                                 ChatId = 4711L,
                                 Caption = "a caption",
                                 DisableNotification = true,
                                 Photo = new InputFile(FileStream(), "picture.jpg")
                             });

        var request = _handler.LastRequest;
        Assert.Multiple(() =>
        {
            Assert.That(request.MultipartFieldNames, Does.Contain("chat_id"));
            Assert.That(request.MultipartFieldNames, Does.Contain("caption"));
            Assert.That(request.Body, Does.Contain("4711"));
            Assert.That(request.Body, Does.Contain("a caption"));
        });
    }
}
