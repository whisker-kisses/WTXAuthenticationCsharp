WTX Authentication — C# Client

A lightweight C# client for WTX Authentication. Drop WtxAuth.cs into your project to add login, registration, version checking, HWID binding, and remote variable retrieval to any .NET application.

Works on .NET 6+ and .NET Framework (with Newtonsoft.Json + System.Net.Http).
Features

    🔐 Login & Registration — authenticate users against the WTX backend

    ✅ Version checking — ensure clients are running an approved build

    🖥️ HWID binding — tie sessions to a hardware ID (Windows SID fallback to machine name)

    ⚙️ Remote variables — fetch server-controlled config at runtime

    📢 Status reporting — clear LastStatusMessage on every call

    ⚡ Async-first — all network calls are Task-based with CancellationToken support

Requirements
Dependency	Notes
.NET 6+ or .NET Framework 4.7.2+	
Newtonsoft.Json	JSON serialization
System.Net.Http	Included in modern .NET; add reference on Framework
Installation

    Copy WtxAuth.cs into your project.

    Add the Newtonsoft.Json NuGet package:

bash

dotnet add package Newtonsoft.Json

    Add the namespace:

csharp

using WTX_Discord_Quester;

Quick Start
csharp

using WTX_Discord_Quester;

var auth = new WtxAuth(
    version: "1.0",
    app: "WTX QUESTER",
    secret: "WTX-L0A5OG38N6I"
);

// 1. Verify the client version is allowed
if (!await auth.CheckApplicationVersionAsync())
{
    Console.WriteLine($"Version check failed: {auth.LastStatusMessage}");
    return;
}

// 2. Log in
if (!await auth.LoginAsync("username", "password"))
{
    Console.WriteLine($"Login failed: {auth.LastStatusMessage}");
    return;
}

Console.WriteLine($"Logged in as {auth.CurrentUsername} ({auth.CurrentHwid})");

Registration

New users need a license key. A successful registration also logs the user in.
csharp

bool ok = await auth.RegisterAsync("newuser", "password123", "LICENSE-KEY-HERE");

if (ok)
    Console.WriteLine("Account created and logged in.");
else
    Console.WriteLine($"Registration failed: {auth.LastStatusMessage}");

Version Check

Call this before login to enforce a minimum version. The API compares the provided CurrentVersion against the app's configured version.
csharp

bool allowed = await auth.CheckApplicationVersionAsync();

// Optionally override the app/secret for this call
bool allowedAlt = await auth.CheckApplicationVersionAsync(
    app: "OTHER APP",
    secret: "OTHER-SECRET"
);

A successful check returns true or a message of "VERSION_OK".
Remote Variables

Fetch server-managed values (maintenance flags, feature toggles, MOTD, etc.):
csharp

string value = await auth.GetRemoteVariableAsync("maintenance_mode");

if (value != null)
    Console.WriteLine($"maintenance_mode = {value}");
else
    Console.WriteLine("Variable not found or request failed.");

Returns null on failure — always null-check.
API Reference
Constructor
csharp

public WtxAuth(
    string version = "1.0",
    string app = "WTX QUESTER",
    string secret = "WTX-L0A5OG38N6I"
)

Properties
Property	Type	Description
CurrentVersion	string	App version passed to the constructor
DefaultApp	string	Default application name
DefaultSecret	string	Default secret key
CurrentUsername	string	Username of the authenticated user ("" if none)
CurrentApplication	string	Application name used for the session
CurrentSecret	string	Secret used for the session
LastStatusMessage	string	Last message returned by the API
LastLoginSuccess	bool	Whether the last login/registration succeeded
CurrentHwid	string	Hardware ID of the current machine
Methods
Method	Returns	Description
GetDatabaseUrl()	string	Decodes the obfuscated database URL
GetHwid() (static)	string	Current hardware ID (HWID_<SID> or HWID_<MachineName>)
CheckApplicationVersionAsync(app?, secret?, token?)	Task<bool>	Verifies the app version is allowed
LoginAsync(username, password, app?, secret?, token?)	Task<bool>	Authenticates a user
RegisterAsync(username, password, licenseKey, app?, secret?, token?)	Task<bool>	Registers a user with a license key
GetRemoteVariableAsync(varName, app?, secret?, token?)	Task<string>	Fetches a server-side variable
IsLoggedIn()	bool	true if a user is authenticated

All async methods accept an optional CancellationToken as the final parameter.
API Endpoints

The client POSTs JSON to https://wtxauth.cc.cd:
Endpoint	Payload highlights	Purpose
/versioncheck	secret, appName, appVersion	Validate version
/login	username, password, secret, appName, appVersion, hwid	Authenticate
/register	same as login + licenseKey	Create account
/getvariable	secret, appName, appVersion, varName	Fetch remote value

Every response includes at least success (bool) and message (string); /getvariable adds value.
Status Messages
Message	Meaning
VERSION_OK	Client version accepted
Connection failed	Network error during version check
Server connection failed	API unreachable during login
Username or password missing	Validation failed before request
Missing registration fields	Registration payload incomplete
Registration failed	API rejected or unreachable
Error Handling

The client is designed to be non-throwing for network errors:

    HttpPostAsync returns null on failure → methods return false / null.

    Always check LastLoginSuccess (or the return value) and read LastStatusMessage.

    IsLoggedIn() combines LastLoginSuccess with a non-empty CurrentUsername.

csharp

try
{
    if (await auth.LoginAsync(user, pass))
        StartApp();
    else
        ShowError(auth.LastStatusMessage);
}
catch (OperationCanceledException)
{
    // CancellationToken was triggered
}

HWID

GetHwid() resolves to:

    "HWID_" + <Windows User SID> when running on Windows under a valid identity.

    "HWID_" + <Environment.MachineName> as a fallback.

    "HWID_STANDALONE" if neither is available.

HWID is sent on every login and registration. Changing hardware may require re-binding on the server side.
Security Notes

    ⚠️ The secret is embedded in the client and is extractable. Prefer server-to-server auth for production if possible.

    ✅ All traffic uses HTTPS (https://wtxauth.cc.cd).

    🔑 Secrets should be rotated if leaked; do not commit production secrets to public repos.

    🧪 The GetDatabaseUrl() obfuscation is not a security boundary — it's a trivial XOR decode.

Versioning

Bump version in the constructor whenever you release a build, and keep the server-side version in sync so CheckApplicationVersionAsync gates old clients.
Contributing

    Fork the repo.

    Create a feature/fix branch.

    Commit with clear messages.

    Open a pull request.

License (Usage Only)

Copyright (c) 2025 WT

Permission is granted to use this software for personal or commercial purposes, provided it is used as-is and only for its intended functionality.

Restrictions:

    You may not modify, reverse engineer, decompile, or redistribute the source code.

    You may not use this software for illegal, unethical, or unauthorized purposes.

    Any use beyond personal or authorized commercial usage requires explicit permission from the author.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE, AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHOR BE LIABLE FOR ANY CLAIM, DAMAGES, OR OTHER LIABILITY, ARISING FROM, OUT OF, OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
Acknowledgments

    Database provider: Firebase

    Developer: Watashii
