using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

// NovaGPT Desktop Executable (.exe) with Built-In NovaDesk App-Launcher Bridge
// Made by Rudra Pratap Singh via vibe coding with Gemini Helium (MIT License)
// Compiles directly with Windows built-in csc.exe (C# 5, .NET Framework 4.x) — zero external dependencies!

namespace NovaGPTDesktop
{
    public class AppEntry
    {
        public string name;
        public string target;
        public string args;
        public string category;
        public string[] aliases;
        public bool isBuiltin;
    }

    public class BridgeServer
    {
        private readonly TcpListener _listener;
        private readonly int _port;
        private readonly string _token;
        private readonly DateTime _startedUtc;
        private readonly string _workspaceDir;
        private readonly JavaScriptSerializer _json;
        private volatile bool _running;
        private List<AppEntry> _apps;
        private readonly object _appsLock = new object();
        private readonly Action _onQuitRequested;

        public int Port { get { return _port; } }
        public string Token { get { return _token; } }
        public string BaseUrl { get { return "http://127.0.0.1:" + _port + "/"; } }
        public string WorkspaceDir { get { return _workspaceDir; } }

        public BridgeServer(Action onQuitRequested)
        {
            _onQuitRequested = onQuitRequested;
            _startedUtc = DateTime.UtcNow;
            _json = new JavaScriptSerializer();
            _json.MaxJsonLength = 8 * 1024 * 1024;
            _token = GenerateToken();
            _workspaceDir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "NovaGPT-Workspace"
            );
            try { Directory.CreateDirectory(_workspaceDir); } catch { }

            _apps = ScanInstalledApps();

            _listener = new TcpListener(IPAddress.Loopback, 0);
            _listener.Start();
            _port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        }

