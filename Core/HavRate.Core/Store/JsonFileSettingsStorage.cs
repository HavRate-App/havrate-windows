using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace HavRate.Core.Store;

/// <summary>
/// Thread-safe, atomic local JSON file settings storage.
/// Works seamlessly across Unpackaged Windows apps, MSIX sandboxed LocalAppData, WPF, and WinForms.
/// </summary>
public sealed class JsonFileSettingsStorage : ISettingsStorage
{
    private readonly string _filePath;
    private readonly object _syncRoot = new object();
    private readonly Dictionary<string, string> _values;

    public string FilePath => _filePath;

    public JsonFileSettingsStorage(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _values = LoadFromDisk(_filePath);
    }

    public string? GetString(string key)
    {
        lock (_syncRoot)
        {
            return _values.TryGetValue(key, out string? value) ? value : null;
        }
    }

    public void SetString(string key, string value)
    {
        lock (_syncRoot)
        {
            _values[key] = value ?? string.Empty;
            SaveToDisk();
        }
    }

    public bool? GetBool(string key)
    {
        string? raw = GetString(key);
        if (raw == null) return null;
        return bool.TryParse(raw, out bool parsed) ? parsed : (bool?)null;
    }

    public void SetBool(string key, bool value)
    {
        SetString(key, value ? "true" : "false");
    }

    public int? GetInt(string key)
    {
        string? raw = GetString(key);
        if (raw == null) return null;
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : (int?)null;
    }

    public void SetInt(string key, int value)
    {
        SetString(key, value.ToString(CultureInfo.InvariantCulture));
    }

    private static Dictionary<string, string> LoadFromDisk(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return new Dictionary<string, string>(StringComparer.Ordinal);
            }
            string json = File.ReadAllText(path, Encoding.UTF8);
            return SimpleJson.DeserializeStringDictionary(json);
        }
        catch
        {
            return new Dictionary<string, string>(StringComparer.Ordinal);
        }
    }

    private void SaveToDisk()
    {
        try
        {
            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir!);
            }

            string json = SimpleJson.SerializeStringDictionary(_values);
            string tempPath = _filePath + ".tmp";
            File.WriteAllText(tempPath, json, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            if (File.Exists(_filePath))
            {
                File.Copy(tempPath, _filePath, overwrite: true);
                File.Delete(tempPath);
            }
            else
            {
                File.Move(tempPath, _filePath);
            }
        }
        catch
        {
            // Never crash UI on disk persistence errors.
        }
    }
}
