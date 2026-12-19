using System;
using System.Text.RegularExpressions;
using BaGetter.Core;
using Microsoft.AspNetCore.Mvc;

namespace BaGetter.Web.Extensions;

/// <summary>
/// Helpers used by the web UI to render the optional <see cref="BrandingOptions"/>.
/// </summary>
public static partial class BrandingExtensions
{
    public const string DefaultProductName = "BaGetter";
    public const string DefaultCompanyTagline = "Internal NuGet";
    public const string DefaultDocsText = "Internal docs";

    /// <summary>
    /// Builds the browser tab title: "[ENV] Page - Title".
    /// Falls back to the company name and then to "BaGetter" when no title is configured.
    /// </summary>
    public static string GetPageTitle(this BrandingOptions branding, string pageTitle)
    {
        var siteName = FirstNonEmpty(branding?.Title, branding?.CompanyName) ?? DefaultProductName;
        var title = string.IsNullOrWhiteSpace(pageTitle) ? siteName : $"{pageTitle} - {siteName}";

        return HasValue(branding?.Environment)
            ? $"[{branding.Environment.Trim()}] {title}"
            : title;
    }

    /// <summary>
    /// The color of the navigation bar and banner, or null to keep the default color.
    /// Invalid colors are ignored so a configuration mistake never breaks the UI.
    /// </summary>
    public static string GetColor(this BrandingOptions branding)
    {
        if (branding == null)
        {
            return null;
        }

        if (HasValue(branding.Color))
        {
            var color = branding.Color.Trim();
            return HexColorRegex().IsMatch(color) ? color : null;
        }

        return branding.Environment?.Trim().ToUpperInvariant() switch
        {
            "DEV" or "DEVELOPMENT" => "#2e7d32",
            "QA" or "TEST" or "TESTING" => "#b26a00",
            "UAT" or "STAGING" or "PREPROD" => "#6a1b9a",
            "PROD" or "PRODUCTION" => "#c62828",
            _ => null,
        };
    }

    /// <summary>
    /// Whether the info banner below the navigation bar has anything to show.
    /// </summary>
    public static bool HasBanner(this BrandingOptions branding)
    {
        return branding != null && (
            HasValue(branding.Environment) ||
            HasValue(branding.Title) ||
            HasValue(branding.Description) ||
            HasValue(branding.ContactText) ||
            HasValue(branding.ContactUrl) ||
            HasValue(branding.DocsUrl) ||
            branding.ShowFeedUrl);
    }

    /// <summary>
    /// Whether the company brand is shown in the navigation bar and footer.
    /// </summary>
    public static bool HasCompany(this BrandingOptions branding)
    {
        return branding != null && (HasValue(branding.CompanyName) || HasValue(branding.CompanyLogoUrl));
    }

    public static string GetCompanyTagline(this BrandingOptions branding)
        => branding?.CompanyTagline ?? DefaultCompanyTagline;

    public static string GetDocsText(this BrandingOptions branding)
        => FirstNonEmpty(branding?.DocsText) ?? DefaultDocsText;

    /// <summary>
    /// Resolves a configured URL. "~/" paths are resolved against the application base path,
    /// other values are returned unchanged. Returns <paramref name="fallback"/> when the value is empty.
    /// </summary>
    public static string ResolveBrandingUrl(this IUrlHelper url, string value, string fallback = null)
    {
        if (!HasValue(value))
        {
            return fallback == null ? null : url.Content(fallback);
        }

        value = value.Trim();
        return value.StartsWith("~/", StringComparison.Ordinal) ? url.Content(value) : value;
    }

    public static bool HasValue(string value) => !string.IsNullOrWhiteSpace(value);

    private static string FirstNonEmpty(params string[] values)
    {
        foreach (var value in values)
        {
            if (HasValue(value))
            {
                return value.Trim();
            }
        }

        return null;
    }

    [GeneratedRegex("^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$")]
    private static partial Regex HexColorRegex();
}
