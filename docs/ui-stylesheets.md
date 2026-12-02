# UI stylesheets

The Sass source is in `app/ui/Lms.UI/stylesheets`. Its organization follows the
relevant parts of Canvas's pinned `app/stylesheets` tree:

| LMS folder | Purpose | Canvas reference |
| --- | --- | --- |
| `base` | Shared defaults and foundation styles | [`base`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/base) |
| `components` | Reusable component styles | [`components`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/components) |
| `bundles` | Entry points that assemble styles | [`bundles`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/bundles) |

Add page-specific styles under `stylesheets/pages` as those pages are built.
This is a small original foundation with Canvas-inspired organization, not a
copy of Canvas's SCSS or a claim of visual parity. It uses Sass `@use`; the
pinned Canvas bundle uses `@import`.

Install the locked Sass dependency once from the library folder:

```powershell
cd C:\LMS\app\ui\Lms.UI
npm.cmd ci
```

Afterward, building `Lms.UI` or `WebUI` compiles
`stylesheets/bundles/common.scss` to `wwwroot/styles/bundles/common.css`.
The generated CSS is ignored by Git and should not be edited. WebUI loads it
as `_content/Lms.UI/styles/bundles/common.css`. For live development, run
`npm.cmd run watch:styles` from the library folder.

At startup, WebUI loads the existing `wwwroot/styles/themes/branding.json`
catalog and resolves `$` references through `BrandingCatalog`. The current
foundation publishes catalog color values as CSS custom properties with the
same names (for example `--main-text-color` and `--link-color`). The Sass
uses those properties; it does not keep duplicate color defaults. Each color
is validated in the browser before applying the palette; the catalog's `none`
sentinel is retained as-is. If a value is invalid
or the palette cannot be resolved, browser system colors remain available.
Changes to the JSON are picked up when the application is reloaded.

Image, percentage, and text branding values are retained in the catalog but
are not applied by this foundation. Account-specific overrides are also not
implemented yet. The temporary sign-in screen has not been redesigned as the
final UI.
