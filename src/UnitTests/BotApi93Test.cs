using System.Threading.Tasks;
using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Exceptions;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Gifts;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;
using RxTelegram.Bot.Interface.Business.Requests;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests;

[TestFixture]
public class BotApi93Test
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

    [Test]
    public void ResaleGiftIsDeserialized()
    {
        var info = JsonConvert.DeserializeObject<UniqueGiftInfo>(
            "{\"origin\":\"gifted_upgrade\",\"last_resale_currency\":\"TON\",\"last_resale_amount\":5000000000}",
            BaseTelegramBot.JsonSerializerSettings);

        Assert.That(info.Origin, Is.EqualTo(UniqueGiftOrigin.GiftedUpgrade));
        Assert.That(info.LastResaleAmount, Is.EqualTo(5000000000));
    }

    [Test]
    public async Task GiftFiltersUseTheNewNames()
    {
        _handler.ResultJson = "{}";

        await _bot.GetBusinessAccountGifts(new GetBusinessAccountGifts
                                           {
                                               BusinessConnectionId = "connection",
                                               ExcludeLimitedNonUpgradable = true
                                           });

        Assert.That(_handler.LastRequest.Body, Does.Contain("exclude_limited_non_upgradable"));
    }

    [Test]
    public void DraftNeedsANonZeroId() =>
        Assert.ThrowsAsync<RequestValidationException>(() => _bot.SendMessageDraft(new SendMessageDraft { ChatId = 1L, Text = "a" }));
}
