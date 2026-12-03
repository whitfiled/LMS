# Account permissions and administrator assignment

Canvas reference: commit `1c9f0bb8013ed69c4f2efe11fd483025469b7e6c`.
The LMS rules in this batch are based on
[`role_override.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/role_override.rb),
[`account_user.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/models/account_user.rb),
[`permissions_registry.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/config/initializers/permissions_registry.rb),
and [`admins_controller.rb`](https://github.com/instructure/canvas-lms/blob/1c9f0bb8013ed69c4f2efe11fd483025469b7e6c/app/controllers/admins_controller.rb).

The supported permission keys are `manage_account_memberships`,
`manage_account_settings`, `manage_role_overrides`, and `read_course_list`. AccountAdmin defaults
to allowed; AccountMembership defaults to denied. Per-role overrides can
enable or disable a permission, apply to self and/or descendants, and lock the
decision against lower overrides. Account ancestry, role scope and the
membership's account are evaluated; malformed chains and unknown permissions
fail closed. Site-admin, federated-account and Canvas feature-dependent rules
are not implemented.
There is not yet an API or UI for creating or editing role overrides; the
implemented reader evaluates overrides already present in the database.

The SQL Server `RoleOverrides` table records Canvas's nullable permission and
timestamps, required role/context/root IDs, and boolean defaults. SQL Server
uses a filtered unique index for non-null permissions to preserve the source's
multiple-null behavior. The `AddRoleOverrides` migration must be applied before
using permission checks.

`POST /api/accounts/{accountId}/admins` accepts `userId` and `roleId`, derives
the actor from the authenticated session, and requires an anti-forgery token.
For now the actor must hold the same active role directly in the target account
and that role must grant `manage_account_memberships`. This is narrower than
Canvas's full permission-subset rule: it avoids assigning a more privileged
role without claiming to evaluate every Canvas permission. The target must be a
registered user with an active login in the same root account. Assignment is
idempotent for an existing active membership and restores a deleted matching
membership, as Canvas's admins controller does. Duplicate matching records are
rejected. The permission check and mutation run in a serializable transaction.
Notifications and administrator removal are not implemented.

The account directory still uses its earlier direct-membership filter; it does
not yet use inherited permission resolution. Existing course and enrollment
authorization adapters also have not been converted to these new rules. Do not
treat this batch as complete Canvas authorization or as an authorization check
for unrelated operations.

`GET /api/accounts/{accountId}/courses` first requires visibility through the
direct-admin account directory and then evaluates `read_course_list`. It returns
only non-deleted courses directly owned by the account whose root metadata
matches the account root or uses the documented zero sentinel, with cursor pagination.
The permission check and read use a serializable transaction. Canvas's search,
filters, subaccount inclusion and other course details are not yet implemented.

## First development administrator

`tools/AccountAdminSetup` is an interactive, local SQL bootstrap for an empty
development account tree. It requires `ASPNETCORE_ENVIRONMENT=Development`,
`LMS_SQLSERVER_CONNECTION`, an active root account, a registered existing user
with an active login in that root, and an exact confirmation of both IDs. It
refuses to run if any active account membership already exists in the tree.
The SQL identity running it must have write access; the environment variable is
not an authorization boundary. The tool is not exposed through the API and
does not run automatically. It is not a production bootstrap procedure.

Run `dotnet run --project tools/AccountAdminSetup` from an interactive terminal
after setting the environment variables. Enter the root account ID and existing
user ID when prompted. A signed-in user can find their own user ID at the API's
`/api/session` endpoint. No administrator was created merely by adding this tool.
