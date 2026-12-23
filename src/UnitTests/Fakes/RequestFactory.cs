using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Reflection;
using RxTelegram.Bot.Interface.BaseTypes;
using RxTelegram.Bot.Interface.BaseTypes.InputMedia;
using RxTelegram.Bot.Interface.BaseTypes.Requests.Attachments;
using RxTelegram.Bot.Interface.Validation;

namespace RxTelegram.Bot.UnitTests.Fakes;

/// <summary>
/// Builds fully populated instances of request types via reflection, so that
/// <see cref="RxTelegram.Bot.Validation.ValidationResultExtension.ValidateRequired{T}"/> is satisfied
/// and the request actually reaches the transport.
/// </summary>
/// <remarks>
/// This never skips a type silently: anything that cannot be built throws
/// <see cref="RequestFactoryException"/> naming the type, so a gap shows up as a failing test
/// rather than as quietly missing coverage.
/// </remarks>
internal static class RequestFactory
{
    private const int MaxDepth = 4;

    /// <summary>
    /// Types that cannot be built generically because they have no usable parameterless constructor.
    /// </summary>
    private static readonly Dictionary<Type, Func<object>> Factories =
        new Dictionary<Type, Func<object>>
        {
            [typeof(ChatId)] = () => (ChatId) 1L,
            [typeof(InputFile)] = () => new InputFile("file-id"),
            [typeof(Stream)] = () => new MemoryStream(new byte[] { 1, 2, 3 }),
            [typeof(MemoryStream)] = () => new MemoryStream(new byte[] { 1, 2, 3 }),
            [typeof(Uri)] = () => new Uri("https://example.org/file"),
            [typeof(DateTime)] = () => new DateTime(2025, 4, 11, 0, 0, 0, DateTimeKind.Utc),
            [typeof(TimeSpan)] = () => TimeSpan.FromMinutes(1)
        };

    /// <summary>
    /// Adjustments applied after the generic fill, for rules a "set everything" strategy cannot satisfy:
    /// mutually exclusive fields, value formats and collection sizes. Each entry names the rule it satisfies.
    /// </summary>
    private static readonly Dictionary<string, Action<object>> PostFill =
        new Dictionary<string, Action<object>>
        {
            // Either chat_id or user_id, never both.
            ["SendGift"] = request => Set(request, "ChatId", null),
            // Either inline_message_id or chat_id + message_id, never both.
            ["EditMessageText"] = request => Set(request, "InlineMessageId", null),
            ["EditMessageCaption"] = request => Set(request, "InlineMessageId", null),
            ["EditMessageMedia"] = request => Set(request, "InlineMessageId", null),
            ["EditMessageReplyMarkup"] = request => Set(request, "InlineMessageId", null),
            ["EditMessageLiveLocation"] = request => Set(request, "InlineMessageId", null),
            ["StopMessageLiveLocation"] = request => Set(request, "InlineMessageId", null),
            // Either open_period or close_date, and 2 to 10 options.
            ["SendPoll"] = request =>
                           {
                               Set(request, "CloseDate", null);
                               Set(request, "Options", new List<InputPollOption>
                                                       {
                                                           new InputPollOption { Text = "first" },
                                                           new InputPollOption { Text = "second" }
                                                       });
                           },
            // Must be a syntactically valid URL.
            ["SetWebhook"] = request => Set(request, "Url", "https://example.org/hook"),
            // Sticker set names created by bots must end with _by_<botname>.
            ["CreateNewStickerSet"] = request => Set(request, "Name", "set_by_testbot"),
            // Only photo, document, audio and video are allowed in a media group.
            ["SendMediaGroup"] = request => Set(request, "Media", new List<BaseInputMedia> { new InputMediaPhoto("file-id") })
        };

    public static object Create(Type type)
    {
        var instance = Build(type, 0);
        if (PostFill.TryGetValue(type.Name, out var adjust))
        {
            adjust(instance);
        }

        return instance;
    }

    private static void Set(object target, string propertyName, object value)
    {
        var property = target.GetType().GetProperty(propertyName);
        if (property == null || !property.CanWrite)
        {
            throw new RequestFactoryException($"{target.GetType().Name}.{propertyName} does not exist or is read only. " +
                                              "The PostFill entry is stale.");
        }

        property.SetValue(target, value);
    }

