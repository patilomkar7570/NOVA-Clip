using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using NOVA.Clip.Core.Models;

namespace NOVA.Clip.Infrastructure.Notch;

public sealed class NotchProductivityService
{
    private readonly string _dataDir;
    private readonly string _notesPath;
    private readonly string _todosPath;
    private List<(string Name, string Path)>? _cachedApps;

    public NotchProductivityService(string? customDataDir = null)
    {
        _dataDir = customDataDir ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NOVA.Clip");
        Directory.CreateDirectory(_dataDir);
        _notesPath = Path.Combine(_dataDir, "notch-notes.txt");
        _todosPath = Path.Combine(_dataDir, "notch-todos.json");
    }

    public string LoadNotes()
    {
        try
        {
            return File.Exists(_notesPath) ? File.ReadAllText(_notesPath) : string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    public void SaveNotes(string content)
    {
        try
        {
            Directory.CreateDirectory(_dataDir);
            File.WriteAllText(_notesPath, content ?? string.Empty);
        }
        catch { }
    }

    public List<NotchTodoItem> LoadTodos()
    {
        try
        {
            if (!File.Exists(_todosPath)) return [];
            string json = File.ReadAllText(_todosPath);
            return JsonSerializer.Deserialize<List<NotchTodoItem>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveTodos(IEnumerable<NotchTodoItem> todos)
    {
        try
        {
            Directory.CreateDirectory(_dataDir);
            string json = JsonSerializer.Serialize(todos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_todosPath, json);
        }
        catch { }
    }

    public static NotchTodoItem ParseTodoInput(string rawInput)
    {
        string input = (rawInput ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(input))
        {
            return new NotchTodoItem { Text = string.Empty };
        }

        string dueHint = string.Empty;
        string cleaned = input;

        var dayMatch = Regex.Match(
            cleaned,
            @"\b(today|tomorrow|monday|tuesday|wednesday|thursday|friday|saturday|sunday)\b",
            RegexOptions.IgnoreCase);
        if (dayMatch.Success)
        {
            dueHint = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(dayMatch.Value.ToLowerInvariant());
            cleaned = (cleaned[..dayMatch.Index] + cleaned[(dayMatch.Index + dayMatch.Length)..]).Trim();
        }

        var timeMatch = Regex.Match(
            cleaned,
            @"\b(\d{1,2}(?::\d{2})?\s*(?:am|pm))\b",
            RegexOptions.IgnoreCase);
        if (timeMatch.Success)
        {
            string timeText = timeMatch.Groups[1].Value.ToUpperInvariant().Replace(" ", "");
            dueHint = string.IsNullOrEmpty(dueHint) ? timeText : $"{dueHint} {timeText}";
            cleaned = (cleaned[..timeMatch.Index] + cleaned[(timeMatch.Index + timeMatch.Length)..]).Trim();
        }

        cleaned = Regex.Replace(cleaned, @"\s{2,}", " ").Trim();
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            cleaned = input;
        }

        return new NotchTodoItem
        {
            Text = cleaned,
            DueHint = dueHint,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    public static bool TryEvaluateExpression(string query, out string resultText)
    {
        resultText = string.Empty;
        if (string.IsNullOrWhiteSpace(query)) return false;

        string trimmed = query.Trim();
        if (!Regex.IsMatch(trimmed, @"^[0-9\.\+\-\*\/\%\(\)\s]+$")) return false;
        if (!Regex.IsMatch(trimmed, @"[\+\-\*\/\%]")) return false;

        try
        {
            using var table = new DataTable();
            object? value = table.Compute(trimmed, null);
            if (value == null || value == DBNull.Value) return false;

            double numeric = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            if (double.IsNaN(numeric) || double.IsInfinity(numeric)) return false;

            resultText = Math.Abs(numeric - Math.Round(numeric)) < 1e-9
                ? Math.Round(numeric).ToString("N0", CultureInfo.InvariantCulture)
                : numeric.ToString("G10", CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<QuickLaunchResult> SearchQuickLaunch(string query)
    {
        var results = new List<QuickLaunchResult>();
        string q = (query ?? string.Empty).Trim();

        if (TryEvaluateExpression(q, out string calcResult))
        {
            results.Add(new QuickLaunchResult
            {
                Title = $"= {calcResult}",
                Subtitle = "Click or press Enter to copy calculation result",
                TargetPath = calcResult,
                Kind = "Calc"
            });
        }

        if ((q.Contains('\\') || q.Contains(':')) && (File.Exists(q) || Directory.Exists(q)))
        {
            results.Add(new QuickLaunchResult
            {
                Title = Path.GetFileName(q.TrimEnd('\\')) is { Length: > 0 } name ? name : q,
                Subtitle = $"Open path: {q}",
                TargetPath = q,
                Kind = "Path"
            });
        }

        var builtIns = new List<QuickLaunchResult>
        {
            new() { Title = "Windows Settings", Subtitle = "System settings", TargetPath = "ms-settings:", Kind = "Command" },
            new() { Title = "Task Manager", Subtitle = "View running apps & performance", TargetPath = "taskmgr.exe", Kind = "Command" },
            new() { Title = "Calculator", Subtitle = "Windows Calculator", TargetPath = "calc.exe", Kind = "Command" },
            new() { Title = "Notepad", Subtitle = "Plain text editor", TargetPath = "notepad.exe", Kind = "Command" },
            new() { Title = "Downloads Folder", Subtitle = "Open user Downloads", TargetPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"), Kind = "Path" },
            new() { Title = "Command Prompt", Subtitle = "Windows Terminal / cmd", TargetPath = "cmd.exe", Kind = "Command" },
            new() { Title = "Screen Snip", Subtitle = "Capture screenshot", TargetPath = "ms-screenclip:", Kind = "Command" }
        };

        EnsureAppIndex();

        if (string.IsNullOrEmpty(q))
        {
            results.AddRange(builtIns.Take(5));
            return results;
        }

        foreach (var item in builtIns)
        {
            if (item.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                item.Subtitle.Contains(q, StringComparison.OrdinalIgnoreCase))
            {
                results.Add(item);
            }
        }

        if (_cachedApps != null)
        {
            foreach (var (name, path) in _cachedApps)
            {
                if (name.Contains(q, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(new QuickLaunchResult
                    {
                        Title = name,
                        Subtitle = "Application",
                        TargetPath = path,
                        Kind = "App"
                    });
                    if (results.Count >= 10) break;
                }
            }
        }

        return results.Take(10).ToList();
    }

    public static void LaunchItem(QuickLaunchResult item)
    {
        if (item == null || string.IsNullOrWhiteSpace(item.TargetPath)) return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = item.TargetPath,
                UseShellExecute = true
            });
        }
        catch { }
    }

    private void EnsureAppIndex()
    {
        if (_cachedApps != null) return;

        var apps = new List<(string Name, string Path)>();
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu)
        };

        foreach (string root in roots)
        {
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root)) continue;
            try
            {
                foreach (string lnk in Directory.EnumerateFiles(root, "*.lnk", SearchOption.AllDirectories))
                {
                    string name = Path.GetFileNameWithoutExtension(lnk);
                    if (!name.Contains("Uninstall", StringComparison.OrdinalIgnoreCase))
                    {
                        apps.Add((name, lnk));
                    }
                }
            }
            catch { }
        }

        _cachedApps = apps
            .DistinctBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static NotchShelfItem? CreateShelfItem(string filePath)
    {
        try
        {
            if (File.Exists(filePath))
            {
                var info = new FileInfo(filePath);
                return new NotchShelfItem
                {
                    FilePath = filePath,
                    FileName = info.Name,
                    FileSizeDisplay = FormatBytes(info.Length),
                    IsDirectory = false
                };
            }

            if (Directory.Exists(filePath))
            {
                var dir = new DirectoryInfo(filePath);
                return new NotchShelfItem
                {
                    FilePath = filePath,
                    FileName = dir.Name,
                    FileSizeDisplay = "Folder",
                    IsDirectory = true
                };
            }
        }
        catch { }

        return null;
    }

    private static string FormatBytes(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:0.#} KB";
        return $"{bytes / (1024.0 * 1024.0):0.#} MB";
    }
}
