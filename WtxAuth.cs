using System;
using System.Net.Http;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WTX_Discord_Quester
{
    public sealed class WtxAuth
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        private readonly byte[] _ebyte = new byte[]
        {
            0x1f,0x00,0x0c,0x07,0x07,0x42,0x58,0x5b,0x0f,0x16,0x00,0x19,0x04,0x1c,0x11,0x1e,0x59,0x00,
            0x5a,0x15,0x0d,0x03,0x1c,0x1d,0x19,0x00,0x11,0x14,0x15,0x0c,0x1e,0x1b,0x16,0x5a,0x10,0x1d,
            0x11,0x15,0x0d,0x1b,0x00,0x55,0x05,0x00,0x1c,0x15,0x5a,0x19,0x04,0x1d,0x19,0x5a,0x07,0x17,
            0x02,0x00,0x10,0x12,0x15,0x0b,0x03,0x45,0x56,0x11,0x1d,0x0a,0x12,0x16,0x19,0x04,0x11,0x1c,
            0x16,0x00,0x19,0x15,0x15,0x0b,0x12,0x5a,0x19,0x07,0x04
        };

        private readonly string _key = "wtx";
        private readonly string _apiUrl = "https://wtxauth.cc.cd";

        public string CurrentVersion { get; }
        public string DefaultApp { get; }
        public string DefaultSecret { get; }
        public string CurrentUsername { get; private set; } = "";
        public string CurrentApplication { get; private set; } = "";
        public string CurrentSecret { get; private set; } = "";
        public string LastStatusMessage { get; private set; } = "";
        public bool LastLoginSuccess { get; private set; }
        public string CurrentHwid { get; }

        public WtxAuth(string version = "1.0", string app = "WTX QUESTER", string secret = "WTX-L0A5OG38N6I")
        {
            CurrentVersion = version;
            DefaultApp = app;
            DefaultSecret = secret;
            CurrentHwid = GetHwid();
        }

        public string GetDatabaseUrl()
        {
            byte[] keyBytes = Encoding.ASCII.GetBytes(_key);
            char[] decrypted = new char[_ebyte.Length];
            for (int i = 0; i < _ebyte.Length; i++)
            {
                decrypted[i] = (char)(_ebyte[i] ^ keyBytes[i % keyBytes.Length]);
            }
            return new string(decrypted);
        }

        public static string GetHwid()
        {
            try
            {
                string sid = WindowsIdentity.GetCurrent()?.User?.Value;
                if (!string.IsNullOrWhiteSpace(sid))
                {
                    return "HWID_" + sid;
                }
            }
            catch
            {
            }

            string machine = Environment.MachineName;
            return "HWID_" + (!string.IsNullOrWhiteSpace(machine) ? machine : "STANDALONE");
        }

        private async Task<JObject> HttpPostAsync(string endpoint, object body, CancellationToken token = default)
        {
            try
            {
                string json = JsonConvert.SerializeObject(body);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");
                using HttpResponseMessage response = await _httpClient.PostAsync($"{_apiUrl}{endpoint}", content, token).ConfigureAwait(false);
                string responseText = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
                if (string.IsNullOrWhiteSpace(responseText))
                {
                    return null;
                }
                return JObject.Parse(responseText);
            }
            catch
            {
                return null;
            }
        }

        public async Task<bool> CheckApplicationVersionAsync(string app = null, string secret = null, CancellationToken token = default)
        {
            app = string.IsNullOrWhiteSpace(app) ? DefaultApp : app;
            secret = string.IsNullOrWhiteSpace(secret) ? DefaultSecret : secret;

            JObject res = await HttpPostAsync("/versioncheck", new
            {
                secret = secret,
                appName = app,
                appVersion = CurrentVersion
            }, token).ConfigureAwait(false);

            if (res == null)
            {
                LastStatusMessage = "Connection failed";
                return false;
            }

            LastStatusMessage = res["message"]?.ToString() ?? "";
            bool success = res["success"]?.Value<bool>() ?? false;
            return success || string.Equals(LastStatusMessage, "VERSION_OK", StringComparison.OrdinalIgnoreCase);
        }

        public async Task<bool> LoginAsync(string username, string password, string app = null, string secret = null, CancellationToken token = default)
        {
            LastLoginSuccess = false;
            app = string.IsNullOrWhiteSpace(app) ? DefaultApp : app;
            secret = string.IsNullOrWhiteSpace(secret) ? DefaultSecret : secret;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                LastStatusMessage = "Username or password missing";
                return false;
            }

            JObject res = await HttpPostAsync("/login", new
            {
                username = username.Trim(),
                password = password.Trim(),
                secret = secret.Trim(),
                appName = app.Trim(),
                appVersion = CurrentVersion,
                hwid = CurrentHwid
            }, token).ConfigureAwait(false);

            if (res == null)
            {
                LastStatusMessage = "Server connection failed";
                return false;
            }

            LastStatusMessage = res["message"]?.ToString() ?? "";
            bool success = res["success"]?.Value<bool>() ?? false;
            if (success)
            {
                CurrentUsername = username.Trim();
                CurrentApplication = app.Trim();
                CurrentSecret = secret.Trim();
                LastLoginSuccess = true;
                return true;
            }

            return false;
        }

        public async Task<bool> RegisterAsync(string username, string password, string licenseKey, string app = null, string secret = null, CancellationToken token = default)
        {
            LastLoginSuccess = false;
            app = string.IsNullOrWhiteSpace(app) ? DefaultApp : app;
            secret = string.IsNullOrWhiteSpace(secret) ? DefaultSecret : secret;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(licenseKey))
            {
                LastStatusMessage = "Missing registration fields";
                return false;
            }

            JObject res = await HttpPostAsync("/register", new
            {
                username = username.Trim(),
                password = password.Trim(),
                licenseKey = licenseKey.Trim(),
                secret = secret.Trim(),
                appName = app.Trim(),
                appVersion = CurrentVersion,
                hwid = CurrentHwid
            }, token).ConfigureAwait(false);

            if (res == null)
            {
                LastStatusMessage = "Registration failed";
                return false;
            }

            LastStatusMessage = res["message"]?.ToString() ?? "";
            bool success = res["success"]?.Value<bool>() ?? false;
            if (success)
            {
                CurrentUsername = username.Trim();
                CurrentApplication = app.Trim();
                CurrentSecret = secret.Trim();
                LastLoginSuccess = true;
                return true;
            }

            return false;
        }

        public async Task<string> GetRemoteVariableAsync(string varName, string app = null, string secret = null, CancellationToken token = default)
        {
            app = string.IsNullOrWhiteSpace(app) ? DefaultApp : app;
            secret = string.IsNullOrWhiteSpace(secret) ? DefaultSecret : secret;

            JObject res = await HttpPostAsync("/getvariable", new
            {
                secret = secret,
                appName = app,
                appVersion = CurrentVersion,
                varName = varName
            }, token).ConfigureAwait(false);

            bool success = res?["success"]?.Value<bool>() ?? false;
            return success ? res["value"]?.ToString() : null;
        }

        public bool IsLoggedIn() => LastLoginSuccess && !string.IsNullOrEmpty(CurrentUsername);
    }
}
