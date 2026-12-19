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
using Webbist.AideEnLigne.UI.Blazor.Configuration;
using Webbist.AideEnLigne.UI.Blazor.Hosting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;

namespace Webbist.AideEnLigne.Tests.Authentication;

[TestClass]
public class AuthenticationConfigurationTests
{
    private static readonly Dictionary<string, string> ValidSettings = new()
    {
        ["Platform:Key"] = "tel",
        ["Platform:Name"] = "Plateforme Test",
        ["Platform:BaseUrl"] = "https://ael.example",
        ["Platform:MainSiteUrl"] = "https://www.example",
        ["IdentityProvider:Authority"] = "https://login.example",
        ["IdentityProvider:ClientId"] = "aide-en-ligne-test",
        ["IdentityProvider:ClientSecret"] = "not-a-real-secret",
        ["ProductApi:EligibilityApiUrl"] = "https://www.example/api/eligibility",
        ["ProductApi:EligibilityApiKey"] = "not-a-real-key",
        ["Hosting:ForwardedHeaders:KnownNetworks:0"] = "173.245.48.0/20"
    };

    private static WebApplication Build(Dictionary<string, string> settings, string environment = "Production")
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = environment });
        builder.Configuration.Sources.Clear();
        builder.Configuration.AddInMemoryCollection(settings);
        builder.AddPlatformConfiguration();
        builder.AddHostingHardening();
        builder.AddPlatformAuthentication();
        return builder.Build();
    }

    [TestMethod]
    public void Cookies_AreHostPrefixedSecureHttpOnlyAndLax()
    {
        using var app = Build(ValidSettings);
        var cookies = app.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>();
        var oidc = app.Services.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme);

        var builders = new[]
        {
            cookies.Get(CookieAuthenticationDefaults.AuthenticationScheme).Cookie,
            cookies.Get(AuthenticationExtensions.ExternalScheme).Cookie,
            oidc.CorrelationCookie,
            oidc.NonceCookie
        };

        foreach (var cookie in builders)
        {
            StringAssert.StartsWith(cookie.Name, "__Host-ael.");
            Assert.AreEqual(CookieSecurePolicy.Always, cookie.SecurePolicy);
            Assert.IsTrue(cookie.HttpOnly);
            Assert.AreEqual(SameSiteMode.Lax, cookie.SameSite);
            Assert.AreEqual("/", cookie.Path);
            Assert.IsNull(cookie.Domain);
        }
    }

    [TestMethod]
    public void Oidc_UsesCodeFlowWithPkceAndMinimalScopes()
    {
        using var app = Build(ValidSettings);
        var oidc = app.Services.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme);

        Assert.AreEqual("https://login.example", oidc.Authority);
        Assert.AreEqual("aide-en-ligne-test", oidc.ClientId);
        Assert.AreEqual("code", oidc.ResponseType);
        Assert.AreEqual("query", oidc.ResponseMode);
        Assert.IsTrue(oidc.UsePkce);
        Assert.IsTrue(oidc.RequireHttpsMetadata);
        Assert.IsFalse(oidc.SaveTokens);
        Assert.IsFalse(oidc.GetClaimsFromUserInfoEndpoint);
        Assert.IsFalse(oidc.MapInboundClaims);
        Assert.AreEqual(AuthenticationExtensions.CallbackPath, oidc.CallbackPath.Value);
        Assert.AreEqual(AuthenticationExtensions.ExternalScheme, oidc.SignInScheme);
        CollectionAssert.AreEquivalent(new[] { "openid", "email" }, oidc.Scope.ToArray());
        Assert.IsTrue(oidc.TokenValidationParameters.ValidateIssuer);
        Assert.IsTrue(oidc.TokenValidationParameters.ValidateAudience);
    }

    [TestMethod]
    public async Task Oidc_RedirectUriComesFromPlatformBaseUrlNotFromTheRequest()
    {
        var settings = new Dictionary<string, string>(ValidSettings) { ["Platform:BaseUrl"] = "https://ael.example/" };
        using var app = Build(settings);
        var oidc = app.Services.GetRequiredService<IOptionsMonitor<OpenIdConnectOptions>>().Get(OpenIdConnectDefaults.AuthenticationScheme);
        var message = new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectMessage { RedirectUri = "http://internal-host/auth/callback" };
        var context = new RedirectContext(new DefaultHttpContext(), new Microsoft.AspNetCore.Authentication.AuthenticationScheme("oidc", null, typeof(OpenIdConnectHandler)), oidc, new Microsoft.AspNetCore.Authentication.AuthenticationProperties())
        {
            ProtocolMessage = message
        };

        await oidc.Events.RedirectToIdentityProvider(context);

        Assert.AreEqual("https://ael.example/auth/callback", message.RedirectUri);
    }

    [TestMethod]
    public void ForwardedHeaders_TrustOnlyConfiguredNetworksAndHost()
    {
        using var app = Build(ValidSettings);
        var options = app.Services.GetRequiredService<IOptions<ForwardedHeadersOptions>>().Value;

        Assert.IsNull(options.ForwardLimit);
        Assert.IsTrue(options.KnownIPNetworks.Any(n => n.ToString() == "173.245.48.0/20"));
        Assert.IsFalse(options.KnownIPNetworks.Any(n => n.BaseAddress.Equals(System.Net.IPAddress.Any)), "pas de 0.0.0.0/0");
        CollectionAssert.AreEqual(new[] { "ael.example" }, options.AllowedHosts.ToArray());
        Assert.IsTrue(options.ForwardedHeaders.HasFlag(ForwardedHeaders.XForwardedProto));
    }

    [TestMethod]
    public void Antiforgery_CookieIsHostPrefixed()
    {
        using var app = Build(ValidSettings);
        var options = app.Services.GetRequiredService<IOptions<Microsoft.AspNetCore.Antiforgery.AntiforgeryOptions>>().Value;

        Assert.AreEqual(HostingExtensions.AntiforgeryCookieName, options.Cookie.Name);
        Assert.AreEqual(CookieSecurePolicy.Always, options.Cookie.SecurePolicy);
    }

    [TestMethod]
    [DataRow("Platform:Name")]
    [DataRow("IdentityProvider:ClientSecret")]
    [DataRow("ProductApi:EligibilityApiKey")]
    [DataRow("ProductApi:EligibilityApiUrl")]
    public void Startup_FailsWhenRequiredSettingIsMissing(string key)
    {
        var settings = new Dictionary<string, string>(ValidSettings);
        settings.Remove(key);
        using var app = Build(settings);

        Assert.ThrowsExactly<OptionsValidationException>(() => ReadAllOptions(app));
    }

    private static void ReadAllOptions(WebApplication app)
    {
        // Les validateurs ValidateOnStart sont exécutés par l'hôte au démarrage ; on les déclenche ici sans le démarrer.
        _ = app.Services.GetRequiredService<IOptions<PlatformOptions>>().Value;
        _ = app.Services.GetRequiredService<IOptions<IdentityProviderOptions>>().Value;
        _ = app.Services.GetRequiredService<IOptions<ProductApiOptions>>().Value;
    }

    [TestMethod]
    public void Startup_RefusesHttpUrlsOutsideDevelopment()
    {
        var settings = new Dictionary<string, string>(ValidSettings)
        {
            ["IdentityProvider:Authority"] = "http://login.example"
        };
        using var app = Build(settings);

        Assert.ThrowsExactly<OptionsValidationException>(() => ReadAllOptions(app));
    }

    [TestMethod]
    public void Startup_AcceptsValidSettings()
    {
        using var app = Build(ValidSettings);

        ReadAllOptions(app);
    }

    [TestMethod]
    public void AppSettings_KeepRequestLogsFreeOfQueryStrings()
    {
        var config = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false).Build();

        // « Request starting » journalise l'URL complète, donc code et state d'OIDC (S-04).
        Assert.AreEqual("Warning", config["Logging:LogLevel:Microsoft.AspNetCore.Hosting.Diagnostics"]);
        Assert.AreEqual("Warning", config["Logging:LogLevel:Microsoft.AspNetCore.Authentication"]);
        Assert.AreEqual("Warning", config["Logging:LogLevel:System.Net.Http.HttpClient"]);
    }

    [TestMethod]
    public void AppSettings_ContainNoSecretsAndNoLegacyGoogleSettings()
    {
        var config = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false).Build();

        Assert.IsTrue(string.IsNullOrEmpty(config["IdentityProvider:ClientSecret"]));
        Assert.IsTrue(string.IsNullOrEmpty(config["ProductApi:EligibilityApiKey"]));
        Assert.IsFalse(config.GetSection("Google").Exists());
        Assert.IsFalse(config.GetSection("AppName").Exists());
    }
}
