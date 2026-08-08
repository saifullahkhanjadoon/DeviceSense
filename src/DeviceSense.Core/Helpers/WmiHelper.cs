using System.Management;

namespace DeviceSense.Core.Helpers;

public static class WmiHelper
{
    public static IEnumerable<ManagementObject> Query(string query, string scope = @"\\.\root\cimv2")
    {
        var objects = new List<ManagementObject>();

        try
        {
            using var searcher = new ManagementObjectSearcher(new ManagementScope(scope), new ObjectQuery(query));
            foreach (ManagementObject obj in searcher.Get())
            {
                objects.Add(obj);
            }
        }
        catch
        {
            // Suppress WMI errors so the dashboard can continue with fallback/demo values.
        }

        return objects;
    }

    public static T? GetValue<T>(ManagementObject obj, string property)
    {
        try
        {
            var val = obj[property];
            if (val == null) return default;
            return (T)Convert.ChangeType(val, typeof(T));
        }
        catch { return default; }
    }

    public static string GetString(ManagementObject obj, string property)
        => GetValue<string>(obj, property) ?? string.Empty;

    public static uint GetUInt(ManagementObject obj, string property)
        => GetValue<uint>(obj, property);

    public static ulong GetULong(ManagementObject obj, string property)
        => GetValue<ulong>(obj, property);

    public static bool GetBool(ManagementObject obj, string property)
        => GetValue<bool>(obj, property);
}