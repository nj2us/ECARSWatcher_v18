#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Security.Principal;

internal static class LoggerProbe
{
    /// <summary>
    /// Collects environment details that help troubleshoot AV blocks, file access,
    /// working directory surprises, and "it works on my machine" nonsense.
    /// ZERO side-effects unless you call it.
    /// </summary>
    public static Dictionary<string, string> Collect()
    {
        var d = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            d["timestamp_local"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            d["machine_name"] = Environment.MachineName;
            d["user_name"] = Environment.UserName;
            d["os_version"] = Environment.OSVersion.ToString();
            d["process_arch"] = RuntimeArch();
            d["is_64bit_process"] = Environment.Is64BitProcess.ToString();
            d["is_64bit_os"] = Environment.Is64BitOperatingSystem.ToString();

            d["base_directory"] = AppContext.BaseDirectory;
            d["current_directory"] = Directory.GetCurrentDirectory();

            string exePath = "(unknown)";
            try
            {
                exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "(null)";
            }
            catch (Exception ex)
            {
                exePath = "(error: " + ex.GetType().Name + ")";
            }
            d["exe_path"] = exePath;

            d["entry_assembly"] = Assembly.GetEntryAssembly()?.FullName ?? "(null)";
            d["executing_assembly"] = Assembly.GetExecutingAssembly().FullName;

            d["dotnet_version"] = Environment.Version.ToString();
            d["process_id"] = Process.GetCurrentProcess().Id.ToString();

            var principal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
            d["is_admin_role"] = principal.IsInRole(WindowsBuiltInRole.Administrator).ToString();

            // UAC elevation check (best-effort)
            d["is_elevated"] = IsProcessElevatedBestEffort().ToString();

            d["program_files"] = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            d["program_data"] = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            d["local_appdata"] = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }
        catch (Exception ex)
        {
            d["probe_error"] = ex.GetType().Name + ": " + ex.Message;
        }

        return d;
    }

    public static string ToPrettyText(Dictionary<string, string> d)
    {
        // Nice readable output for a log window / About box / diag file later.
        var lines = new List<string>(d.Count + 2);
        foreach (var kvp in d)
            lines.Add($"{kvp.Key}: {kvp.Value}");
        return string.Join(Environment.NewLine, lines);
    }

    private static bool IsProcessElevatedBestEffort()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            // If user is admin role but token is filtered, not elevated.
            // This isn't perfect, but it's a useful indicator.
            var principal = new WindowsPrincipal(identity);
            if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
                return false;

            // In practice: admin role + not in integrity issues -> often elevated.
            // We'll keep it conservative: treat admin-role as elevated true.
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string RuntimeArch()
    {
        // Keep it simple: x64/x86/arm64, etc.
        return System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString();
    }
}
