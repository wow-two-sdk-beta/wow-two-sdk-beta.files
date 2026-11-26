# Files brand

*Last updated: 2026-11-26*

## Fold

![Fold on light and dark surfaces at 16, 20, 24 and 32 pixels](icon-review.png)

- a page and its detached dog-ear form the Files mark for the console and browser tab.
- use a `4`-unit gap from `24` CSS px. Use `6` units in smaller slots.
- measure the gap perpendicular to each straight section.
- the diagonal section sits at `45°`.
- the visible height is `48` in a `64 × 64` viewBox. Angular joins use a `3`-unit radius.
- the three outer page curves use an `8`-unit radius.
- light surfaces use navy `#23324F` and green `#0D7350`. Dark surfaces use off-white `#F5FCF9` and mint `#67E1AB`.
- allow clear space of one quarter of the visible height around standalone placements.
- use a `16` CSS px slot or larger. The touch icon uses an opaque evergreen `#182520` carrier.
- shared geometry follows `wow-two-ws/conventions/design/identity/logo-system.md`.

## Source and exports

The editable masters are [light](icons/short-colored-light.svg) and [dark](icons/short-colored-dark.svg).
The favicons use the `6`-unit geometry. Use `rsvg-convert` 2.60.0 to rasterize the touch icon at `180 × 180`.

| Master | SHA-256 |
|---|---|
| Light | `ca3ae3b17224bb2222ca1a67e2f08e32cee3addce2ac4d1cdb4282d662a3e38a` |
| Dark | `f957db1b9b1745aa5e182c667301b27291b115fb6b2cd7eac2857ab1cebc6a28` |

```sh
web=engineering/codebase/files.frontend-services/apps/web
cp product/brand/icons/short-colored-light.svg "$web/src/presentation/console/assets/brand-mark-light.svg"
cp product/brand/icons/short-colored-dark.svg "$web/src/presentation/console/assets/brand-mark-dark.svg"
rsvg-convert -b '#182520' -w 180 -h 180 product/brand/icons/short-colored-dark.svg -o "$web/public/apple-touch-icon.png"
```
