using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace RxTelegram.Bot.UnitTests.Fakes;

/// <summary>
/// Captures every outgoing request and answers it with a canned Telegram API response,
/// so bot methods can be exercised without network access.
/// </summary>
internal class RecordingHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _responseBody;

    private RecordingHttpMessageHandler(HttpStatusCode statusCode, string responseBody)
    {
        _statusCode = statusCode;
        _responseBody = responseBody;
    }

    public List<RecordedRequest> Requests { get; } = new List<RecordedRequest>();

    public RecordedRequest LastRequest => Requests.LastOrDefault();

    /// <summary>
    /// The JSON written into the "result" field of the next response. Set this to something that
    /// matches the return type of the method under test, see <see cref="CannedResult.For"/>.
    /// </summary>
    public string ResultJson { get; set; } = "{}";

    /// <summary>
    /// Answers every request with {"ok":true,"result":&lt;ResultJson&gt;}.
    /// </summary>
    public static RecordingHttpMessageHandler Ok() => new RecordingHttpMessageHandler(HttpStatusCode.OK, null);

    /// <summary>
    /// Answers every request with an API level error, so error mapping can be tested.
    /// </summary>
    public static RecordingHttpMessageHandler ApiError(HttpStatusCode statusCode, string description) =>
        new RecordingHttpMessageHandler(statusCode, "{\"ok\":false,\"description\":\"" + description + "\"}");

    /// <summary>
    /// Answers every request with a body that is not a valid API response.
    /// </summary>
    public static RecordingHttpMessageHandler RawBody(HttpStatusCode statusCode, string body) =>
        new RecordingHttpMessageHandler(statusCode, body);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // The content is read here because it may be disposed once SendAsync returns.
        Requests.Add(await RecordedRequest.Capture(request));

        var body = _responseBody ?? "{\"ok\":true,\"result\":" + ResultJson + "}";
        return new HttpResponseMessage(_statusCode) { Content = new StringContent(body) };
    }
}

internal class RecordedRequest
{
    public HttpMethod Method { get; private set; }

    /// <summary>Endpoint the request was sent to, without the bot token prefix.</summary>
    public string Endpoint { get; private set; }

    public string Body { get; private set; }

    public bool IsMultipart { get; private set; }

    /// <summary>Form field name for each multipart part, in order.</summary>
    public List<string> MultipartFieldNames { get; } = new List<string>();

    /// <summary>File name for each multipart part that carries one.</summary>
    public List<string> MultipartFileNames { get; } = new List<string>();

    public static async Task<RecordedRequest> Capture(HttpRequestMessage request)
    {
        var recorded = new RecordedRequest
                       {
                           Method = request.Method,
                           Endpoint = request.RequestUri?.Segments.LastOrDefault() ?? string.Empty
                       };

        switch (request.Content)
        {
            case null:
                return recorded;
            case MultipartFormDataContent multipart:
                recorded.IsMultipart = true;
                foreach (var part in multipart)
                {
                    var disposition = part.Headers.ContentDisposition;
                    recorded.MultipartFieldNames.Add(Unquote(disposition?.Name));
                    if (disposition?.FileName != null)
                    {
                        recorded.MultipartFileNames.Add(Unquote(disposition.FileName));
                    }
                }

                recorded.Body = await multipart.ReadAsStringAsync();
                return recorded;
            default:
                recorded.Body = await request.Content.ReadAsStringAsync();
                return recorded;
        }
    }

    private static string Unquote(string value) => value?.Trim('"');

    public override string ToString() => $"{Method} {Endpoint}";
}

/// <summary>
/// Produces a "result" payload that deserializes into a given return type.
/// </summary>
internal static class CannedResult
{
    public static string For(Type returnType)
    {
        var type = Nullable.GetUnderlyingType(returnType) ?? returnType;

        if (type == typeof(bool))
        {
            return "true";
        }

        if (type == typeof(string))
        {
            return "\"canned\"";
        }

        if (type.IsEnum || type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(double))
        {
            return "1";
        }

        if (type.IsArray || (type.IsGenericType && typeof(System.Collections.IEnumerable).IsAssignableFrom(type)))
        {
            return "[]";
        }

        return "{}";
    }
}
