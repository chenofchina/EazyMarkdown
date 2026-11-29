using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace EazyMarkdownLauncher;

internal static class Program
{
    private const string PayloadVersion = "1.0.0";
    private const string ProductName = "EazyMarkdown";
    private const string Publisher = "Maoge Dev";
    private const string UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\EazyMarkdown";
    private const string InstallerMutexName = @"Local\EazyMarkdownInstaller";

    private const int Success = 0;
    private const int OtherFailure = 1;
    private const int DiskFull = 112;
    private const int UserCancelled = 1223;
    private const int InstallInProgress = 1618;
    private const int RestartRequired = 3010;
    private const int NetworkFailure = 12029;
    private const int PolicyRejected = 1260;

    [STAThread]
    private static int Main(string[] args)
    {
        var silent = args.Any(IsSilentSwitch);
        var uninstall = args.Any(IsUninstallSwitch);

        using var mutex = new Mutex(false, InstallerMutexName);
        if (!mutex.WaitOne(0))
        {
            ShowError(silent, "Another installation is already running.");
            return InstallInProgress;
        }

        try
        {
            var appRoot = GetInstallRoot(GetPayloadTag());
            if (uninstall)
            {
                Uninstall(appRoot);
                return Success;
            }

            EnsurePayload(appRoot);

            if (silent)
            {
                CreateShortcutsAndUninstallEntry(appRoot);
                return Success;
            }

            StartApp(appRoot, args);
            return Success;
        }
        catch (UnauthorizedAccessException ex)
        {
            ShowError(silent, "Access denied. " + ex.Message);
            return PolicyRejected;
        }
        catch (IOException ex) when (IsDiskFull(ex))
        {
            ShowError(silent, "Not enough disk space. " + ex.Message);
            return DiskFull;
        }
        catch (Exception ex)
        {
            ShowError(silent, "EazyMarkdown installation failed:\n" + ex.Message);
            return OtherFailure;
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }

    private static string GetInstallRoot(string payloadTag)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var overrideHome = Environment.GetEnvironmentVariable("EAZYMARKDOWN_HOME");
        var baseRoot = string.IsNullOrWhiteSpace(overrideHome)
            ? Path.Combine(localAppData, "EazyMarkdown")
            : overrideHome;
        return Path.Combine(baseRoot, $"app-{PayloadVersion}-{payloadTag}");
    }

    private static string GetPayloadTag()
    {
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("EazyMarkdown.Payload.zip")
            ?? throw new InvalidOperationException("Embedded application payload is missing.");

        var hash = SHA256.HashData(stream);
        return Convert.ToHexString(hash)[..12].ToLowerInvariant();
    }

    private static void EnsurePayload(string appRoot)
    {
        var appExe = Path.Combine(appRoot, "EazyMarkdown.exe");
        var readyMarker = Path.Combine(appRoot, ".ready");

        if (File.Exists(appExe) && File.Exists(readyMarker))
        {
            return;
        }

        var parent = Path.GetDirectoryName(appRoot)!;
        Directory.CreateDirectory(parent);

        var tempDir = Path.Combine(parent, $"extract-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("EazyMarkdown.Payload.zip")
                ?? throw new InvalidOperationException("Embedded application payload is missing.");

            ZipFile.ExtractToDirectory(stream, tempDir);
            File.WriteAllText(Path.Combine(tempDir, ".ready"), PayloadVersion);

            if (Directory.Exists(appRoot))
            {
                Directory.Delete(appRoot, recursive: true);
            }

            Directory.Move(tempDir, appRoot);
        }
        catch
        {
            try
            {
                Directory.Delete(tempDir, recursive: true);
            }
            catch
            {
            }

            throw;
        }
    }

    private static void StartApp(string appRoot, string[] args)
    {
        var appExe = Path.Combine(appRoot, "EazyMarkdown.exe");
        var startInfo = new ProcessStartInfo
        {
            FileName = appExe,
            WorkingDirectory = appRoot,
            UseShellExecute = false,
        };
        startInfo.Environment["MICROSOFT_WINDOWSAPPRUNTIME_BASE_DIRECTORY"] = appRoot;
        if (!string.IsNullOrWhiteSpace(Environment.ProcessPath))
        {
            startInfo.Environment["EAZYMARKDOWN_LAUNCHER_PATH"] = Environment.ProcessPath;
        }
        if (args.Length > 0)
        {
            startInfo.Arguments = string.Join(" ", args.Select(QuoteArgument));
        }

        Process.Start(startInfo);
    }

