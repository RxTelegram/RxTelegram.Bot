using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RxTelegram.Bot.Interface.BaseTypes.Enums;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Messages;
using RxTelegram.Bot.Utils;

namespace RxTelegram.Bot.UnitTests.JsonConverters;

[TestFixture]
public class ParseModeSerializationTest : BaseConverterTest
{
    private static IEnumerable<Type> TypesWithParseMode() =>
        typeof(ParseMode).Assembly
                         .GetTypes()
                         .Where(x => !x.IsAbstract && x.GetProperties().Any(p => p.PropertyType == typeof(ParseMode?)));

    [Test]
    public void NoNonNullableParseModeProperties()
    {
        var properties = typeof(ParseMode).Assembly
                                          .GetTypes()
                                          .SelectMany(x => x.GetProperties())
                                          .Where(x => x.PropertyType == typeof(ParseMode));

        Assert.That(properties, Is.Empty);
    }

    [TestCaseSource(nameof(TypesWithParseMode))]
    public void UnsetParseModeIsNotSerialized(Type type)
    {
        // Some types have no parameterless constructor, the property defaults are all that matters here.
        var constructor = type.GetConstructor(Type.EmptyTypes);
        var instance = constructor != null
                           ? constructor.Invoke(null)
                           : Activator.CreateInstance(type, "file_id");

        var json = JObject.FromObject(instance, JsonSerializer.Create(JsonSerializerSettings));

        Assert.That(json.Properties().Select(x => x.Name), Has.None.Contains("parse_mode"));
    }

    [TestCase(ParseMode.MarkdownV2, "MarkdownV2")]
    [TestCase(ParseMode.Markdown, "Markdown")]
    [TestCase(ParseMode.HTML, "HTML")]
    public void SetParseModeIsSerialized(ParseMode parseMode, string expected)
    {
        var request = new SendMessage { ChatId = 1L, Text = "a", ParseMode = parseMode };

        var json = JObject.Parse(JsonConvert.SerializeObject(request, JsonSerializerSettings));

        Assert.That(json.Value<string>("parse_mode"), Is.EqualTo(expected));
    }
}
