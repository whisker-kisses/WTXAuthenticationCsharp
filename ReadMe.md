# WTXAuthenticationCS

A C# library for handling user authentication and licensing.

## Key Features & Benefits

*   **Easy-to-use Authentication:** Streamlines the login and registration process for .NET applications.
*   **License Verification:** Integrates license verification to ensure authorized usage.
*   **HWID Tracking:** Identifies users based on their hardware ID for security purposes.
*   **Status Messages:** Provides clear status messages regarding authentication and licensing.
*   **Async Support:** All network operations are fully asynchronous with `CancellationToken` support.

## Prerequisites & Dependencies

*   **.NET 6+** (or .NET Framework 4.7.2+ with `System.Net.Http` reference).
*   **Newtonsoft.Json** NuGet package.

## Installation & Setup Instructions

1.  **Download the `WtxAuth.cs` file** from the repository.
2.  **Add the `Newtonsoft.Json` NuGet package** to your project:

    ```bash
    dotnet add package Newtonsoft.Json
    ```

3.  **Create a new `WtxAuth` object** by passing in the version, app name, and secret to the constructor:

    ```csharp
    using WTX_Discord_Quester;

    var auth = new WtxAuth("1.0", "YourAppName", "YourSecretKey");
    ```

## Usage Examples & API Documentation

### Login

```csharp
using WTX_Discord_Quester;

var auth = new WtxAuth("1.0", "YourAppName", "YourSecretKey");

async Task LoginUserAsync()
{
    // Optional: enforce version check first
    if (!await auth.CheckApplicationVersionAsync())
    {
        Console.WriteLine(auth.LastStatusMessage);
        return;
    }

    try
    {
        bool success = await auth.LoginAsync("username", "password");

        if (success)
        {
            Console.WriteLine($"Logged in as {auth.CurrentUsername}");
        }
        else
        {
            Console.WriteLine($"Login failed: {auth.LastStatusMessage}");
        }
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Login cancelled.");
    }
}
```

### Registration

```csharp
bool ok = await auth.RegisterAsync("newuser", "password123", "LICENSE-KEY-HERE");

if (ok)
    Console.WriteLine("Account created and logged in.");
else
    Console.WriteLine($"Registration failed: {auth.LastStatusMessage}");
```

### Version Check

```csharp
bool allowed = await auth.CheckApplicationVersionAsync();
// true, or LastStatusMessage == "VERSION_OK"
```

### Remote Variables

```csharp
string value = await auth.GetRemoteVariableAsync("maintenance_mode");

if (value != null)
    Console.WriteLine($"maintenance_mode = {value}");
else
    Console.WriteLine("Variable not found or request failed.");
```

### Constructor

```csharp
WtxAuth(string version = "1.0", string app = "WTX QUESTER", string secret = "WTX-L0A5OG38N6I")
```

*   **version:** (String) - The version of your application.
*   **app:** (String) - The name of your application.
*   **secret:** (String) - A secret key used for authentication (use with caution; do not expose client-side if possible).

### Methods

| Method | Returns | Description |
|--------|---------|-------------|
| `CheckApplicationVersionAsync(app?, secret?, token?)` | `Task<bool>` | Verifies the app version is allowed |
| `LoginAsync(username, password, app?, secret?, token?)` | `Task<bool>` | Authenticates a user |
| `RegisterAsync(username, password, licenseKey, app?, secret?, token?)` | `Task<bool>` | Registers a user with a license key |
| `GetRemoteVariableAsync(varName, app?, secret?, token?)` | `Task<string>` | Fetches a server-side variable |
| `GetDatabaseUrl()` | `string` | Decodes the obfuscated database URL |
| `GetHwid()` *(static)* | `string` | Returns the current hardware ID |
| `IsLoggedIn()` | `bool` | `true` if a user is authenticated |

### Properties

*   `CurrentVersion` (String) - The version provided in the constructor.
*   `DefaultApp` (String) - The application name provided in the constructor.
*   `DefaultSecret` (String) - The secret key provided in the constructor.
*   `CurrentUsername` (String) - The current username.
*   `CurrentApplication` (String) - The current application name.
*   `CurrentSecret` (String) - The current secret key.
*   `LastStatusMessage` (String) - The last status message from the authentication process.
*   `LastLoginSuccess` (Boolean) - A boolean indicating if the last login was successful.
*   `CurrentHwid` (String) - The hardware ID of the current machine.

## Configuration Options

*   **Version:** Update the `version` parameter when you release a new version of your application.
*   **App Name:** Set the `app` parameter to the name of your application.
*   **Secret Key:** Configure the `secret` parameter with a secure secret key. Ensure proper handling and storage of this key. Avoid exposing secrets client-side whenever possible.

## Contributing Guidelines

1.  Fork the repository.
2.  Create a new branch for your feature or bug fix.
3.  Make your changes and commit them with clear commit messages.
4.  Submit a pull request.

## WTXAuthenticationCS License (Usage Only)

Copyright (c) 2025 WT

Permission is granted to use this software for personal or commercial purposes, 
provided that it is used as-is and only for the intended functionality.

Restrictions:
1. You **may not** modify, reverse engineer, decompile, or redistribute the source code.
2. You **may not** use this software for illegal, unethical, or unauthorized purposes.
3. Any use beyond personal or authorized commercial usage requires explicit permission from the author.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, 
INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A 
PARTICULAR PURPOSE, AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHOR BE LIABLE 
FOR ANY CLAIM, DAMAGES, OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT, 
OR OTHERWISE, ARISING FROM, OUT OF, OR IN CONNECTION WITH THE SOFTWARE OR THE USE 
OR OTHER DEALINGS IN THE SOFTWARE.

## Acknowledgments

Database Provider : Firebase!
Dev </> : Watashii
