// Copyright (C) 2025 Webbist
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; version 2 of the License.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, see <https://www.gnu.org/licenses/old-licenses/gpl-2.0.html>.

using Webbist.AideEnLigne.UI.Blazor.Authentication;
using Webbist.AideEnLigne.UI.Blazor.Components;
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Webbist.AideEnLigne.UI.Blazor.Hosting;
using Radzen;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.AddPlatformConfiguration();
builder.AddHostingHardening();
builder.AddPlatformAuthentication();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddRadzenComponents();
builder.Services.AddLocalization();

builder.Services.AddOptions<ApiOptions>()
    .BindConfiguration(ApiOptions.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddHttpContextAccessor();

// Un seul gestionnaire de connexions pour tous les circuits ; le HttpClient (et son ApiAuthHandler) reste propre à chaque circuit.
var apiConnections = new SocketsHttpHandler { PooledConnectionLifetime = TimeSpan.FromMinutes(5) };
builder.Services.AddScoped(sp =>
{
    var options = sp.GetRequiredService<IOptions<ApiOptions>>().Value;
    var handler = new ApiAuthHandler(
        sp.GetRequiredService<IOptions<ApiOptions>>(),
        sp.GetRequiredService<AuthenticationStateProvider>(),
        sp.GetRequiredService<IHttpContextAccessor>())
    {
        InnerHandler = apiConnections
    };
    var client = new HttpClient(handler, disposeHandler: false) { BaseAddress = new Uri(options.BaseUrl) };
    // Cloudflare (Browser Integrity Check) peut répondre 403 aux clients sans User-Agent.
    client.DefaultRequestHeaders.UserAgent.ParseAdd("Webbist-AideEnLigne/1.0");
    return client;
});
builder.Services.AddScoped<UserHttpClient>();
builder.Services.AddScoped<QuestionHttpClient>();
builder.Services.AddScoped<AnswerHttpClient>();
builder.Services.AddScoped<FileHttpClient>();
builder.Services.AddScoped<AnswerVoteHttpClient>();
builder.Services.AddScoped<CategoryHttpClient>();
builder.Services.AddScoped<AfterLoginProcessor>();

// Pas de redirection suivie : une redirection de l'API d'éligibilité est un échec (S-42).
// User-Agent explicite : Cloudflare (Browser Integrity Check) peut bloquer les clients sans User-Agent.
builder.Services.AddHttpClient<IClubEligibilityClient, ClubEligibilityHttpClient>(client =>
    {
        client.Timeout = ClubEligibilityHttpClient.Timeout;
        client.DefaultRequestHeaders.UserAgent.ParseAdd("Webbist-AideEnLigne/1.0");
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
builder.Services.AddServerSideBlazor()
    .AddHubOptions(options =>
    {
        options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    });

var app = builder.Build();

app.UseHostingHardening();

string[] supportedCultures = ["fr", "en", "es"];
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures("fr-CA", "en-US", "es-US")
    .AddSupportedUICultures(supportedCultures);

app.UseRequestLocalization(localizationOptions);

app.UseAuthentication();
app.UseAuthorization();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapAttachmentDownload();

app.Run();