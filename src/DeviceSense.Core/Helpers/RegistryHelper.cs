using Microsoft.Win32;

namespace DeviceSense.Core.Helpers;

public static class RegistryHelper
{
    public static string? GetValue(RegistryHive hive, string keyPath, string valueName)
    {
        try
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = root.OpenSubKey(keyPath);
            return key?.GetValue(valueName)?.ToString();
        }
        catch { return null; }
    }

    public static IEnumerable<string> GetSubKeyNames(RegistryHive hive, string keyPath)
    {
        try
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = root.OpenSubKey(keyPath);
            return key?.GetSubKeyNames() ?? Array.Empty<string>();
        }
        catch { return Array.Empty<string>(); }
    }

    public static Dictionary<string, object?> GetKeyValues(RegistryHive hive, string keyPath)
    {
        var result = new Dictionary<string, object?>();
        try
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = root.OpenSubKey(keyPath);
            if (key == null) return result;
            foreach (var name in key.GetValueNames())
                result[name] = key.GetValue(name);
        }
        catch { }
        return result;
    }

    public static void SetValue(RegistryHive hive, string keyPath, string valueName, object value)
    {
        try
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = root.CreateSubKey(keyPath, true);
            key?.SetValue(valueName, value);
        }
        catch { }
    }

    public static void DeleteValue(RegistryHive hive, string keyPath, string valueName)
    {
        try
        {
            using var root = RegistryKey.OpenBaseKey(hive, RegistryView.Registry64);
            using var key = root.OpenSubKey(keyPath, true);
            key?.DeleteValue(valueName, false);
        }
        catch { }
    }
}
