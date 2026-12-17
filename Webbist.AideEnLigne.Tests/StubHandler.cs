using System.Net;
using System.Net.Http.Json;

namespace Webbist.AideEnLigne.Tests;

/// <summary>
/// Gestionnaire HTTP de test : répond avec une fabrique de réponses et mémorise les requêtes reçues.
/// </summary>
internal sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    public static StubHandler Status(HttpStatusCode status) => new(_ => new HttpResponseMessage(status));

    public static StubHandler Json(HttpStatusCode status, object body) =>
        new(_ => new HttpResponseMessage(status) { Content = JsonContent.Create(body) });

    public static StubHandler Throw(Exception exception) => new(_ => throw exception);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        return Task.FromResult(respond(request));
    }
}
