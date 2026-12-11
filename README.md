# wod-sdk-beta.files

Files for every product — store, upload, transform, compress, share and serve them — as a .NET package family, an npm package and a service image, under one contract.

> **Pre-release.** Scaffolded 2026-10-26; nothing is published yet. Plan: `engineering/planning/version-track/v0.1/`.

## Artifacts

| Artifact | Registry | Line · tag | Install |
|---|---|---|---|
| `WoD.Sdk.Beta.Be.Files.Abstractions` — the contract | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Abstractions --prerelease` |
| `WoD.Sdk.Beta.Be.Files.Formats` — file-type registry, sniffing, safe names | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Formats --prerelease` |
| `WoD.Sdk.Beta.Be.Files.Module` — Form 1, in process | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Module --prerelease` |
| `WoD.Sdk.Beta.Be.Files.Client` — Forms 2 and 3, over HTTP | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Client --prerelease` |
| `WoD.Sdk.Beta.Be.Files.Server` — delivery and share routes, tenancy | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Server --prerelease` |
| `WoD.Sdk.Beta.Be.Files.Testing` — fake and conformance suite | GitHub Packages | `10.y.z-beta` · `be-v*` | `dotnet add package WoD.Sdk.Beta.Be.Files.Testing --prerelease` |
| `@wod-sdk-beta/fe-files` — contract mirror, upload kit, share UI, `/icons` | GitHub Packages (npm) | `0.0.z` · `fe-v*` | `pnpm add @wod-sdk-beta/fe-files` |
| `fss` service image — roles `api`, `worker`, `delivery`; `Single` or `Shared` tenancy | GHCR | `X.Y.Z` · `v*` | `ghcr.io/wod-sdk-beta/wod-sdk-beta.files/fss`, deployed by Wheelhouse |

Planned, each with its first code: `Files.Compression`, `Files.Images` and `Files.Documents` (moved from core
`Media/`), `Files.Video`, `Files.Scanning` — `engineering/architecture/package-registry.md`.

A product pins the family with one `FilesSdkVersion` property beside `BackendSdkVersion`. Both feeds need a `read:packages`
token to read: map `@wod-sdk-beta:registry=https://npm.pkg.github.com` in `.npmrc` and the `wod-sdk-beta` source
(`https://nuget.pkg.github.com/wod-sdk-beta/index.json`) in `NuGet.config`, as this repository does. The NuGet family
is mirrored to nuget.org.

## Forms

```csharp
// Form 1 — in process, over the product's own database (it applies the module's migrations)
services.AddFiles().Configure(options => options.ConnectionString = "...");

// Forms 2 and 3 — over the running Files service; the product's code does not change
services.AddFilesClient(options => options.BaseAddress = new Uri("https://files.example.com/"));
```

## Layout

```
product/                 ← the capability: spec, state, features, flows, brand (no code)
engineering/             ← the how: architecture (contract, package registry), planning, deployment, scripts
└── codebase/
    ├── files.backend-services/    ← packages/ (the NuGet family) · service/Files.Api · tests/
    └── files.frontend-services/   ← packages/fe-files (npm) · apps/web (hosted pages + console)
```

## Run it (dev)

```bash
# Service (the https launch profile sets LOCAL_SETTINGS=true, so an optional appsettings.Local.json applies)
cd engineering/codebase/files.backend-services && dotnet run --project service/Files.Api --launch-profile https

# Pages and console, proxied to the service
cd engineering/codebase/files.frontend-services && pnpm install --frozen-lockfile && pnpm dev
```

## Test it

```bash
# Backend: unit, integration, E2E, conformance and migration tiers on SQLite, plus a PostgreSQL lane when Docker is
# reachable (FILES_TESTS_POSTGRES=off skips it); the build also builds the frontend workspace, so Node and pnpm are required
cd engineering/codebase/files.backend-services && dotnet test FSS.BackendServices.slnx

# Frontend: lint, tests (builds fe-files first), production build, packed-consumer check
cd engineering/codebase/files.frontend-services && pnpm lint && pnpm test && pnpm build && pnpm check:package

# Release scripts: the tag version logic
bash engineering/scripts/test-next-version.sh
```

## Pointers

- Capability spec: `product/product.md` · state and decisions: `product/context.md`
- Contract: `engineering/architecture/contract.md` · packages: `engineering/architecture/package-registry.md`
- Releases: `engineering/scripts/scripts.md` · deployment: `engineering/deployment/deployment.md`
- Plan: `engineering/planning/backlog.md` · active version: newest `engineering/planning/version-track/v{X.Y}/`
- Conventions: `wod-ws/conventions/development/repo/structure/domain-structure.md`
