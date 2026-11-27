using System;
using System.Collections.Generic;
using System.Globalization;

namespace HavRate.Core.Store;

public interface ISettingsStorage
{
    string? GetString(string key);
    void SetString(string key, string value);
    bool? GetBool(string key);
    void SetBool(string key, bool value);
    int? GetInt(string key);
    void SetInt(string key, int value);
}

public sealed class InMemorySettingsStorage : ISettingsStorage
{
    private readonly Dictionary<string, string> _data = new Dictionary<string, string>(StringComparer.Ordinal);

    public string? GetString(string key) => _data.TryGetValue(key, out string? value) ? value : null;

    public void SetString(string key, string value) => _data[key] = value ?? string.Empty;

    public bool? GetBool(string key)
    {
        if (!_data.TryGetValue(key, out string? raw)) return null;
        return bool.TryParse(raw, out bool parsed) ? parsed : (bool?)null;
    }

    public void SetBool(string key, bool value) => _data[key] = value ? "true" : "false";

    public int? GetInt(string key)
    {
        if (!_data.TryGetValue(key, out string? raw)) return null;
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : (int?)null;
    }

    public void SetInt(string key, int value) => _data[key] = value.ToString(CultureInfo.InvariantCulture);
}