    private static void CreateShortcutsAndUninstallEntry(string appRoot)
    {
        var appExe = Path.Combine(appRoot, "EazyMarkdown.exe");
        var startMenu = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
        var shortcutPath = Path.Combine(startMenu, "EazyMarkdown.lnk");
        var uninstallScript = Path.Combine(appRoot, "uninstall.ps1");
        var uninstallCommand =
            $"powershell.exe -NoProfile -ExecutionPolicy Bypass -File \"{uninstallScript}\"";

        File.WriteAllText(uninstallScript, BuildUninstallScript(appRoot), new UTF8Encoding(false));

        using (var key = Registry.CurrentUser.CreateSubKey(UninstallKey, writable: true))
        {
            if (key is not null)
            {
                key.SetValue("DisplayName", ProductName);
                key.SetValue("DisplayVersion", PayloadVersion);
                key.SetValue("Publisher", Publisher);
                key.SetValue("InstallLocation", appRoot);
                key.SetValue("DisplayIcon", appExe + ",0");
                key.SetValue("UninstallString", uninstallCommand);
                key.SetValue("QuietUninstallString", uninstallCommand);
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }

        var script = new StringBuilder()
            .AppendLine("$ErrorActionPreference = 'Stop'")
            .AppendLine("$ws = New-Object -ComObject WScript.Shell")
            .Append("$s = $ws.CreateShortcut('")
            .Append(EscapePowerShellSingleQuoted(shortcutPath))
            .AppendLine("')")
            .Append("$s.TargetPath = '")
            .Append(EscapePowerShellSingleQuoted(appExe))
            .AppendLine("'")
            .Append("$s.WorkingDirectory = '")
            .Append(EscapePowerShellSingleQuoted(appRoot))
            .AppendLine("'")
            .Append("$s.IconLocation = '")
            .Append(EscapePowerShellSingleQuoted(appExe))
            .AppendLine(",0'")
            .AppendLine("$s.Description = 'EazyMarkdown by Maoge Dev'")
            .AppendLine("$s.Save()")
            .ToString();

        RunPowerShell(script);
    }

    private static string BuildUninstallScript(string appRoot)
    {
        var startMenuShortcut = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            "EazyMarkdown.lnk");
        var startupShortcut = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            "EazyMarkdown.lnk");
        var installParent = Path.GetDirectoryName(appRoot)!;

        return $$"""
            $ErrorActionPreference = 'SilentlyContinue'
            Get-Process -Name EazyMarkdown | Stop-Process -Force
            Remove-Item -LiteralPath '{{EscapePowerShellSingleQuoted(startMenuShortcut)}}' -Force
            Remove-Item -LiteralPath '{{EscapePowerShellSingleQuoted(startupShortcut)}}' -Force
            Remove-Item -LiteralPath 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\EazyMarkdown' -Recurse -Force
            Remove-ItemProperty -Path 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'EazyMarkdown' -Force
            Start-Process -FilePath 'cmd.exe' -ArgumentList '/c', 'timeout /t 2 /nobreak >nul & rmdir /s /q "{{EscapePowerShellSingleQuoted(installParent)}}"' -WindowStyle Hidden
            """;
    }

    private static void Uninstall(string appRoot)
    {
        var script = Path.Combine(appRoot, "uninstall.ps1");
        if (File.Exists(script))
        {
            RunPowerShell($"& '{EscapePowerShellSingleQuoted(script)}'");
            return;
        }

        // Fallback if the script is missing.
        var startMenuShortcut = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Programs),
            "EazyMarkdown.lnk");
        if (File.Exists(startMenuShortcut))
        {
            File.Delete(startMenuShortcut);
        }

        Registry.CurrentUser.DeleteSubKeyTree(UninstallKey, throwOnMissingSubKey: false);
        var parent = Path.GetDirectoryName(appRoot)!;
        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c timeout /t 2 /nobreak >nul & rmdir /s /q \"{parent}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
        });
    }

    private static void RunPowerShell(string script)
    {
        var encoded = Convert.ToBase64String(Encoding.Unicode.GetBytes(script));
        var startInfo = new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments = $"-NoProfile -NonInteractive -ExecutionPolicy Bypass -EncodedCommand {encoded}",
            UseShellExecute = false,
            CreateNoWindow = true,
            WindowStyle = ProcessWindowStyle.Hidden,
        };

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException("Unable to start PowerShell.");
        if (!process.WaitForExit(30000))
        {
            try { process.Kill(entireProcessTree: true); } catch { }
            throw new TimeoutException("PowerShell did not finish in time.");
        }

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"PowerShell failed with exit code {process.ExitCode}.");
        }
    }

    private static bool IsSilentSwitch(string argument)
    {
        return argument.Equals("/S", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("/s", StringComparison.Ordinal) ||
               argument.Equals("/silent", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("/verysilent", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("--silent", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("/qn", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsUninstallSwitch(string argument)
    {
        return argument.Equals("/U", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("/uninstall", StringComparison.OrdinalIgnoreCase) ||
               argument.Equals("--uninstall", StringComparison.OrdinalIgnoreCase);
    }

    private static string QuoteArgument(string argument)
    {
        if (string.IsNullOrEmpty(argument))
        {
            return "\"\"";
        }

        return argument.Contains(' ') || argument.Contains('\t')
            ? "\"" + argument.Replace("\"", "\\\"") + "\""
            : argument;
    }

    private static string EscapePowerShellSingleQuoted(string value)
    {
        return value.Replace("'", "''");
    }

    private static bool IsDiskFull(IOException exception)
    {
        var code = exception.HResult & 0xFFFF;
        return code == 0x70 || code == 0x27;
    }

    private static void ShowError(bool silent, string message)
    {
        if (silent)
        {
            return;
        }

        MessageBoxW(IntPtr.Zero, message, "EazyMarkdown", 0x00000010);
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBoxW(
        IntPtr hWnd,
        string text,
        string caption,
        uint type);
}