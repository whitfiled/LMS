# Canvas account views and LMS implementation

The reference is Canvas commit `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`,
which was the `master` branch head when inspected on 2026-12-02. The source
directory is [`app/views/accounts`](https://github.com/instructure/canvas-lms/tree/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/views/accounts).

| Canvas files | LMS status |
| --- | --- |
| `index.html.erb` | `WebUI/Pages/Accounts/Index.razor` lists the current user's directly administered accounts. Canvas mounts [`AccountList.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/account_manage/react/AccountList.tsx) separately. The table follows its columns, but counts and settings are unavailable until their permission-checked services exist. |
| `settings.html.erb`, `_additional_settings.html.erb`, `_additional_settings_right_side.html.erb` | Not implemented. Account settings require resource-specific permission checks and settings data. |
| `_account_user.html.erb` | Not implemented. Administrator management and role permissions are not available. |
| `_course.html.erb` | `WebUI/Pages/Accounts/Show.razor` has a read-only listing of courses directly owned by the selected account. Course links, search, filters, subaccount courses and Canvas's complete row details remain unimplemented. |
| `admin_tools.html.erb`, `avatars.html.erb`, `confirm_delete_user.html.erb`, `eportfolio_moderation.html.erb` | Not implemented. |
| `reports_tab.html.erb`, `statistics.html.erb` | Not implemented. Report and statistics data and permissions are not available. |
| `sis_import.html.erb`, `_sis_batch_counts.html.erb`, `_sis_batch_messages.html.erb`, `_sis_integration_settings.html.erb`, `_sis_integration_settings_old.html.erb`, `_sis_agent_token_auth.html.erb` | Not implemented. SIS import and integration services are not available. |
| `_edit_account_notification.html.erb`, `_external_integration_keys.html.erb` | Not implemented. Notification and integration-key management are not available. |

The Admin tray follows the structure of Canvas's
[`AccountsTray.tsx`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/ui/features/navigation_header/react/trays/AccountsTray.tsx):
it provides an All Accounts link and a list from the account directory. The
account page includes a Courses contextual navigation item and a read-only
course list. Both the item and the list require the `read_course_list`
permission; an account with no directly owned courses shows an empty state.
Other Canvas contextual navigation items and their pages remain unimplemented.

The LMS directory returns only active accounts with an active direct
`AccountUser` membership and an active or built-in account-admin role whose
account and root-account scope match. An inaccessible account returns the same
not-found result as a missing one. The user ID comes from the authenticated
session, not a request parameter. This is deliberately narrower than Canvas's
`all_paginatable_accounts`; the directory does not yet use inherited access,
delegated permissions or role overrides. This directory does not authorize
settings, SIS, reports, or other account-management operations.

The development credential setup creates a login but does not grant an
administrator membership. Such a user will see an empty account directory
until an authorized administrator membership exists. No membership is created
by visiting the UI.

The first permission and membership workflows are documented in
[`account-permissions.md`](account-permissions.md). Account settings and the
other views above are still not connected to them.
