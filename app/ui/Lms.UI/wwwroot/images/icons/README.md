# Instructure UI icons

These SVGs are unmodified copies from the Instructure UI icon library, commit
`898e2f6b9ab618cd8cbe80edf85218e7ad51de94`. They remain subject to the
Instructure UI MIT license in `LICENSE.md`, rather than this project's
proprietary source notice. Copyright (c) 2015 Instructure, Inc.

| Folder | Files | Upstream source |
| --- | --- | --- |
| `navigation` | `admin`, `calendar-month`, `clock`, `courses`, `dashboard`, `inbox`, `question` | [`packages/ui-icons/svg/Line`](https://github.com/instructure/instructure-ui/tree/898e2f6b9ab618cd8cbe80edf85218e7ad51de94/packages/ui-icons/svg/Line) |
| `studio` | `studio` | [`studio.svg`](https://github.com/instructure/instructure-ui/blob/898e2f6b9ab618cd8cbe80edf85218e7ad51de94/packages/ui-icons/svg/Line/studio.svg) |
| `file-access` | `file-locked`, `files-obtained-permission` | [`packages/ui-icons/svg/Line`](https://github.com/instructure/instructure-ui/tree/898e2f6b9ab618cd8cbe80edf85218e7ad51de94/packages/ui-icons/svg/Line) |

The navigation also uses [`Solid/canvas-logo.svg`](https://github.com/instructure/instructure-ui/blob/898e2f6b9ab618cd8cbe80edf85218e7ad51de94/packages/ui-icons/svg/Solid/canvas-logo.svg)
and the `Line` icons `hamburger`, `arrow-open-left`, and `arrow-open-right`
from the same commit and license.

Canvas's [navigation header](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/react/SideNav.tsx)
uses the corresponding Instructure UI navigation icon components; its help
icon is configurable. The `studio` asset is Instructure UI's icon named
`studio`, not a verified Canvas Studio application logo. The file-access
icons represent a locked file and obtained permission, respectively.
