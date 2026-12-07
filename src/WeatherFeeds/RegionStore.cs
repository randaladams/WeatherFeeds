using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace WeatherFeeds;

/// <summary>
/// The coverage area (which counties the dashboard and collector cover). Where it comes from, first match wins:
///   1. the station's region.json on the share (WeatherFeeds.shared.json "regionFile"), read-only on workstations;
///   2. this PC's %LOCALAPPDATA%\WeatherFeeds\region.json, written by Settings → Coverage area;
///   3. the built-in default in wwwroot/counties.js (Memphis DMA).
/// Every save keeps the previous file in region-backups (newest 30).
///
/// File format: {"name", "office", "radars":[...], "counties":[{"id","st","name","fips","seat","lat","lon","radar"}], "updated"}.
/// </summary>
public sealed partial class RegionStore(string dataDir, SharedConfig? shared)
{
    public const string FileName = "region.json";
    const int KeepBackups = 30;

    public string LocalPath => Path.Combine(dataDir, FileName);
    public string BackupDir => Path.Combine(dataDir, "region-backups");
    /// <summary>The share's region file, if the shared config points at one that exists.</summary>
    public string? SharedPath => shared?.RegionFileFull is { Length: > 0 } p && File.Exists(p) ? p : null;

    public sealed record Loaded(JsonElement Region, string Name, bool Shared, string Path);

    [GeneratedRegex(@"^region-\d{8}-\d{6}\.json$")]
    private static partial Regex BackupName();

    /// <summary>The region in effect (shared, then local), or null for the built-in default.</summary>
    public Loaded? Load()
    {
        foreach (var (path, isShared) in new[] { (SharedPath, true), (LocalPath, false) })
        {
            if (path == null || !File.Exists(path)) continue;
            try
            {
                if (Validate(File.ReadAllText(path), out var root, out _)) return new(root, NameOf(root), isShared, path);
            }
            catch (IOException) { /* unreadable: fall through */ }
        }
        return null;
    }

    /// <summary>Saves this PC's region, backing up the previous one. Returns an error message, or null.</summary>
    public string? Save(string json)
    {
        if (!Validate(json, out _, out var error)) return error;
        Directory.CreateDirectory(dataDir);
        if (File.Exists(LocalPath))
        {
            Directory.CreateDirectory(BackupDir);
            File.Copy(LocalPath, Path.Combine(BackupDir, $"region-{DateTime.Now:yyyyMMdd-HHmmss}.json"), overwrite: true);
            foreach (var old in Directory.GetFiles(BackupDir, "region-*.json").OrderDescending().Skip(KeepBackups)) File.Delete(old);
        }
        var tmp = LocalPath + ".tmp";
        File.WriteAllText(tmp, json);
        File.Move(tmp, LocalPath, overwrite: true);
        return null;
    }

    /// <summary>Automatic backups, newest first: file name, when saved, region name, county count.</summary>
    public List<object> Backups()
    {
        var list = new List<object>();
        if (!Directory.Exists(BackupDir)) return list;
        foreach (var path in Directory.GetFiles(BackupDir, "region-*.json").OrderDescending())
        {
            try
            {
                if (!Validate(File.ReadAllText(path), out var root, out _)) continue;
                list.Add(new { file = Path.GetFileName(path), saved = File.GetLastWriteTime(path).ToString("o"),
                                name = NameOf(root), counties = root.GetProperty("counties").GetArrayLength() });
            }
            catch (IOException) { }
        }
        return list;
    }

    /// <summary>A backup's contents, only for names this store creates (no paths).</summary>
    public string? ReadBackup(string? file) =>
        file != null && BackupName().IsMatch(file) && File.Exists(Path.Combine(BackupDir, file))
            ? File.ReadAllText(Path.Combine(BackupDir, file)) : null;

    public static string NameOf(JsonElement region) =>
        region.TryGetProperty("name", out var n) && n.ValueKind == JsonValueKind.String && n.GetString() is { Length: > 0 } s ? s : "Coverage area";

    /// <summary>Checks the shape the dashboard and collector rely on.</summary>
    public static bool Validate(string json, out JsonElement root, out string error)
    {
        root = default;
        try
        {
            using var doc = JsonDocument.Parse(json, new JsonDocumentOptions { AllowTrailingCommas = true, CommentHandling = JsonCommentHandling.Skip });
            var r = doc.RootElement;
            if (r.ValueKind != JsonValueKind.Object || !r.TryGetProperty("counties", out var counties) || counties.ValueKind != JsonValueKind.Array)
            { error = "Not a WeatherFeeds coverage file (no \"counties\" list)."; return false; }
            if (counties.GetArrayLength() == 0) { error = "The coverage area has no counties."; return false; }
            int i = 0;
            foreach (var c in counties.EnumerateArray())
            {
                i++;
                bool ok = c.ValueKind == JsonValueKind.Object
                    && c.TryGetProperty("fips", out var f) && f.GetString() is { Length: 6 } fs && fs.All(char.IsAsciiDigit)
                    && c.TryGetProperty("st", out var st) && st.GetString() is { Length: 2 }
                    && c.TryGetProperty("name", out var nm) && nm.GetString() is { Length: > 0 }
                    && c.TryGetProperty("lat", out var la) && la.ValueKind == JsonValueKind.Number
                    && c.TryGetProperty("lon", out var lo) && lo.ValueKind == JsonValueKind.Number;
                if (!ok) { error = $"County #{i} is missing its state, name, 6-digit FIPS or location."; return false; }
            }
            root = r.Clone();
            error = "";
            return true;
        }
        catch (JsonException ex) { error = "The file isn't valid JSON: " + ex.Message; return false; }
    }

    /// <summary>The counties the collector covers: the share's region file if there is one, else the built-in default.</summary>
    public static List<JsonElement> CollectorCounties(SharedConfig? shared, out string source)
    {
        if (shared?.RegionFileFull is { Length: > 0 } p && File.Exists(p))
        {
            if (!Validate(File.ReadAllText(p), out var root, out var err)) throw new InvalidDataException($"{p}: {err}");
            source = p;
            return root.GetProperty("counties").EnumerateArray().ToList();
        }
        source = "built-in default";
        return DefaultRegion().GetProperty("counties").EnumerateArray().ToList();
    }

    /// <summary>The built-in region from the embedded counties.js (the JSON after "const DEFAULT_REGION =").</summary>
    public static JsonElement DefaultRegion()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("wwwroot/counties.js")
            ?? throw new InvalidOperationException("counties.js is missing from the build");
        var js = new StreamReader(stream).ReadToEnd();
        var start = js.IndexOf('=', js.IndexOf("const DEFAULT_REGION", StringComparison.Ordinal)) + 1;
        using var doc = JsonDocument.Parse(js[start..(js.LastIndexOf('}') + 1)]);
        return doc.RootElement.Clone();
    }

    /// <summary>Short fingerprint of a county list, so cached station lists notice a changed region.</summary>
    public static string Key(IEnumerable<JsonElement> counties) =>   // stable across runs (string.GetHashCode is not)
        Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(
            string.Join(",", counties.Select(c => c.GetProperty("fips").GetString()).Order()))))[..12];
}
