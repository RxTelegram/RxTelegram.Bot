using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using RxTelegram.Bot.Api;
using RxTelegram.Bot.Interface.Validation;
using RxTelegram.Bot.UnitTests.Fakes;

namespace RxTelegram.Bot.UnitTests.Conformance;

/// <summary>
/// Conformance tests over the whole bot API surface. These are reflection driven on purpose:
/// they cover every method and request type at once and keep covering new ones as the
/// Telegram Bot API grows, without anybody having to remember to add a test.
/// </summary>
[TestFixture]
public class ApiSurfaceTest
{
    private const string Token = "123456:ABC-DEFG1234ghIkl-zyx57W2v1u123ew11";

    /// <summary>
    /// Methods that do not talk to the bot API endpoint named after them.
    /// Every entry needs a reason.
    /// </summary>
    private static readonly Dictionary<string, string> EndpointOverrides =
        new Dictionary<string, string>
        {
            // Singular method name, plural endpoint.
            ["GetUpdate"] = "getUpdates",
            // Overloads that target an inline message call the same endpoint as their chat counterpart.
            ["SetGameScoreInlineMessage"] = "setGameScore",
            ["StopMessageLiveLocationInlineMessage"] = "stopMessageLiveLocation"
        };

    /// <summary>
    /// Methods that download from the file endpoint instead of calling a bot API method.
    /// </summary>
    private static readonly HashSet<string> FileDownloadMethods =
        new HashSet<string> { "DownloadFileStream", "DownloadFileString", "DownloadFileByteArray" };

    private static IEnumerable<MethodInfo> BotMethods =>
        typeof(TelegramBot).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                           .Where(method => !method.IsSpecialName)
                           .Where(method => typeof(Task).IsAssignableFrom(method.ReturnType))
                           .Where(method => !FileDownloadMethods.Contains(method.Name));

    public static IEnumerable<TestCaseData> MethodCases =>
        BotMethods.Select(method => new TestCaseData(method).SetName($"{{m}}({method.Name})"));

    public static IEnumerable<TestCaseData> RequestTypeCases =>
        RequestFactory.RequestTypes(typeof(TelegramBot))
                      .Select(type => new TestCaseData(type).SetName($"{{m}}({type.Name})"));

    private static TelegramBot CreateBot(RecordingHttpMessageHandler handler) =>
        new TelegramBot(new BotInfo(Token), handler);

    /// <summary>
    /// Every method declared on ITelegramBot must be implemented on TelegramBot and vice versa.
    /// Guards against an API version being added to the class but forgotten in the interface,
    /// which leaves it invisible to anybody coding against ITelegramBot.
    /// </summary>
    [Test]
    public void EveryInterfaceMethodHasImplementationAndViceVersa()
    {
        var interfaceMethods = typeof(ITelegramBot).GetMethods()
                                                   .Where(method => !method.IsSpecialName)
                                                   .Select(Signature)
                                                   .OrderBy(signature => signature)
                                                   .ToList();
        var implementationMethods = typeof(TelegramBot)
                                    .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                                    .Where(method => !method.IsSpecialName)
                                    .Select(Signature)
                                    .OrderBy(signature => signature)
                                    .ToList();

        var missingInInterface = implementationMethods.Except(interfaceMethods).ToList();
        var missingInImplementation = interfaceMethods.Except(implementationMethods).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(missingInInterface,
                        Is.Empty,
                        "Public on TelegramBot but not declared on ITelegramBot: " + string.Join(", ", missingInInterface));
            Assert.That(missingInImplementation,
                        Is.Empty,
                        "Declared on ITelegramBot but not implemented on TelegramBot: " + string.Join(", ", missingInImplementation));
        });
    }

    /// <summary>
    /// Each method must call the endpoint named after it, following the camelCase convention.
    /// Catches typos and copy-paste mistakes in the endpoint string, which are otherwise
    /// only noticed against the live API.
    /// </summary>
    [TestCaseSource(nameof(MethodCases))]
    public async Task EveryMethodCallsTheConventionalEndpoint(MethodInfo method)
    {
        var handler = RecordingHttpMessageHandler.Ok();
        handler.ResultJson = CannedResult.For(ResultTypeOf(method));

        await Invoke(CreateBot(handler), method);

        var expected = EndpointOverrides.TryGetValue(method.Name, out var known)
                           ? known
                           : char.ToLowerInvariant(method.Name[0]) + method.Name.Substring(1);

        Assert.That(handler.Requests, Has.Count.EqualTo(1), $"{method.Name} did not issue exactly one request.");
        Assert.That(handler.LastRequest.Endpoint, Is.EqualTo(expected));
    }

    /// <summary>
    /// Every payload type must derive from BaseValidation. BaseTelegramBot.Request only validates
    /// payloads that do, so anything else reaches Telegram completely unchecked.
    /// </summary>
    [TestCaseSource(nameof(RequestTypeCases))]
    public void EveryRequestTypeIsValidated(Type requestType) =>
        Assert.That(typeof(BaseValidation).IsAssignableFrom(requestType),
                    $"{requestType.Name} is used as a request payload but does not derive from BaseValidation, " +
                    "so it bypasses validation entirely.");

    /// <summary>
    /// A request with every property populated must pass validation. Catches validation rules
    /// whose condition is inverted, which would otherwise reject valid input at runtime.
    /// </summary>
    [TestCaseSource(nameof(RequestTypeCases))]
    public void EveryFullyPopulatedRequestIsValid(Type requestType)
    {
        if (!typeof(BaseValidation).IsAssignableFrom(requestType))
        {
            // Reported by EveryRequestTypeIsValidated instead.
            return;
        }

        var request = (BaseValidation) RequestFactory.Create(requestType);

        var isValid = request.IsValid();

        Assert.That(isValid,
                    Is.True,
                    $"{requestType.Name} was rejected although every property is set: " +
                    string.Join(", ", request.Errors.Select(error => error.GetMessage)));
    }

    /// <summary>
    /// Every parameter of every bot method must be constructible by RequestFactory.
    /// Keeps the reflection driven tests above honest: a type the factory cannot build
    /// fails here instead of silently dropping out of the other test cases.
    /// </summary>
    [TestCaseSource(nameof(MethodCases))]
    public void EveryMethodParameterCanBeConstructed(MethodInfo method)
    {
        foreach (var parameter in method.GetParameters().Where(parameter => parameter.ParameterType != typeof(CancellationToken)))
        {
            Assert.DoesNotThrow(() => RequestFactory.Create(parameter.ParameterType),
                                $"{method.Name}({parameter.ParameterType.Name}) could not be constructed.");
        }
    }

    private static string Signature(MethodInfo method) =>
        $"{method.ReturnType.Name} {method.Name}({string.Join(",", method.GetParameters().Select(parameter => parameter.ParameterType.Name))})";

    private static Type ResultTypeOf(MethodInfo method) =>
        method.ReturnType.IsGenericType ? method.ReturnType.GetGenericArguments()[0] : typeof(object);

    private static async Task Invoke(TelegramBot bot, MethodInfo method)
    {
        var arguments = method.GetParameters()
                              .Select(parameter => parameter.ParameterType == typeof(CancellationToken)
                                                       ? CancellationToken.None
                                                       : RequestFactory.Create(parameter.ParameterType))
                              .ToArray();

        try
        {
            await (Task) method.Invoke(bot, arguments);
        }
        catch (TargetInvocationException exception)
        {
            throw new AssertionException($"{method.Name} threw {exception.InnerException?.GetType().Name}: " +
                                         exception.InnerException?.Message,
                                         exception.InnerException);
        }
    }
}
