# Canvas UI source map

The comparison baseline is Canvas commit
`1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`. This map records the upstream
sources for the global navigation and dashboard; it does not claim that the
LMS already implements them.

| Feature | Canvas source | Role |
| --- | --- | --- |
| Navigation selection | [`ui/features/navigation_header/index.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/index.tsx) | Selects the InstUI navigation or the classic navigation using the `instui_nav` feature flag. |
| Classic navigation markup | [`app/views/shared/_new_nav_header.html.erb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/views/shared/_new_nav_header.html.erb) | Defines the classic global header, links, conditions and mobile header. |
| Classic navigation behavior | [`ui/features/navigation_header/react/OldSideNav.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/react/OldSideNav.tsx) | Controls classic navigation trays and active items. |
| Classic navigation styling | [`app/stylesheets/base/_ic_app_header.scss`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/base/_ic_app_header.scss) | Styles the classic global header. |
| InstUI navigation | [`ui/features/navigation_header/react/SideNav.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/react/SideNav.tsx) | Defines the newer navigation and its trays. |
| InstUI navigation styling | [`app/stylesheets/base/_SideNav.scss`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/base/_SideNav.scss) | Styles the newer navigation. |
| Application layout | [`app/stylesheets/base/_ic_app_layout.scss`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/base/_ic_app_layout.scss) | Defines the shared content layout and responsive behavior. |
| Dashboard | [`ui/features/dashboard`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/dashboard) | Combines dashboard header, views and data. |
| Dashboard styles | [`app/stylesheets/bundles/dashboard.scss`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/bundles/dashboard.scss), [`dashboard_card.scss`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/stylesheets/bundles/dashboard_card.scss) | Defines dashboard activity and card styling. |

Canvas displays certain navigation items conditionally based on the current user,
permissions, features and configured external tools. A visual item alone does not
implement those services. Dashboard data also needs dedicated authenticated
Application, Contracts, API and Infrastructure paths in this LMS.

The navigation uses `app/ui/Lms.UI/Features/NavigationHeader`, with Sass in
`stylesheets/base/_SideNav.scss` and `_ic_app_layout.scss`. The authenticated
host layout in `app/ui/WebUI/Layouts/MainLayout.razor` renders the shared
`app/ui/WebUI/Shared/NewNavHeader.razor`, which brings together the mobile header
and side navigation. It follows the newer
InstUI navigation's order, color inputs, dimensions and account-tray structure.
Account sign-out and the dashboard link use existing behavior. Account, Admin,
Courses, History and Help open a single selected tray; the four new tray bodies
report that their services are not available yet. Calendar and Inbox link to
their Canvas-equivalent routes, which currently display unavailable pages.
The logo uses the configured branding image with a fallback when it cannot be
loaded. The avatar component supports a supplied image and falls back to initials;
the current session response does not yet provide an avatar URL. Permission-driven
visibility, course and account data, badge counts, external tools and the full
Canvas mobile interaction remain separate work.

The current account-directory slice and the remaining account views are mapped
in [`account-view-map.md`](account-view-map.md).

The dashboard starts with the header, course area and sidebar layout in
`app/ui/Lms.UI/Dashboard`, with Sass under `stylesheets/pages/dashboard` and
`stylesheets/bundles/_dashboard.scss`. The layout follows Canvas's
[`DashboardHeader.jsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/dashboard/react/DashboardHeader.jsx),
[`user_dashboard.html.erb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/views/users/user_dashboard.html.erb)
and [`dashboard_sidebar.html.erb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/views/users/dashboard_sidebar.html.erb).
Course cards, to-do and upcoming items are not connected to data yet. Dashboard
views, options, personalized cards, planner and sidebar interactions remain
separate work; the current page does not claim to be a complete Canvas dashboard.

Canvas reads the current user's `collapse_global_nav` preference in
[`SideNav.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/react/SideNav.tsx)
and updates it through its user settings API. This LMS stores the equivalent
preference in its own SQL Server `UserNavigationPreferences` table, keyed by
the authenticated user; absence means expanded. Updates require the session
and an anti-forgery token. Hover and keyboard focus show item labels when the
navigation is minimized. This implementation does not reproduce Canvas's
user-preferences storage schema.

The Sass foundation and branding catalog are documented in
[`ui-stylesheets.md`](ui-stylesheets.md).
