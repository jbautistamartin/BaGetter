# Branding and environments

When you run several BaGetter servers (for example one per environment: DEV, QA, PROD),
users must always know which server they are looking at. The optional `Branding` settings
identify the server in the web UI:

- the browser tab title starts with the environment, for example `[PROD] Packages - NuGet Production`
- the navigation bar takes the environment color
- an info banner below the navigation bar shows the environment, the purpose of the repository,
  and optionally the feed URL, a contact and a link to internal documentation
- the company name and logo appear at the left of the navigation bar and in the footer
- a custom browser tab icon (favicon)

Every setting is optional. When no `Branding` setting is configured, the UI looks exactly like the default BaGetter UI.

## Settings

| Setting | Description |
|---|---|
| `Environment` | Short environment label, for example `DEV`, `QA`, `UAT`, `PROD`. Prefixes the tab title and is shown as a badge. |
| `Title` | Name of the repository, shown in the banner and the tab title. |
| `Description` | One line describing the purpose of the repository. |
| `Color` | Color of the navigation bar and banner as `#rgb` or `#rrggbb`. Invalid values are ignored. |
| `IconUrl` | Favicon URL. Use `~/` for paths relative to the application base path. |
| `ShowFeedUrl` | `true` to show the NuGet service index URL (`.../v3/index.json`) in the banner. Default `false`. |
| `CompanyName` | Company name shown at the left of the navigation bar and in the footer. |
| `CompanyTagline` | Text next to the company name. Default `Internal NuGet`; set it to an empty string to hide it. |
| `CompanyLogoUrl` | Small company logo shown next to the company name. |
| `CompanyUrl` | Link for the company name and logo, for example your intranet. Defaults to the packages page. |
| `ContactText` | Contact shown in the banner, for example `DevOps team`. |
| `ContactUrl` | Contact link, for example `mailto:devops@example.com`. |
| `DocsUrl` | Link to internal documentation, shown in the banner. |
| `DocsText` | Text of the documentation link. Default `Internal docs`. |

When `Color` is not set, the color is picked from `Environment`:

| Environment | Color |
|---|---|
| `DEV`, `DEVELOPMENT` | green `#2e7d32` |
| `QA`, `TEST`, `TESTING` | amber `#b26a00` |
| `UAT`, `STAGING`, `PREPROD` | purple `#6a1b9a` |
| `PROD`, `PRODUCTION` | red `#c62828` |
| anything else | default BaGetter color |

## Example

```json
{
  "Branding": {
    "Environment": "PROD",
    "Title": "NuGet Production",
    "Description": "Approved packages for production. Only the release pipeline publishes here.",
    "IconUrl": "~/branding/prod.ico",
    "ShowFeedUrl": true,
    "CompanyName": "Contoso",
    "CompanyLogoUrl": "~/branding/logo.png",
    "CompanyUrl": "https://intranet.contoso.com",
    "ContactText": "DevOps team",
    "ContactUrl": "mailto:devops@contoso.com",
    "DocsUrl": "https://wiki.contoso.com/nuget"
  }
}
```

Like any other BaGetter setting, branding can also be configured with environment variables,
which is convenient with Docker:

```shell
docker run \
  -e Branding__Environment=DEV \
  -e Branding__Title="NuGet Development" \
  -e Branding__CompanyName=Contoso \
  -v "$(pwd)/branding:/app/wwwroot/branding" \
  bagetter/bagetter:latest
```

A common setup puts the company settings in a shared `appsettings.json` and only the
environment settings (`Environment`, `Title`, `Description`, `Color`, `IconUrl`) on each server.

## Changing the settings without restarting

Changes to `appsettings.json` are picked up on the next page load; no restart or rebuild is needed.
Environment variables are read when the application starts, so restart the server (or container) after changing them.

## Custom icons and logos

`IconUrl` and `CompanyLogoUrl` accept an absolute URL or a path to a file served by BaGetter.
To serve your own files, put them in a `wwwroot/branding` folder next to the BaGetter application
(in Docker, mount a volume on `/app/wwwroot/branding`) and reference them as `~/branding/<file>`.

## Avoiding mistakes beyond the web UI

The web UI only helps people browsing the server. To also protect `dotnet nuget push` and `nuget.config`:

- use a different API key on each server, so a push to the wrong server is rejected
- set `IsReadOnlyMode` to `true` on servers where nobody should publish by hand
- keep `AllowPackageOverwrites` set to `false` on production servers
- give the package sources clear names in `nuget.config`, for example `Contoso-DEV` and `Contoso-PROD`
