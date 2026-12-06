# Contributing

This guide covers developing, testing, and releasing borderize. For how to use the tool, see [README.md](README.md).

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download). [`global.json`](global.json) pins the SDK band and rolls forward to newer feature releases.
- Docker (optional), to run the same build and tests as CI.

## Building from source

```sh
git clone https://github.com/lrv1668-gif/Borderize.git
cd Borderize

# Run without installing
dotnet run -- ./photo.jpg --style polaroid

# Or install your build as the global `borderize` tool
./install-local.sh
```

`install-local.sh` packs a Release build, uninstalls any copy of the tool that's already installed, and installs the package it just built. Run it again after each code change to update the installed tool. It works for both the first install and later reinstalls.

> **Why use a script instead of plain `dotnet tool` commands?**
>
> - **It reinstalls instead of running `dotnet tool update`.** `update` compares version numbers. The local build always has the version in `Borderize.csproj` (`<Version>`), so after the first install `update` reports the tool as already up to date and never installs your new build.
> - **It pins `--version` on install.** `dotnet tool install --add-source ./nupkg` adds a package source; it doesn't replace nuget.org. Borderize is published there at a higher version than the local `<Version>`, so without `--version` the install picks the published package instead of your build. The script reads `<Version>` from the csproj and pins it.

## Project layout

| Path | Contents |
|---|---|
| `Program.cs` | One-line entry point that calls `Cli.RunAsync(args)` |
| `Cli/` | Command definition and option parsing (System.CommandLine) |
| `Processing/` | Input resolution (files, folders, globs) and image processing (SkiaSharp) |
| `Models/` | `BorderOptions` and `BorderStyle` |
| `Borderize.Tests/` | xUnit v3 tests, one file per component, plus end-to-end `CliTests` |

Build settings shared by both projects live in `Directory.Build.props`. NuGet package versions are managed centrally in `Directory.Packages.props`.

## Code style

The build runs the .NET analyzers (`latest-recommended`) and the `.editorconfig` code-style rules, and it treats warnings as errors. If your IDE shows an analyzer warning, the build and CI will fail on it.

## Testing

Run the test suite locally:

```sh
dotnet test
```

Tests run on Microsoft.Testing.Platform (set in `global.json`), so `dotnet test` takes its arguments, such as `--output Detailed`, rather than VSTest's.

To build and test inside Docker instead, which is exactly what CI runs:

```sh
# Build and run the test suite (a failing test fails the build)
docker build --target test .

# Compile only, without running tests
docker build --target build .
```

CI runs `docker build --target test` on every push and pull request (see `.github/workflows/ci.yml`).

## Pull requests

- Add or update tests for any change in behavior.
- If you add or change a CLI option, update the Options table in `README.md`.
- Make sure `dotnet test` passes with no build warnings.
- Dependabot opens weekly pull requests for NuGet packages, GitHub Actions, and the Docker base image.

## Releasing

Releases are published to nuget.org automatically using [NuGet Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) (OIDC), so no long-lived API key is stored in the repo.

### One-time setup

1. On nuget.org, open your username menu and select **Trusted Publishing**. Add a policy for this repo: Repository Owner `lrv1668-gif`, Repository `Borderize`, Workflow File `publish.yml`, and **Environment** `production`. The Environment must match the `environment:` value in `publish.yml`. If they differ, the OIDC token exchange fails with `Environment mismatch`.
2. In the repo's **Settings → Secrets and variables → Actions**, add a secret named `NUGET_USER`, set to your nuget.org **profile name** (not your email).

> **Note:** For a new private repo, the trusted publishing policy is provisional for 7 days, until the first successful publish locks it to the repo and owner IDs. See the [NuGet docs](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing#policies-pending-full-activation).

### Cutting a release

1. Make sure CI passes on `main`.
2. Pick the next version using [semantic versioning](https://semver.org/). Raising the required .NET version is a breaking change for anyone who installs the tool, so it gets a major version bump.
3. Publish a [GitHub Release](https://github.com/lrv1668-gif/Borderize/releases) from `main` with a tag in the form `vX.Y.Z` (e.g. `v2.1.0`), and list the user-facing changes in the release notes.

Publishing the release starts `.github/workflows/publish.yml`, which:

1. Takes the package version from the tag, dropping the leading `v`.
2. Runs the test suite in Docker. If a test fails, nothing is published.
3. Exchanges the GitHub OIDC token for a short-lived NuGet API key (`NuGet/login`).
4. Packs and pushes `Borderize X.Y.Z` to nuget.org.

The release tag sets the published version. **Don't edit `<Version>` in `Borderize.csproj` for a release.** It's only the fallback for local builds, and `install-local.sh` relies on it.

Prerelease tags like `v2.1.0-rc1` are supported. To install one, run `dotnet tool install --global Borderize --prerelease`.

nuget.org doesn't let you delete a published version, only unlist it. Check the tag before you publish the release.
