# Publishing the bean-embedded fork

The NuGet ID is `BeanEmbedded.GOZA.Dock`; the library assembly and namespaces remain `GOZA.Dock`. Do not publish to the upstream package ID or reference both packages in the same application.

## GitHub Pages

The existing `.github/workflows/docs.yml` builds DocFX and the browser demo on `master`/`main`. Select **GitHub Actions** as the Pages source in repository settings to enable deployment.

Version 3.2.0 also ships `BeanEmbedded.GOZA.Dock.Themes.Semi`. Use the same version for both packages; publish the core first.

## Validate and pack

```powershell
dotnet test GOZA.Dock.Tests.slnx -c Release
dotnet pack src/GOZA.Dock/GOZA.Dock.csproj -c Release -o artifacts/nuget
dotnet pack src/GOZA.Dock.Themes.Semi/GOZA.Dock.Themes.Semi.csproj -c Release -o artifacts/nuget
```

Check that the `.nuspec` has the fork ID, expected version, repository and commit, and that the package contains `lib/net10.0/GOZA.Dock.dll`, its XML documentation, `README.md`, `LICENSE.txt` and `GOZA.png`. A release asset can also be installed without publishing to a public feed: download the `.nupkg` to a local package source and add that source alongside nuget.org for its dependencies.

## Publish to NuGet.org

The `Publish NuGet` workflow (`.github/workflows/publish-nuget.yml`) runs for `v*` tags or manually with an exact version. Before the first publication, enable Actions on this fork, set the repository Actions **variable** `NUGET_USER` to your NuGet.org profile name, and configure a NuGet.org Trusted Publishing policy for owner `bean-embedded`, repository `GOZA.Dock`, workflow `publish-nuget.yml` (no environment). GitHub and NuGet account names need not be the same. Do not commit or paste API keys.

For each release update the project `<Version>`, release notes, install examples and versioned docs. Push the release commit and matching `v<Version>` tag. The workflow validates and packs before requesting a short-lived OIDC key. Verify listing on NuGet.org separately; a downloaded GitHub release asset is not proof of publication to NuGet.org.
