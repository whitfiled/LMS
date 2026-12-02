# Local sign-in slice

This slice signs in an existing account-scoped `Pseudonym` with a password.
The `LocalCredentials` table is LMS-specific, not a Canvas password-hash or
schema compatibility implementation. Passwords use ASP.NET Core Identity's
password hasher. Credentials for inactive accounts, unregistered users, or
inactive pseudonyms cannot sign in. The server locks a credential for 15 minutes
after five failed attempts; a per-process IP limiter provides an additional
20 sign-in requests per minute. The login error does not identify which field
failed. Credential changes and failed-attempt updates use SQL transactions.

Successful login issues an eight-hour, non-sliding, Secure, HttpOnly,
SameSite=Strict cookie. Every authenticated request rechecks the pseudonym,
user, account and security stamp. Signing out changes the stamp and invalidates
all existing sessions for that pseudonym. No password or hash is returned to the
browser. Authentication and authorization still need independent security review.

The API requires an anti-forgery token on unsafe controller requests, including
existing workflow endpoints. Clients first GET `/api/session/antiforgery` with
cookies enabled and send the returned value in `X-LMS-CSRF`. Get a new token
after login because the authenticated identity has changed. The Blazor session
client does this for sign-in and sign-out. Other API clients must add this step.

## Local development

The `AddLocalCredentials` migration must be applied to the intended database.
The WebUI HTTPS launch profile uses `https://localhost:7189` and the API HTTPS
profile uses `https://localhost:7138`. Development CORS permits that exact UI
origin. HTTPS is required for the secure cookies. For another deployment,
configure `UiOrigins` and `ApiBaseUrl` explicitly; cross-site hosting requires a
separate reviewed cookie and anti-forgery design.

For an existing active pseudonym, an operator with database access can set its
first password interactively. The command refuses to overwrite credentials:

```powershell
$env:LMS_SQLSERVER_CONNECTION = "Server=(localdb)\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project tools/CredentialSetup -- <pseudonym-id>
```

For a local development database without a user, the same interactive tool can
create an account, a registered user, and an active login, and display the
account ID and username needed by the sign-in screen:

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:LMS_SQLSERVER_CONNECTION = "Server=(localdb)\LmsLocalDB;Database=Lms;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet run --project tools/CredentialSetup -- --create-development-login
```

This creates a development login only; it does not grant an administrator role,
create courses, or enroll the user. Passwords are entered without echoing and
are not command-line arguments. Run the API and WebUI HTTPS profiles in separate
terminals, then open `/login` in WebUI.

## Remaining work

Institutional OIDC, account discovery, user administration, password reset,
credential change, MFA, audit logging, and accessible production login design
remain separate slices. Production also needs reviewed role/permission rules,
distributed rate limiting and secure shared Data Protection keys when running
multiple instances. UI/API HTTPS behavior and deployment configuration need
end-to-end verification in the target browser and environment.