        private static string GenerateToken()
        {
            byte[] buf = new byte[24];
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(buf);
            }
            StringBuilder sb = new StringBuilder(buf.Length * 2);
            for (int i = 0; i < buf.Length; i++)
            {
                sb.Append(buf[i].ToString("x2"));
            }
            return sb.ToString();
        }

        private static bool ConstantTimeEquals(string a, string b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }

        public void Start()
        {
            _running = true;
            Thread t = new Thread(AcceptLoop);
            t.IsBackground = true;
            t.Name = "NovaGPT-Bridge";
            t.Start();
        }

        public void Stop()
        {
            _running = false;
            try { _listener.Stop(); } catch { }
        }

        public List<AppEntry> RefreshApps()
        {
            List<AppEntry> list = ScanInstalledApps();
            lock (_appsLock)
            {
                _apps = list;
                return new List<AppEntry>(_apps);
            }
        }

        public int GetAppCount()
        {
            lock (_appsLock) { return _apps.Count; }
        }

        private void AcceptLoop()
        {
            while (_running)
            {
                try
                {
                    TcpClient client = _listener.AcceptTcpClient();
                    ThreadPool.QueueUserWorkItem(HandleClient, client);
                }
                catch
                {
                    if (!_running) break;
                }
            }
        }

        private void HandleClient(object state)
        {
            using (TcpClient client = (TcpClient)state)
            {
                client.ReceiveTimeout = 8000;
                client.SendTimeout = 8000;
                try
                {
                    using (NetworkStream stream = client.GetStream())
                    {
                        HttpReq req = ReadRequest(stream);
                        if (req == null) return;
                        RouteRequest(stream, req);
                    }
                }
                catch
                {
                    // Ignore client disconnects cleanly
                }
            }
        }

        private class HttpReq
        {
            public string Method;
            public string Path;
            public string Query;
            public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string Body = "";
        }

        private HttpReq ReadRequest(NetworkStream stream)
        {
            List<byte> headerBuf = new List<byte>();
            byte[] one = new byte[1];
            int state = 0;
            while (headerBuf.Count < 32768)
            {
                int n = stream.Read(one, 0, 1);
                if (n <= 0) return null;
                byte b = one[0];
                headerBuf.Add(b);
                if (state == 0 && b == '\r') state = 1;
                else if (state == 1 && b == '\n') state = 2;
                else if (state == 2 && b == '\r') state = 3;
                else if (state == 3 && b == '\n') break;
                else state = (b == '\r') ? 1 : 0;
            }
            string headerText = Encoding.ASCII.GetString(headerBuf.ToArray());
            string[] lines = headerText.Split(new string[] { "\r\n" }, StringSplitOptions.None);
            if (lines.Length == 0) return null;
            string[] start = lines[0].Split(' ');
            if (start.Length < 2) return null;

            HttpReq req = new HttpReq();
            req.Method = start[0].Trim().ToUpperInvariant();
            string rawTarget = start[1].Trim();
            int qIdx = rawTarget.IndexOf('?');
            if (qIdx >= 0)
            {
                req.Path = rawTarget.Substring(0, qIdx);
                req.Query = rawTarget.Substring(qIdx + 1);
            }
            else
            {
                req.Path = rawTarget;
                req.Query = "";
            }
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i])) break;
                int colon = lines[i].IndexOf(':');
                if (colon > 0)
                {
                    string k = lines[i].Substring(0, colon).Trim();
                    string v = lines[i].Substring(colon + 1).Trim();
                    req.Headers[k] = v;
                }
            }
            int contentLen = 0;
            string clStr;
            if (req.Headers.TryGetValue("Content-Length", out clStr))
            {
                int.TryParse(clStr, out contentLen);
            }
            if (contentLen > 0 && contentLen <= 2 * 1024 * 1024)
            {
                byte[] bodyBytes = new byte[contentLen];
                int read = 0;
                while (read < contentLen)
                {
                    int n = stream.Read(bodyBytes, read, contentLen - read);
                    if (n <= 0) break;
                    read += n;
                }
                req.Body = Encoding.UTF8.GetString(bodyBytes, 0, read);
            }
            return req;
        }

        private void SendResponse(NetworkStream stream, int code, string reason, string contentType, byte[] body)
        {
            StringBuilder hdr = new StringBuilder();
            hdr.Append("HTTP/1.1 ").Append(code).Append(' ').Append(reason).Append("\r\n");
            hdr.Append("Content-Type: ").Append(contentType).Append("\r\n");
            hdr.Append("Content-Length: ").Append(body.Length).Append("\r\n");
            hdr.Append("X-Content-Type-Options: nosniff\r\n");
            hdr.Append("Cache-Control: no-store\r\n");
            hdr.Append("Connection: close\r\n\r\n");
            byte[] hb = Encoding.ASCII.GetBytes(hdr.ToString());
            stream.Write(hb, 0, hb.Length);
            if (body.Length > 0) stream.Write(body, 0, body.Length);
            stream.Flush();
        }

        private void SendJson(NetworkStream stream, int code, object obj)
        {
            string reason = (code >= 200 && code < 300) ? "OK" : (code == 400 ? "Bad Request" : code == 403 ? "Forbidden" : code == 404 ? "Not Found" : "Error");
            byte[] bytes = Encoding.UTF8.GetBytes(_json.Serialize(obj));
            SendResponse(stream, code, reason, "application/json; charset=utf-8", bytes);
        }

        private static byte[] LoadResourceBytes(string logicalName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream(logicalName))
            {
                if (s == null) return null;
                using (MemoryStream ms = new MemoryStream())
                {
                    s.CopyTo(ms);
                    return ms.ToArray();
                }
            }
        }

        private bool IsAuthorizedApi(HttpReq req)
        {
            string host;
            if (!req.Headers.TryGetValue("Host", out host)) return false;
            if (!string.Equals(host, "127.0.0.1:" + _port, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(host, "localhost:" + _port, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            string origin;
            if (req.Headers.TryGetValue("Origin", out origin) && !string.IsNullOrEmpty(origin))
            {
                string expected = "http://127.0.0.1:" + _port;
                string expectedAlt = "http://localhost:" + _port;
                if (!string.Equals(origin, expected, StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(origin, expectedAlt, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            string tok;
            if (!req.Headers.TryGetValue("X-Nova-Token", out tok)) return false;
            return ConstantTimeEquals(tok, _token);
        }

        private void RouteRequest(NetworkStream stream, HttpReq req)
        {
            string path = req.Path;
            if (req.Method == "GET" && (path == "/" || path == "/index.html"))
            {
                byte[] htmlBytes = LoadResourceBytes("NovaGPT.index.html");
                if (htmlBytes == null)
                {
                    SendJson(stream, 404, new { ok = false, error = "Bundled index.html missing" });
                    return;
                }
                string html = Encoding.UTF8.GetString(htmlBytes);
                string bridgeScript = "<script>window.__NOVAGPT_BRIDGE__={token:\"" + _token + "\",version:\"1.0\",exe:true};</script>\n</head>";
                int headEnd = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
                if (headEnd >= 0)
                {
                    html = html.Substring(0, headEnd) + bridgeScript + html.Substring(headEnd + 7);
                }
                SendResponse(stream, 200, "OK", "text/html; charset=utf-8", Encoding.UTF8.GetBytes(html));
                return;
            }
            if (req.Method == "GET" && path == "/icon.svg")
            {
                byte[] b = LoadResourceBytes("NovaGPT.icon.svg");
                if (b != null) { SendResponse(stream, 200, "OK", "image/svg+xml", b); return; }
            }
            if (req.Method == "GET" && path == "/manifest.json")
            {
                byte[] b = LoadResourceBytes("NovaGPT.manifest.json");
                if (b != null) { SendResponse(stream, 200, "OK", "application/manifest+json", b); return; }
            }
            if (req.Method == "GET" && path == "/favicon.ico")
            {
                byte[] b = LoadResourceBytes("NovaGPT.novagpt.ico");
                if (b != null) { SendResponse(stream, 200, "OK", "image/x-icon", b); return; }
            }

            if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            {
                if (!IsAuthorizedApi(req))
                {
                    SendJson(stream, 403, new { ok = false, error = "Unauthorized local bridge request" });
                    return;
                }

                if (req.Method == "GET" && path == "/api/status")
                {
                    SendJson(stream, 200, new
                    {
                        ok = true,
                        mode = "desktop",
                        version = "1.0",
                        appCount = GetAppCount(),
                        computer = Environment.MachineName,
                        user = Environment.UserName,
                        uptimeSec = (int)(DateTime.UtcNow - _startedUtc).TotalSeconds,
                        workspace = _workspaceDir
                    });
                    return;
                }
                if (req.Method == "GET" && path == "/api/apps")
                {
                    SendJson(stream, 200, new { ok = true, apps = SerializeApps(GetAppsSnapshot()) });
                    return;
                }
                if (req.Method == "POST" && path == "/api/refresh-apps")
                {
                    List<AppEntry> fresh = RefreshApps();
                    SendJson(stream, 200, new { ok = true, apps = SerializeApps(fresh) });
                    return;
                }
                if (req.Method == "POST" && path == "/api/launch")
                {
                    Dictionary<string, object> payload = ParseBody(req.Body);
                    string name = GetStr(payload, "name");
                    if (string.IsNullOrEmpty(name))
                    {
                        SendJson(stream, 400, new { ok = false, error = "App name required" });
                        return;
                    }
                    AppEntry matched = FindBestApp(name);
                    if (matched == null)
                    {
                        SendJson(stream, 404, new { ok = false, error = "App not found: " + name });
                        return;
                    }
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo();
                        psi.FileName = matched.target;
                        if (!string.IsNullOrEmpty(matched.args)) psi.Arguments = matched.args;
                        psi.UseShellExecute = true;
                        Process.Start(psi);
                        SendJson(stream, 200, new { ok = true, launched = matched.name, category = matched.category });
                    }
                    catch (Exception ex)
                    {
                        SendJson(stream, 500, new { ok = false, error = ex.Message });
                    }
                    return;
                }
                if (req.Method == "GET" && path == "/api/system")
                {
                    SendJson(stream, 200, BuildSystemInfo());
                    return;
                }
                if (req.Method == "POST" && path == "/api/open-folder")
                {
                    Dictionary<string, object> payload = ParseBody(req.Body);
                    string fld = GetStr(payload, "folder").ToLowerInvariant();
                    string target = ResolveSpecialFolder(fld);
                    if (target == null || !Directory.Exists(target))
                    {
                        SendJson(stream, 400, new { ok = false, error = "Unknown folder: " + fld });
                        return;
                    }
                    Process.Start(new ProcessStartInfo("explorer.exe", "\"" + target + "\"") { UseShellExecute = true });
                    SendJson(stream, 200, new { ok = true, folder = fld, path = target });
                    return;
                }
                if (req.Method == "GET" && path == "/api/files")
                {
                    List<object> items = new List<object>();
                    if (Directory.Exists(_workspaceDir))
                    {
                        foreach (string d in Directory.GetDirectories(_workspaceDir).Take(40))
                        {
                            items.Add(new { name = Path.GetFileName(d), isDir = true });
                        }
                        foreach (string f in Directory.GetFiles(_workspaceDir).Take(80))
                        {
                            FileInfo fi = new FileInfo(f);
                            items.Add(new { name = fi.Name, isDir = false, size = fi.Length });
                        }
                    }
                    SendJson(stream, 200, new { ok = true, root = _workspaceDir, files = items });
                    return;
                }
                if (req.Method == "POST" && (path == "/api/novadesk/create-file" || path == "/api/codex/create-file"))
                {
                    Dictionary<string, object> payload = ParseBody(req.Body);
                    string name = GetStr(payload, "name");
                    string content = GetStr(payload, "content");
                    bool openAfter = true;
                    if (payload.ContainsKey("open") && payload["open"] is bool) openAfter = (bool)payload["open"];

                    if (string.IsNullOrEmpty(name) || !Regex.IsMatch(name, @"^[a-zA-Z0-9][a-zA-Z0-9._-]{0,63}$") || name.Contains(".."))
                    {
                        SendJson(stream, 400, new { ok = false, error = "Use a simple filename like hello.py or index.html" });
                        return;
                    }
                    Directory.CreateDirectory(_workspaceDir);
                    string full = Path.GetFullPath(Path.Combine(_workspaceDir, name));
                    if (!full.StartsWith(Path.GetFullPath(_workspaceDir), StringComparison.OrdinalIgnoreCase))
                    {
                        SendJson(stream, 403, new { ok = false, error = "Invalid target path" });
                        return;
                    }
                    File.WriteAllText(full, content ?? "", new UTF8Encoding(false));
                    if (openAfter)
                    {
                        try
                        {
                            string ext = Path.GetExtension(name).ToLowerInvariant();
                            if (ext == ".py" || ext == ".js" || ext == ".css" || ext == ".txt" || ext == ".md" || ext == ".json" || ext == ".html")
                            {
                                Process.Start(new ProcessStartInfo("notepad.exe", "\"" + full + "\"") { UseShellExecute = true });
                            }
                            else
                            {
                                Process.Start(new ProcessStartInfo(full) { UseShellExecute = true });
                            }
                        }
                        catch { }
                    }
                    SendJson(stream, 200, new { ok = true, path = full, name = name });
                    return;
                }
                if (req.Method == "POST" && path == "/api/quit")
                {
                    SendJson(stream, 200, new { ok = true, quitting = true });
                    ThreadPool.QueueUserWorkItem(delegate {
                        Thread.Sleep(120);
                        if (_onQuitRequested != null) _onQuitRequested();
                    });
                    return;
                }
            }

            SendJson(stream, 404, new { ok = false, error = "Not found" });
        }

        private Dictionary<string, object> ParseBody(string body)
        {
            try
            {
                if (string.IsNullOrEmpty(body)) return new Dictionary<string, object>();
                object parsed = _json.DeserializeObject(body);
                Dictionary<string, object> d = parsed as Dictionary<string, object>;
                return d ?? new Dictionary<string, object>();
            }
            catch
            {
                return new Dictionary<string, object>();
            }
        }

        private static string GetStr(Dictionary<string, object> d, string key)
        {
            object val;
            if (d != null && d.TryGetValue(key, out val) && val != null) return val.ToString().Trim();
            return "";
        }

        private List<AppEntry> GetAppsSnapshot()
        {
            lock (_appsLock) { return new List<AppEntry>(_apps); }
        }

        private static List<object> SerializeApps(List<AppEntry> apps)
        {
            List<object> res = new List<object>(apps.Count);
            foreach (AppEntry a in apps)
            {
                res.Add(new { name = a.name, category = a.category });
            }
            return res;
        }

        private string ResolveSpecialFolder(string fld)
        {
            switch (fld)
            {
                case "documents": return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                case "desktop": return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                case "pictures": return Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
                case "music": return Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
                case "videos": return Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
                case "home": return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                case "downloads": return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
                case "workspace":
                    try { Directory.CreateDirectory(_workspaceDir); } catch { }
                    return _workspaceDir;
                default: return null;
            }
        }

        private static string Normalize(string s)
        {
            return Regex.Replace((s ?? "").ToLowerInvariant(), @"[^a-z0-9]+", " ").Trim();
        }

        private AppEntry FindBestApp(string rawName)
        {
            string q = Normalize(rawName);
            if (string.IsNullOrEmpty(q)) return null;
            List<AppEntry> snapshot = GetAppsSnapshot();

            // 1. Exact name or alias match
            foreach (AppEntry a in snapshot)
            {
                if (Normalize(a.name) == q) return a;
                if (a.aliases != null)
                {
                    foreach (string al in a.aliases)
                    {
                        if (Normalize(al) == q) return a;
                    }
                }
            }
            // 2. StartsWith match
            foreach (AppEntry a in snapshot)
            {
                if (Normalize(a.name).StartsWith(q, StringComparison.Ordinal)) return a;
            }
            // 3. Contains match (prefer shorter app names like "Brave" over long uninstallers)
            AppEntry best = null;
            int bestLen = int.MaxValue;
            foreach (AppEntry a in snapshot)
            {
                string nm = Normalize(a.name);
                if (nm.Contains(q) && nm.Length < bestLen)
                {
                    best = a;
                    bestLen = nm.Length;
                }
            }
            return best;
        }

        private static List<AppEntry> ScanInstalledApps()
        {
            List<AppEntry> list = new List<AppEntry>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            Action<string, string, string, string, string[]> add = delegate(string name, string target, string args, string cat, string[] aliases)
            {
                string key = Normalize(name);
                if (string.IsNullOrEmpty(key) || seen.Contains(key)) return;
                seen.Add(key);
                list.Add(new AppEntry { name = name, target = target, args = args, category = cat, aliases = aliases, isBuiltin = true });
            };

            // Safe built-in Windows tools & URI apps
            add("Notepad", "notepad.exe", "", "System", new string[] { "note", "notes", "text editor", "editor" });
            add("Calculator", "calc.exe", "", "System", new string[] { "calc", "math" });
            add("Paint", "mspaint.exe", "", "System", new string[] { "mspaint", "draw" });
            add("File Explorer", "explorer.exe", "", "System", new string[] { "explorer", "files", "my computer", "this pc" });
            add("Command Prompt", "cmd.exe", "", "Dev", new string[] { "cmd", "terminal", "console", "shell" });
            add("PowerShell", "powershell.exe", "", "Dev", new string[] { "ps", "pwsh" });
            add("Task Manager", "taskmgr.exe", "", "System", new string[] { "taskmgr", "tasks", "processes" });
            add("Settings", "ms-settings:", "", "System", new string[] { "windows settings", "system settings" });
            add("Control Panel", "control.exe", "", "System", new string[] { "control" });
            add("Snipping Tool", "ms-screenclip:", "", "System", new string[] { "screenshot", "snip" });
            add("Camera", "microsoft.windows.camera:", "", "System", new string[] { "webcam" });
            add("Clock", "ms-clock:", "", "System", new string[] { "alarms", "timer app" });
            add("Microsoft Edge", "msedge.exe", "", "Browser", new string[] { "edge", "msedge" });

            string chromePath = @"C:\Program Files\Google\Chrome\Application\chrome.exe";
            if (File.Exists(chromePath)) add("Google Chrome", chromePath, "", "Browser", new string[] { "chrome", "browser", "google" });

            string bravePath = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";
            if (File.Exists(bravePath)) add("Brave Browser", bravePath, "", "Browser", new string[] { "brave" });

            string codeLocal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Microsoft VS Code\Code.exe");
            if (File.Exists(codeLocal)) add("VS Code", codeLocal, "", "Dev", new string[] { "code", "vscode", "visual studio code" });

            string steamPath = @"C:\Program Files (x86)\Steam\steam.exe";
            if (File.Exists(steamPath)) add("Steam", steamPath, "", "App", new string[] { "steam games" });

            // Scan Start Menu .lnk shortcuts dynamically so ANY installed app works
            string[] roots = new string[]
            {
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms)),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs))
            };
            Regex skipRe = new Regex(@"\b(uninstall|readme|help|documentation|manual|release notes|license|website|visit|update)\b", RegexOptions.IgnoreCase);
            foreach (string root in roots)
            {
                if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) continue;
                try
                {
                    string[] files = Directory.GetFiles(root, "*.lnk", SearchOption.AllDirectories);
                    foreach (string f in files)
                    {
                        string baseName = Path.GetFileNameWithoutExtension(f).Trim();
                        if (string.IsNullOrEmpty(baseName) || skipRe.IsMatch(baseName)) continue;
                        string key = Normalize(baseName);
                        if (seen.Contains(key)) continue;
                        seen.Add(key);
                        string cat = "App";
                        if (Regex.IsMatch(baseName, @"\b(chrome|edge|firefox|brave|opera|browser)\b", RegexOptions.IgnoreCase)) cat = "Browser";
                        else if (Regex.IsMatch(baseName, @"\b(python|idle|code|studio|git|node|terminal|powershell|cmd|antigravity)\b", RegexOptions.IgnoreCase)) cat = "Dev";
                        else if (Regex.IsMatch(baseName, @"\b(control|task|disk|event|device|settings|registry|explorer|cleanup|defrag|magnify|narrator|odbc|services)\b", RegexOptions.IgnoreCase)) cat = "System";
                        list.Add(new AppEntry { name = baseName, target = f, args = "", category = cat, aliases = new string[0], isBuiltin = false });
                    }
                }
                catch { }
            }

            list.Sort(delegate(AppEntry a, AppEntry b) { return string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase); });
            return list;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX() { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX)); }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        private object BuildSystemInfo()
        {
            long ramTotalMB = 0, ramFreeMB = 0;
            int ramUsedPct = 0;
            try
            {
                MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                {
                    ramTotalMB = (long)(mem.ullTotalPhys / (1024 * 1024));
                    ramFreeMB = (long)(mem.ullAvailPhys / (1024 * 1024));
                    ramUsedPct = (int)mem.dwMemoryLoad;
                }
            }
            catch { }

            int driveFreeGB = 0, driveTotalGB = 0;
            try
            {
                string sysRoot = Path.GetPathRoot(Environment.SystemDirectory);
                DriveInfo di = new DriveInfo(sysRoot);
                driveFreeGB = (int)(di.AvailableFreeSpace / (1024L * 1024L * 1024L));
                driveTotalGB = (int)(di.TotalSize / (1024L * 1024L * 1024L));
            }
            catch { }

            int batteryPct = -1;
            bool charging = false;
            try
            {
                PowerStatus ps = SystemInformation.PowerStatus;
                if (ps.BatteryChargeStatus != BatteryChargeStatus.NoSystemBattery && ps.BatteryChargeStatus != BatteryChargeStatus.Unknown)
                {
                    batteryPct = (int)Math.Round(ps.BatteryLifePercent * 100);
                    charging = (ps.PowerLineStatus == PowerLineStatus.Online);
                }
            }
            catch { }

            List<string> procs = new List<string>();
            try
            {
                HashSet<string> pseen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (Process p in Process.GetProcesses())
                {
                    try
                    {
                        if (p.MainWindowHandle != IntPtr.Zero && !string.IsNullOrEmpty(p.MainWindowTitle))
                        {
                            if (pseen.Add(p.ProcessName)) procs.Add(p.ProcessName);
                            if (procs.Count >= 18) break;
                        }
                    }
                    catch { }
                }
                procs.Sort(StringComparer.OrdinalIgnoreCase);
            }
            catch { }

            return new
            {
                ok = true,
                computer = Environment.MachineName,
                user = Environment.UserName,
                os = Environment.OSVersion.VersionString,
                cores = Environment.ProcessorCount,
                ramTotalMB = ramTotalMB,
                ramFreeMB = ramFreeMB,
                ramUsedPct = ramUsedPct,
                driveFreeGB = driveFreeGB,
                driveTotalGB = driveTotalGB,
                batteryPercent = batteryPct,
                charging = charging,
                topProcesses = procs
            };
        }
    }

    static class Program
    {
        private static BridgeServer _server;
        private static NotifyIcon _tray;
        private static ApplicationContext _ctx;
        private static Process _appProc;

        [STAThread]
        static void Main(string[] args)
        {
            string testFile = null;
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i] == "--test-file" && i + 1 < args.Length) testFile = args[i + 1];
            }

            bool createdNew = true;
            Mutex mutex = null;
            if (testFile == null)
            {
                mutex = new Mutex(true, @"Local\NovaGPT_Desktop_SingleInstance", out createdNew);
                if (!createdNew)
                {
                    MessageBox.Show("NovaGPT Desktop is already running! Check your Windows system tray (near the clock) to reopen it.", "NovaGPT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }

            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                _ctx = new ApplicationContext();

                _server = new BridgeServer(delegate {
                    try
                    {
                        if (_tray != null) _tray.Visible = false;
                    }
                    catch { }
                    if (_ctx != null) _ctx.ExitThread();
                });
                _server.Start();

                if (testFile != null)
                {
                    File.WriteAllText(testFile, _server.Port + "\n" + _server.Token + "\n", Encoding.ASCII);
                    Application.Run(_ctx);
                    return;
                }

                // Build crisp System Tray Hub
                _tray = new NotifyIcon();
                _tray.Text = "NovaGPT Desktop (NovaDesk Active)";
                try
                {
                    _tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                }
                catch
                {
                    _tray.Icon = SystemIcons.Application;
                }

                ContextMenuStrip menu = new ContextMenuStrip();
                menu.Items.Add("Open NovaGPT", null, delegate { LaunchAppWindow(); });
                menu.Items.Add("Open NovaDesk Workspace", null, delegate {
                    try { Process.Start(new ProcessStartInfo("explorer.exe", "\"" + _server.WorkspaceDir + "\"") { UseShellExecute = true }); } catch { }
                });
                menu.Items.Add("Refresh Installed Apps", null, delegate {
                    int cnt = _server.RefreshApps().Count;
                    _tray.ShowBalloonTip(2000, "NovaGPT", "Indexed " + cnt + " Windows apps.", ToolTipIcon.Info);
                });
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Exit NovaGPT", null, delegate {
                    _tray.Visible = false;
                    _ctx.ExitThread();
                });
                _tray.ContextMenuStrip = menu;
                _tray.DoubleClick += delegate { LaunchAppWindow(); };
                _tray.Visible = true;
                _tray.ShowBalloonTip(2400, "NovaGPT Desktop", "NovaDesk app launcher ready (" + _server.GetAppCount() + " apps indexed). Right-click this icon to exit.", ToolTipIcon.Info);

                LaunchAppWindow();
                Application.Run(_ctx);
            }
            finally
            {
                if (_server != null) _server.Stop();
                if (_tray != null) { _tray.Visible = false; _tray.Dispose(); }
                if (mutex != null && createdNew) { try { mutex.ReleaseMutex(); } catch { } mutex.Dispose(); }
            }
        }

        private static string FindAppBrowser()
        {
            string[] candidates = new string[]
            {
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Microsoft\Edge\Application\msedge.exe",
                @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                @"C:\Program Files (x86)\Google\Chrome\Application\chrome.exe",
                @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe"
            };
            foreach (string c in candidates)
            {
                if (File.Exists(c)) return c;
            }
            return null;
        }

        private static void LaunchAppWindow()
        {
            string url = _server.BaseUrl;
            string browser = FindAppBrowser();
            if (browser != null)
            {
                try
                {
                    string profileDir = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                        "NovaGPT", "AppProfile"
                    );
                    Directory.CreateDirectory(profileDir);
                    string arguments = "--app=\"" + url + "\" --user-data-dir=\"" + profileDir + "\" --window-size=1280,820 --no-first-run --disable-sync";
                    DateTime launchTime = DateTime.UtcNow;
                    _appProc = Process.Start(new ProcessStartInfo(browser, arguments) { UseShellExecute = false });
                    if (_appProc != null)
                    {
                        _appProc.EnableRaisingEvents = true;
                        _appProc.Exited += delegate {
                            // Only auto-exit if the dedicated app window stayed open at least 4s
                            if ((DateTime.UtcNow - launchTime).TotalSeconds >= 4.0)
                            {
                                try { _tray.Visible = false; } catch { }
                                try { _ctx.ExitThread(); } catch { }
                            }
                        };
                    }
                    return;
                }
                catch { }
            }
            try
            {
                Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
            }
            catch { }
        }
    }
}
