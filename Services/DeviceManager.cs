using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace HeckerA6.Services;

public record DeviceInfo(
    string ProductName,
    string Chip,
    string IosVersion,
    string Udid,
    ulong Ecid,
    string Mode);

public class DeviceManager
{
    public async Task<DeviceInfo?> FindAsync()
    {
        var udid = await Run("idevice_id", "-l");
        udid = udid?.Trim().Split('\n')[0]?.Trim();

        if (string.IsNullOrWhiteSpace(udid))
            return await FindDfuAsync();

        var product = (await Run("ideviceinfo", $"-u {udid} -k ProductType"))?.Trim() ?? "Unknown";
        var ios = (await Run("ideviceinfo", $"-u {udid} -k ProductVersion"))?.Trim() ?? "?";
        var ecidRaw = (await Run("ideviceinfo", $"-u {udid} -k UniqueChipID"))?.Trim();

        ulong ecid = 0;
        if (!string.IsNullOrWhiteSpace(ecidRaw))
        {
            var value = ecidRaw.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? ecidRaw[2..] : ecidRaw;

            ulong.TryParse(value, System.Globalization.NumberStyles.HexNumber, null, out ecid);
        }

        return new DeviceInfo(product, MapChip(product), ios, udid, ecid, "Normal");
    }

    public async Task<DeviceInfo?> FindDfuAsync()
    {
        var output = await Run("irecovery", "-q");

        if (string.IsNullOrWhiteSpace(output))
            return null;

        var cpid = Extract(output, "CPID");
        var ecidHex = Extract(output, "ECID");

        if (cpid == null && ecidHex == null)
            return null;

        ulong ecid = 0;
        if (!string.IsNullOrWhiteSpace(ecidHex))
        {
            var value = ecidHex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? ecidHex[2..] : ecidHex;

            ulong.TryParse(value, System.Globalization.NumberStyles.HexNumber, null, out ecid);
        }

        return new DeviceInfo(
            $"iPhone (DFU, CPID {cpid ?? "?"})",
            CpidToChip(cpid),
            "?",
            $"DFU-{ecidHex ?? "?"}",
            ecid,
            "DFU");
    }

    private static string? Extract(string text, string key)
    {
        foreach (var line in text.Split('\n'))
        {
            var value = line.Trim();
            if (value.StartsWith(key + ":", StringComparison.OrdinalIgnoreCase))
                return value[(key.Length + 1)..].Trim();
        }

        return null;
    }

    private static string CpidToChip(string? cpid)
    {
        var value = cpid?.Trim().ToUpperInvariant().Replace("0X", "");

        return value switch
        {
            "8940" => "A5",
            "8950" => "A6",
            "8955" => "A6X",
            _ => "Unknown"
        };
    }

    private static string MapChip(string product) => product switch
    {
        "iPhone4,1" => "A5",
        "iPad2,1" or "iPad2,2" or "iPad2,3" or "iPad2,4" or
        "iPad2,5" or "iPad2,6" or "iPad2,7" or "iPod5,1" => "A5",

        "iPhone5,1" or "iPhone5,2" or
        "iPhone5,3" or "iPhone5,4" => "A6",

        "iPad3,1" or "iPad3,2" or "iPad3,3" or
        "iPad3,4" or "iPad3,5" or "iPad3,6" => "A6X",

        _ => "Unknown"
    };

    private static string ResolveExe(string exe)
    {
        var local = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tools", exe);
        if (File.Exists(local)) return local;
        if (OperatingSystem.IsWindows())
        {
            var localExe = local + ".exe";
            if (File.Exists(localExe)) return localExe;
        }
        return exe;
    }

    private static async Task<string?> Run(string exe, string args)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = ResolveExe(exe),
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            })!;

            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            return process.ExitCode == 0 ? output : null;
        }
        catch
        {
            return null;
        }
    }
}
