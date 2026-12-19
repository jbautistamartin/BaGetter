using BaGetter.Core;
using BaGetter.Web.Extensions;
using Xunit;

namespace BaGetter.Web.Tests.Extensions;

public class BrandingExtensionsTests
{
    [Theory]
    [InlineData(null, null, null, "Packages", "Packages - BaGetter")]
    [InlineData(null, "NuGet Production", null, "Packages", "Packages - NuGet Production")]
    [InlineData(null, null, "Contoso", "Packages", "Packages - Contoso")]
    [InlineData("PROD", "NuGet Production", "Contoso", "Packages", "[PROD] Packages - NuGet Production")]
    [InlineData(" dev ", null, null, "Upload package", "[dev] Upload package - BaGetter")]
    [InlineData("QA", null, null, null, "[QA] BaGetter")]
    public void GetPageTitle(string environment, string title, string company, string page, string expected)
    {
        var branding = new BrandingOptions { Environment = environment, Title = title, CompanyName = company };

        Assert.Equal(expected, branding.GetPageTitle(page));
    }

    [Fact]
    public void GetPageTitle_WithoutOptions_KeepsDefaultTitle()
    {
        Assert.Equal("Packages - BaGetter", ((BrandingOptions)null).GetPageTitle("Packages"));
    }

    [Theory]
    [InlineData(null, null, null)]
    [InlineData("Local", null, null)]
    [InlineData("DEV", null, "#2e7d32")]
    [InlineData("development", null, "#2e7d32")]
    [InlineData("QA", null, "#b26a00")]
    [InlineData("Test", null, "#b26a00")]
    [InlineData("UAT", null, "#6a1b9a")]
    [InlineData("staging", null, "#6a1b9a")]
    [InlineData("PROD", null, "#c62828")]
    [InlineData("Production", null, "#c62828")]
    [InlineData("PROD", "#123456", "#123456")]
    [InlineData(null, "#abc", "#abc")]
    [InlineData("PROD", "red; } body { display: none", null)]
    [InlineData(null, "#12345", null)]
    public void GetColor(string environment, string color, string expected)
    {
        var branding = new BrandingOptions { Environment = environment, Color = color };

        Assert.Equal(expected, branding.GetColor());
    }

    [Fact]
    public void EmptyOptions_RenderNothing()
    {
        var branding = new BrandingOptions();

        Assert.False(branding.HasBanner());
        Assert.False(branding.HasCompany());
        Assert.Null(branding.GetColor());
    }

    [Fact]
    public void ShowFeedUrl_ShowsBanner()
    {
        Assert.True(new BrandingOptions { ShowFeedUrl = true }.HasBanner());
    }

    [Fact]
    public void CompanyTagline_DefaultsToInternalNuGet_AndCanBeHiddenWithEmptyValue()
    {
        Assert.Equal("Internal NuGet", new BrandingOptions().GetCompanyTagline());
        Assert.Equal("Repositorio privado", new BrandingOptions { CompanyTagline = "Repositorio privado" }.GetCompanyTagline());
        Assert.Equal("", new BrandingOptions { CompanyTagline = "" }.GetCompanyTagline());
    }

    [Fact]
    public void DocsText_DefaultsToInternalDocs()
    {
        Assert.Equal("Internal docs", new BrandingOptions().GetDocsText());
        Assert.Equal("Guía interna", new BrandingOptions { DocsText = "Guía interna" }.GetDocsText());
    }
}
