namespace BaGetter.Core;

/// <summary>
/// Optional settings that identify this BaGetter instance in the web UI:
/// which company owns it, which environment it serves and what it is for.
/// When nothing is configured, the web UI looks exactly like the default BaGetter UI.
/// </summary>
public class BrandingOptions
{
    /// <summary>
    /// Short environment label, for example DEV, QA, UAT or PROD.
    /// Shown as a prefix of the browser tab title and as a badge in the info banner.
    /// </summary>
    public string Environment { get; set; }

    /// <summary>
    /// Name of this repository, for example "NuGet Production".
    /// Shown in the info banner and in the browser tab title.
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// One line describing the purpose of this repository.
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// Color of the navigation bar and info banner, as a hex value (#rgb or #rrggbb).
    /// When empty, a preset color is picked from <see cref="Environment"/>:
    /// DEV green, QA/TEST amber, UAT/STAGING purple, PROD red; any other environment keeps the default color.
    /// </summary>
    public string Color { get; set; }

    /// <summary>
    /// URL of the browser tab icon (favicon). Use "~/" for paths relative to the application base path.
    /// </summary>
    public string IconUrl { get; set; }

    /// <summary>
    /// Whether the info banner shows the URL of the NuGet service index (v3/index.json).
    /// </summary>
    public bool ShowFeedUrl { get; set; }

    /// <summary>
    /// Name of the company that owns this repository. Shown at the left of the navigation bar and in the footer.
    /// </summary>
    public string CompanyName { get; set; }

    /// <summary>
    /// Text shown next to the company name in the navigation bar. Defaults to "Internal NuGet".
    /// </summary>
    public string CompanyTagline { get; set; }

    /// <summary>
    /// URL of a small company logo shown next to the company name.
    /// </summary>
    public string CompanyLogoUrl { get; set; }

    /// <summary>
    /// Optional link for the company name and logo, for example the company intranet.
    /// </summary>
    public string CompanyUrl { get; set; }

    /// <summary>
    /// Contact text shown in the info banner, for example "DevOps team".
    /// </summary>
    public string ContactText { get; set; }

    /// <summary>
    /// Optional contact link, for example "mailto:devops@example.com" or a chat channel URL.
    /// </summary>
    public string ContactUrl { get; set; }

    /// <summary>
    /// URL of internal documentation (how to publish, rules, etc.), linked from the info banner.
    /// </summary>
    public string DocsUrl { get; set; }

    /// <summary>
    /// Text of the internal documentation link. Defaults to "Internal docs".
    /// </summary>
    public string DocsText { get; set; }
}
