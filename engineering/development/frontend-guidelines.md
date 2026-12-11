# wod-sdk-beta.files — Frontend Development Guidelines

Defer to `wod-ws/conventions/development/frontend/`.

## Workspace

- Frontend root: `engineering/codebase/files.frontend-services/`; Node `24.11.0` from `.nvmrc`, `pnpm@10.33.2`.
- `packages/fe-files` is `@wod-sdk-beta/fe-files`, published to GitHub Packages: `./contracts` (the TypeScript mirror of the be
  contract) and `./icons` (`FileIcon`, `fileTypeOf`, the type table generated from the be registry). It peers
  `@wod-sdk-beta/fe` at `>=0.0.n <0.1.0`, `n` the pinned version; `check:package` enforces it.
- `apps/web` is `@files/web`, private: the console (`/`) and the icon page (`/icons`); share and request pages join it. It takes `fe-files` by
  `workspace:*`, through its `exports` only — the way a product would; the package never imports `apps/`.
- App source uses `bootstrap`, `presentation`, `application`, `domain`, and `integration` layers.
- Routes live in `src/bootstrap/router/Routes.ts` on the fe sdk router (`createAppRouter`, `lazyPage`); a new hosted
  page is one route there, its path a constant in `fe-files/contracts`, its props decoded from the route.
- The kit's UI is form-agnostic: it calls the consumer's origin (Form 1) or the service's (`baseUrl`), never both.

## Commands

Run from the frontend root; `dev`, `typecheck` and `test` build `fe-files` first, since `apps/web` reads its `dist/`.

```sh
pnpm install --frozen-lockfile
pnpm dev            # https on 8394, /api proxied to the service's https profile on 8392
pnpm lint && pnpm test && pnpm build && pnpm check:package
```

`pnpm dev:http` or `VITE_HTTPS=false pnpm dev` skips local certificate setup; `VITE_API_TARGET` picks another backend.

## Delivery

`pnpm build` builds `fe-files`, then `apps/web/dist/`; `pnpm deploy` copies it into the service's `wwwroot/`, and a
backend build runs it too (`BuildSpa`). `publish-packages.yml` publishes `fe-files` alone, at the version its
`fe-v*` tags and GitHub Packages give. The workspace's `.npmrc` reads `@wod-sdk-beta/*` from GitHub Packages with
`WOD_PACKAGES_TOKEN`: export it before `pnpm install` (CLAUDE.md).
