# WoD.Sdk.Beta.Be.Files.Testing

The Files test kit:

- `InMemoryFiles` — an in-memory fake of every Files broker (uploads, store, references, URLs, audit) over one shared
  store, so a test host runs with no Files database, no blob store and no service. Register it with
  `services.AddFakeFiles()`.
- `FilesBrokerConformance` — the contract's suite: derive a test class, supply the brokers as two tenants reach them
  (and the clock when it is not the system's), and every rule of the contract runs against that implementation.
- `FileVariantsConformance` — the image variant suite: derive it where the instance gives the app
  `conformance-variants` the variant widths 480 and 900.
- `FilesSamples` — small byte samples with real magic bytes (PNG, JPEG, PDF) for upload tests, and `PngImage(width,
  height)`, a real image for variant tests.

```bash
dotnet add package WoD.Sdk.Beta.Be.Files.Testing --prerelease
```

## The in-memory fake

One line in a test host swaps every Files broker for the fake, whatever registered the real ones before; call it after
the host's own registrations:

```csharp
using WoD.Sdk.Beta.Be.Files.Testing.Fakes;

services.AddFakeFiles();                                  // the default tenant
services.AddFakeFiles(options => options.TenantId = "scfd"); // or name the tenant, the subject and the URL base
```

All five broker interfaces then resolve to singletons of one `InMemoryFiles`. Resolve `InMemoryFiles` itself to reach
the brokers together (`Brokers`, a `FilesBrokerSet`) or another tenant's view of the same store
(`ForTenant("other")`). Outside DI, `new InMemoryFiles()` builds a store of its own; pass a `TimeProvider` to control
the clock, and the host's `TimeProvider` is used when one is registered.

What it does, as the module does:

- upload: honours `Visibility` and `IdempotencyKey`, computes `Sha256`, and the file is `Ready` at once; the name must
  fit its bytes for the types it recognizes (png, jpg, gif, webp, svg, pdf, zip, txt, md, json, csv); anything else is
  stored as `application/octet-stream`.
- store: get, open read (whole or a byte range), list (newest first, cursor paging, filters), update, delete and
  restore; a deleted file hides until restored; a file past its expiry is gone unless a record references it.
- URLs: a public URL is `https://files.fake/m/{sha256}.{extension}`, the same for the same bytes, with a
  `t/{tenant}/` segment for any tenant but the default one; a signed URL carries `exp`, `d` and `sig` query parts.
  Nothing serves them.
- references and audit: attach (once per record), detach, list; an entry for each upload, read, change, delete and
  restore, newest first.
- tenants: a tenant sees only its own files.

What it leaves out:

- **Image variants.** An upload makes none, `FileModel.Variants` stays empty, a width never changes a URL, and
  `OpenImageAsync` opens the original for any valid preset (`s1` to `s5`). A test that needs a resized copy runs
  against the module or the service. `FileVariantsConformance` does not run against the fake.
- App policies (size limits, allowed types), orphan and deletion retention, the sweep, and serving a URL's bytes.