    public static T Create<T>() => (T) Create(typeof(T));

    /// <summary>
    /// All payload types used by a bot method. Deliberately not filtered to BaseValidation:
    /// a payload that does not derive from it silently skips validation and must be caught.
    /// </summary>
    public static IEnumerable<Type> RequestTypes(Type botType) =>
        botType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
               .Where(method => !method.IsSpecialName)
               .SelectMany(method => method.GetParameters())
               .Select(parameter => parameter.ParameterType)
               .Where(parameterType => parameterType != typeof(CancellationToken) &&
                                       !parameterType.IsPrimitive &&
                                       parameterType != typeof(string))
               .Distinct();

    private static object Build(Type type, int depth)
    {
        var underlying = Nullable.GetUnderlyingType(type) ?? type;

        if (Factories.TryGetValue(underlying, out var factory))
        {
            return factory();
        }

        if (underlying == typeof(string))
        {
            return "test";
        }

        if (underlying == typeof(bool))
        {
            return true;
        }

        if (underlying.IsEnum)
        {
            // Skip the zero value where possible: ValidateRequired treats a default as "not set".
            var values = Enum.GetValues(underlying);
            return values.Length > 1 ? values.GetValue(1) : values.GetValue(0);
        }

        if (underlying.IsPrimitive || underlying == typeof(decimal))
        {
            return Convert.ChangeType(1, underlying);
        }

        if (underlying.IsArray)
        {
            return BuildCollection(underlying.GetElementType(), underlying, depth);
        }

        if (underlying.IsGenericType && typeof(IEnumerable).IsAssignableFrom(underlying))
        {
            return BuildCollection(underlying.GetGenericArguments()[0], underlying, depth);
        }

        if (underlying.IsAbstract || underlying.IsInterface)
        {
            var implementation = ConcreteImplementationOf(underlying);
            if (implementation == null)
            {
                throw new RequestFactoryException($"No concrete implementation found for {underlying.FullName}.");
            }

            return Build(implementation, depth);
        }

        return BuildComplex(underlying, depth);
    }

    private static object BuildCollection(Type elementType, Type collectionType, int depth)
    {
        var list = (IList) Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType));

        // A single element is enough to prove the shape and keeps nested graphs small.
        if (depth < MaxDepth)
        {
            list.Add(Build(elementType, depth + 1));
        }

        if (!collectionType.IsArray)
        {
            return collectionType.IsAssignableFrom(list.GetType()) ? list : Activator.CreateInstance(collectionType, list);
        }

        var array = Array.CreateInstance(elementType, list.Count);
        list.CopyTo(array, 0);
        return array;
    }

    private static object BuildComplex(Type type, int depth)
    {
        var instance = Instantiate(type);
        if (depth >= MaxDepth)
        {
            return instance;
        }

        foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                     .Where(property => property.CanWrite && property.GetIndexParameters().Length == 0))
        {
            try
            {
                property.SetValue(instance, Build(property.PropertyType, depth + 1));
            }
            catch (RequestFactoryException exception)
            {
                throw new RequestFactoryException($"{type.Name}.{property.Name}: {exception.Message}");
            }
        }

        return instance;
    }

    private static object Instantiate(Type type)
    {
        var parameterless = type.GetConstructor(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance,
                                                null,
                                                Type.EmptyTypes,
                                                null);
        if (parameterless != null)
        {
            return parameterless.Invoke(null);
        }

        // Fall back to the constructor with the fewest parameters and fill them in.
        var constructor = type.GetConstructors()
                              .OrderBy(candidate => candidate.GetParameters().Length)
                              .FirstOrDefault();
        if (constructor == null)
        {
            throw new RequestFactoryException($"{type.FullName} has no accessible constructor. Add it to RequestFactory.Factories.");
        }

        var arguments = constructor.GetParameters()
                                   .Select(parameter => Build(parameter.ParameterType, MaxDepth))
                                   .ToArray();
        return constructor.Invoke(arguments);
    }

    private static Type ConcreteImplementationOf(Type baseType) =>
        baseType.Assembly.GetTypes()
                .FirstOrDefault(candidate => candidate.IsClass &&
                                             !candidate.IsAbstract &&
                                             baseType.IsAssignableFrom(candidate));
}

internal class RequestFactoryException : Exception
{
    public RequestFactoryException(string message) : base(message)
    {
    }
}
