using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RxTelegram.Bot.Interface.Story;
using RxTelegram.Bot.Interface.Story.Enums;
using RxTelegram.Bot.Interface.Story.Requests;

namespace RxTelegram.Bot.UnitTests.JsonConverters;

[TestFixture]
public class StoryAreaConverterTest : BaseConverterTest
{
    private static StoryAreaPosition Position =>
        new StoryAreaPosition
        {
            XPercentage = 50,
            YPercentage = 50,
            WidthPercentage = 10,
            HeightPercentage = 10,
            RotationAngle = 0,
            CornerRadiusPercentage = 1
        };

    [Test]
    public void ShouldSerializeStoryAreaTypeAsNestedObject()
    {
        var storyArea = new StoryArea
                        {
                            Position = Position,
                            Type = new StoryAreaTypeLink { Url = "https://telegram.org" }
                        };

        var json = JObject.Parse(JsonConvert.SerializeObject(storyArea, JsonSerializerSettings));

        Assert.That(json["type"], Is.Not.Null);
        Assert.That(json["type"]["type"]?.ToString(), Is.EqualTo("link"));
        Assert.That(json["type"]["url"]?.ToString(), Is.EqualTo("https://telegram.org"));
        Assert.That(json["position"]["x_percentage"]?.Value<float>(), Is.EqualTo(50));
    }

    [Test]
    public void ShouldSerializeSnakeCaseAreaType()
    {
        var storyArea = new StoryArea
                        {
                            Position = Position,
                            Type = new StoryAreaTypeUniqueGift { Name = "Unique-1" }
                        };

        var json = JObject.Parse(JsonConvert.SerializeObject(storyArea, JsonSerializerSettings));

        Assert.That(json["type"]["type"]?.ToString(), Is.EqualTo("unique_gift"));
        Assert.That(json["type"]["name"]?.ToString(), Is.EqualTo("Unique-1"));
    }

    [Test]
    public void ShouldSerializeDifferentAreaTypesInOneStory()
    {
        var postStory = new PostStory
                        {
                            BusinessConnectionId = "connection-1",
                            ActivePeriod = 6 * 3600,
                            Areas = new List<StoryArea>
                                    {
                                        new StoryArea
                                        {
                                            Position = Position,
                                            Type = new StoryAreaTypeWeather
                                                   {
                                                       Temperature = 21.5f,
                                                       Emoji = "☀",
                                                       BackgroundColor = 16777215
                                                   }
                                        },
                                        new StoryArea
                                        {
                                            Position = Position,
                                            Type = new StoryAreaTypeLocation { Latitude = 1.5f, Longitude = 2.5f }
                                        }
                                    }
                        };

        var json = JObject.Parse(JsonConvert.SerializeObject(postStory, JsonSerializerSettings));
        var areas = (JArray) json["areas"];

        Assert.That(areas, Has.Count.EqualTo(2));
        Assert.That(areas[0]["type"]["type"]?.ToString(), Is.EqualTo("weather"));
        Assert.That(areas[0]["type"]["temperature"]?.Value<float>(), Is.EqualTo(21.5f));
        Assert.That(areas[1]["type"]["type"]?.ToString(), Is.EqualTo("location"));
        Assert.That(areas[1]["type"]["latitude"]?.Value<float>(), Is.EqualTo(1.5f));
    }

    [Test]
    public void ShouldDeclareEveryAreaTypeInEnum()
    {
        Assert.Multiple(() =>
        {
            Assert.That(new StoryAreaTypeLink().Type, Is.EqualTo(StoryAreaTypes.Link));
            Assert.That(new StoryAreaTypeLocation().Type, Is.EqualTo(StoryAreaTypes.Location));
            Assert.That(new StoryAreaTypeSuggestedReaction().Type, Is.EqualTo(StoryAreaTypes.SuggestedReaction));
            Assert.That(new StoryAreaTypeUniqueGift().Type, Is.EqualTo(StoryAreaTypes.UniqueGift));
            Assert.That(new StoryAreaTypeWeather().Type, Is.EqualTo(StoryAreaTypes.Weather));
        });
    }
}
