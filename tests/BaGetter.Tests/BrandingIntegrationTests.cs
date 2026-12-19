using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace BaGetter.Tests;

public class BrandingIntegrationTests
{
    private readonly ITestOutputHelper _output;

    public BrandingIntegrationTests(ITestOutputHelper output)
    {
        _output = output;
    }

    [Fact]
    public async Task WithoutBranding_PageLooksLikeDefaultBaGetter()
    {
        using var app = new BaGetterApplication(_output);
        using var client = app.CreateClient();

        var html = await GetHtmlAsync(client, "/");

        Assert.Contains("<title>Packages - BaGetter</title>", html);
        Assert.Contains("favicon.ico", html);
        Assert.DoesNotContain("branding.css", html);
        Assert.DoesNotContain("branding-banner", html);
        Assert.DoesNotContain("branding-company", html);
        Assert.DoesNotContain("branding-footer", html);
        Assert.DoesNotContain("--branding-color", html);
    }

    [Fact]
    public async Task WithBranding_ShowsEnvironmentCompanyAndPurpose()
    {
        using var app = new BaGetterApplication(_output, null, dict =>
        {
            dict.Add("Branding:Environment", "PROD");
            dict.Add("Branding:Title", "NuGet Production");
            dict.Add("Branding:Description", "Approved packages only");
            dict.Add("Branding:IconUrl", "https://example.com/prod.ico");
            dict.Add("Branding:ShowFeedUrl", "true");
            dict.Add("Branding:CompanyName", "Contoso");
            dict.Add("Branding:CompanyTagline", "Private feed");
            dict.Add("Branding:ContactText", "DevOps team");
            dict.Add("Branding:ContactUrl", "mailto:devops@example.com");
            dict.Add("Branding:DocsUrl", "https://wiki.example.com/nuget");
        });
        using var client = app.CreateClient();

        var html = await GetHtmlAsync(client, "/");

        Assert.Contains("<title>[PROD] Packages - NuGet Production</title>", html);
        Assert.Contains("href=\"https://example.com/prod.ico\"", html);
        Assert.Contains("branding.css", html);
        Assert.Contains("--branding-color: #c62828;", html);
        Assert.Contains("<span class=\"branding-environment\">PROD</span>", html);
        Assert.Contains("NuGet Production", html);
        Assert.Contains("Approved packages only", html);
        Assert.Contains("/v3/index.json</code>", html);
        Assert.Contains("<span class=\"branding-company-name\">Contoso</span>", html);
        Assert.Contains("Private feed", html);
        Assert.Contains("href=\"mailto:devops@example.com\"", html);
        Assert.Contains("href=\"https://wiki.example.com/nuget\"", html);
        Assert.Contains("Internal docs", html);
        Assert.Contains("Internal repository of Contoso", html);
    }

    [Fact]
    public async Task WithBranding_EncodesConfiguredText()
    {
        using var app = new BaGetterApplication(_output, null, dict =>
        {
            dict.Add("Branding:Title", "<script>alert(1)</script>");
            dict.Add("Branding:Color", "red; } body { display: none");
        });
        using var client = app.CreateClient();

        var html = await GetHtmlAsync(client, "/");

        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.DoesNotContain("display: none", html);
    }

    private static async Task<string> GetHtmlAsync(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return await response.Content.ReadAsStringAsync();
    }
}
