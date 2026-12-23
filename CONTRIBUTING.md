# Building, Testing & Releasing

Contributions, bug fixes, and pull requests are welcome. This guide covers the branch workflow, build and test commands, and release process for the SPT 4.1 branch of Loose Brass (`release/spt-4.1`). For gameplay docs and math details, see [README.md](README.md) and [docs/how-it-works.md](docs/how-it-works.md).

## Pull requests

Open a pull request from a branch off up-to-date `release/spt-4.1` (for SPT 4.1 fixes) or `main` (for SPT 5.0):

1. Create a short-lived branch using `feat/*`, `fix/*`, `docs/*`, `chore/*`, or `release/*`.
2. Run the build and test commands below locally before pushing.
3. Open a pull request against `release/spt-4.1` using the PR template (`Summary`, `Why`, and `Testing`).
4. Wait for the required `Build, Test & Verify Package (.NET 10)` check to pass, then squash-merge to keep history linear.

For larger balance or architecture changes, open an issue first so we can align on the approach before you write code.

## Prerequisites

- `.NET 10` SDK
- PowerShell 7 (`pwsh`) for `release.ps1`
- Optional: Git
- Optional: a local SPT `4.1.x` installation (or `SPT_Data` assets directory) to run read-only live `SPT_Data` and balance simulation tests

There is no root `.sln` file; pass target `.csproj` paths explicitly from the repository root.

## Build and test

Build the Release mod DLL and staged layout under `dist/SPT_Runtime/user/mods/LooseBrass/` (`Debug` builds stay isolated under `LooseBrass/bin/Debug/`):

```powershell
dotnet build .\LooseBrass\LooseBrass.csproj -c Release
```

Run unit, JSON Schema (including `config.schema.json` and `config.user.schema.json` parity), and synthetic simulation tests (no SPT install required; live `SPT_Data` tests report `Skipped`):

```powershell
dotnet test .\LooseBrass.Tests\LooseBrass.Tests.csproj -c Release
```

Run the full test suite including read-only live SPT `4.1.x` `SPT_Data` parity, playable-ammo discovery, and preset balance checks:

```powershell
$env:SPT_DATA_PATH = "C:\Path\To\SPT\SPT_Runtime\SPT_Data"
dotnet test .\LooseBrass.Tests\LooseBrass.Tests.csproj -c Release
```

## Packaging and version bumps

Validate the JSON Schemas (including base/user parity), version and Forge metadata, Release tests, DLL version headers, and the 7-file `SPT_Runtime/user/mods/LooseBrass/` zip layout locally without publishing:

```powershell
.\release.ps1 -PackageOnly
```

To bump the version and prepare a new SPT 4.1 GitHub Release:

1. From a `release/<X.Y.Z>` branch off `release/spt-4.1`, run `.\release.ps1 -BumpVersion <X.Y.Z>` (bare SemVer, for example `1.0.1`). This updates `LooseBrass/LooseBrass.csproj`, `LooseBrass/Core/LooseBrassConstants.cs`, `README.md`, and `.github/ISSUE_TEMPLATE/bug_report.yml`, and prepends a new `## [<X.Y.Z>]` section at the top of `CHANGELOG.md` above previous releases.
2. Replace the scaffolded placeholder comment under `## [<X.Y.Z>]` in `CHANGELOG.md` with release notes strictly for that version.
3. Run `.\release.ps1 -PackageOnly` to confirm schemas, version sync, tests, DLL metadata, and `LooseBrass-<X.Y.Z>.zip` locally.
4. Commit on a release branch, squash-merge via PR to `release/spt-4.1`, and fast-forward local `release/spt-4.1` (`git checkout release/spt-4.1 && git pull --ff-only`), then publish by triggering the **CI & Release** GitHub Actions workflow (`workflow_dispatch` on `release/spt-4.1`), running `.\release.ps1`, or pushing tag `<X.Y.Z>` from `release/spt-4.1` (`git tag <X.Y.Z> && git push origin <X.Y.Z>`). CI builds and verifies the archive once, publishes only the isolated `## [<X.Y.Z>]` notes, and appends the VirusTotal scan link automatically.
