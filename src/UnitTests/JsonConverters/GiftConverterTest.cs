using Newtonsoft.Json;
using NUnit.Framework;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Gifts;

namespace RxTelegram.Bot.UnitTests.JsonConverters;

[TestFixture]
public class GiftConverterTest : BaseConverterTest
{
    private const string Sticker =
        "{\"file_id\":\"abc\",\"file_unique_id\":\"def\",\"type\":\"regular\",\"width\":100,\"height\":100,\"is_animated\":false,\"is_video\":false}";

    [Test]
    public void ShouldDeserializeOwnedGiftRegular()
    {
        const string json = "{\"total_count\":1,\"gifts\":[{\"type\":\"regular\",\"owned_gift_id\":\"gift-1\",\"send_date\":123," +
                            "\"convert_star_count\":25,\"gift\":{\"id\":\"1\",\"star_count\":50,\"sticker\":" + Sticker + "}}]}";

        var ownedGifts = JsonConvert.DeserializeObject<OwnedGifts>(json, JsonSerializerSettings);

        Assert.That(ownedGifts, Is.Not.Null);
        Assert.That(ownedGifts.TotalCount, Is.EqualTo(1));
        Assert.That(ownedGifts.Gifts, Has.Count.EqualTo(1));
        Assert.That(ownedGifts.Gifts[0], Is.TypeOf<OwnedGiftRegular>());

        var regular = (OwnedGiftRegular) ownedGifts.Gifts[0];
        Assert.That(regular.Type, Is.EqualTo(OwnedGiftType.Regular));
        Assert.That(regular.OwnedGiftId, Is.EqualTo("gift-1"));
        Assert.That(regular.ConvertStarCount, Is.EqualTo(25));
        Assert.That(regular.Gift.StarCount, Is.EqualTo(50));
    }

    [Test]
    public void ShouldDeserializeOwnedGiftUnique()
    {
        const string json = "{\"total_count\":1,\"next_offset\":\"next\",\"gifts\":[{\"type\":\"unique\",\"send_date\":123," +
                            "\"transfer_star_count\":10,\"gift\":{\"base_name\":\"Base\",\"name\":\"Unique-1\",\"number\":7," +
                            "\"model\":{\"name\":\"Model\",\"rarity_per_mille\":15,\"sticker\":" + Sticker + "}," +
                            "\"symbol\":{\"name\":\"Symbol\",\"rarity_per_mille\":5,\"sticker\":" + Sticker + "}," +
                            "\"backdrop\":{\"name\":\"Backdrop\",\"rarity_per_mille\":3," +
                            "\"colors\":{\"center_color\":1,\"edge_color\":2,\"symbol_color\":3,\"text_color\":4}}}}]}";

        var ownedGifts = JsonConvert.DeserializeObject<OwnedGifts>(json, JsonSerializerSettings);

        Assert.That(ownedGifts, Is.Not.Null);
        Assert.That(ownedGifts.NextOffset, Is.EqualTo("next"));
        Assert.That(ownedGifts.Gifts[0], Is.TypeOf<OwnedGiftUnique>());

        var unique = (OwnedGiftUnique) ownedGifts.Gifts[0];
        Assert.That(unique.Type, Is.EqualTo(OwnedGiftType.Unique));
        Assert.That(unique.TransferStarCount, Is.EqualTo(10));
        Assert.That(unique.Gift.Name, Is.EqualTo("Unique-1"));
        Assert.That(unique.Gift.Number, Is.EqualTo(7));
        Assert.That(unique.Gift.Model.RarityPerMille, Is.EqualTo(15));
        Assert.That(unique.Gift.Symbol.Name, Is.EqualTo("Symbol"));
        Assert.That(unique.Gift.Backdrop.Colors.TextColor, Is.EqualTo(4));
    }

    [Test]
    public void ShouldDeserializeUniqueGiftInfoOrigin()
    {
        const string json = "{\"origin\":\"transfer\",\"owned_gift_id\":\"gift-2\",\"gift\":{\"base_name\":\"Base\"," +
                            "\"name\":\"Unique-2\",\"number\":1}}";

        var uniqueGiftInfo = JsonConvert.DeserializeObject<UniqueGiftInfo>(json, JsonSerializerSettings);

        Assert.That(uniqueGiftInfo, Is.Not.Null);
        Assert.That(uniqueGiftInfo.Origin, Is.EqualTo(UniqueGiftOrigin.Transfer));
        Assert.That(uniqueGiftInfo.Gift.Name, Is.EqualTo("Unique-2"));
    }
}
