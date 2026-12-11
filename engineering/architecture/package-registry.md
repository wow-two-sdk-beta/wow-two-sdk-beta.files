# wod-sdk-beta.files — Package registry

*Last updated: 2026-10-26*

> Every package this repo publishes, one version line per registry. Layer rules:
> wod-ws/conventions/development/repo/structure/domain-structure.md § Layers. Shape and options weighed:
> [T6](../research/files-analysis-2026-10/t6-library-shape.md).

- a package's project lands with its first code, so no empty package is ever packed; `planned` rows have no project.
- namespaces root at `WoD.Sdk.Beta.Be.Files`; code moved from core takes `Files.Images` and `Files.Documents`.

| Package | Layer | References | Heavy deps | Forms | State | Consumers |
|---|---|---|---|---|---|---|
| `WoD.Sdk.Beta.Be.Files.Abstractions` | contract | the kernel `WoD.Sdk.Beta.Be.Abstractions` only; no framework reference | none | all | brokers, file models and `FileContentSpec` for declaring file bytes | product Domain and Application projects |
| `WoD.Sdk.Beta.Be.Files.Formats` | edge | Abstractions | none | all | types, detection, mismatch check, safe names | Module, upload checks in any product, `fe-files/icons` (by its registry) |
| `WoD.Sdk.Beta.Be.Files.Module` | forms | Abstractions, Formats, core | none | 1 | uploads, store, references, URLs, audit, delivery seam, sweep | products on Form 1, `service/Files.Api` |
| `WoD.Sdk.Beta.Be.Files.Client` | forms | Abstractions, core | none | 2, 3 | every broker by key or token | products on an owner instance or the shared host |
| `WoD.Sdk.Beta.Be.Files.Server` | extension | Module, core | tusdotnet, once resumable uploads land | 1, and the service | delivery routes | Form 1 hosts, `service/Files.Api` |
| `WoD.Sdk.Beta.Be.Files.Testing` | test kit | Abstractions, `WoD.Sdk.Beta.Be.Testing` | xunit (via be Testing) | all | conformance: every broker | test projects |
| `WoD.Sdk.Beta.Be.Files.Compression` | edge | Abstractions | SharpCompress, ZstdSharp (unverified) | all | planned: streamed ZIP | Module (shares, exports), any product alone |
| `WoD.Sdk.Beta.Be.Files.Images` | edge | Abstractions | SkiaSharp | all | planned: moves from core `Media/Images` | Module (variants), products that edit images |
| `WoD.Sdk.Beta.Be.Files.Documents` | edge | Abstractions | PDFsharp, PdfPig; PDFium later | all | planned: moves from core `Media/Pdf` | Module (previews), products with PDF tools |
| `WoD.Sdk.Beta.Be.Files.Video` | extension | Abstractions, core | the FFmpeg binary | 1, and the service | planned: P2 | Module (posters, probes) through a contract port |
| `WoD.Sdk.Beta.Be.Files.Scanning` | extension | Abstractions, core | none (ClamAV over TCP) | 1, and the service | planned: P2 | Module through a contract port |
| `@wod-sdk-beta/fe-files` | fe | peers `@wod-sdk-beta/fe` `>=0.0.n <0.1.0`, `vue` | none | all | contract mirror, icons | product frontends, `apps/web` |

- `fe-files` subpaths: `/contracts` (the TypeScript mirror), `/kit` (upload kit, previews, share UI), `/icons` (the
  file icon pack, usable without a Files instance).
- core keeps `Storage/` (byte adapters, signed-URL issuers) and `Web/Compression`; Files builds on them.
