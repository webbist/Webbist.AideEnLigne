using Webbist.AideEnLigne.UI.Blazor.Authentication;
using Webbist.AideEnLigne.UI.Blazor.Components;
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.HttpClients;
using Webbist.AideEnLigne.UI.Blazor.Hosting;
using Radzen;

var builder = WebApplication.CreateBuilder(args);

builder.AddPlatformConfiguration();
builder.AddHostingHardening();
builder.AddPlatformAuthentication();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddRadzenComponents();
builder.Services.AddLocalization();

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"]) });
builder.Services.AddScoped<UserHttpClient>();
builder.Services.AddScoped<QuestionHttpClient>();
builder.Services.AddScoped<AnswerHttpClient>();
builder.Services.AddScoped<FileHttpClient>();
builder.Services.AddScoped<AnswerVoteHttpClient>();
builder.Services.AddScoped<CategoryHttpClient>();
builder.Services.AddScoped<AfterLoginProcessor>();

// Pas de redirection suivie : une redirection de l'API d'éligibilité est un échec (S-42).
builder.Services.AddHttpClient<IClubEligibilityClient, ClubEligibilityHttpClient>(client => client.Timeout = ClubEligibilityHttpClient.Timeout)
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

app.Run();