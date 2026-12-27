using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using NOVA.Clip.Core.Models;

namespace NOVA.Clip.Infrastructure.Notch;

public sealed class NotchProductivityService
{
    private readonly string _dataDir;
    private readonly string _remindersPath;

    public NotchProductivityService(string? customDataDir = null)
    {
        _dataDir = customDataDir ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NOVA.Clip");
        Directory.CreateDirectory(_dataDir);
        _remindersPath = Path.Combine(_dataDir, "notch-reminders.json");
    }

    public List<NotchReminderItem> LoadReminders()
    {
        try
        {
            if (!File.Exists(_remindersPath)) return [];
            string json = File.ReadAllText(_remindersPath);
            return JsonSerializer.Deserialize<List<NotchReminderItem>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    public void SaveReminders(IEnumerable<NotchReminderItem> reminders)
    {
        try
        {
            Directory.CreateDirectory(_dataDir);
            string json = JsonSerializer.Serialize(reminders, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_remindersPath, json);
        }
        catch { }
    }

    public static NotchReminderItem ParseReminderInput(string rawInput, DateTime? selectedDate = null)
    {
        string input = (rawInput ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(input))
        {
            return new NotchReminderItem { Text = string.Empty };
        }

        string dueHint = string.Empty;
        DateTime? resolvedDate = selectedDate?.Date;
        string cleaned = input;

        var dayMatch = Regex.Match(
            cleaned,
            @"\b(today|tomorrow|monday|tuesday|wednesday|thursday|friday|saturday|sunday)\b",
            RegexOptions.IgnoreCase);
        if (dayMatch.Success)
        {
            string word = dayMatch.Value.ToLowerInvariant();
            dueHint = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(word);
            resolvedDate = word switch
            {
                "today" => DateTime.Today,
                "tomorrow" => DateTime.Today.AddDays(1),
                _ => NextWeekday(DateTime.Today, word)
            };
            cleaned = (cleaned[..dayMatch.Index] + cleaned[(dayMatch.Index + dayMatch.Length)..]).Trim();
        }
        else if (resolvedDate.HasValue)
        {
            dueHint = resolvedDate.Value.ToString("MMM d");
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

        return new NotchReminderItem
        {
            Text = cleaned,
            DueHint = dueHint,
            DueDate = resolvedDate,
            IsCompleted = false,
            CreatedAt = DateTime.UtcNow
        };
    }

    private static DateTime NextWeekday(DateTime from, string dayName)
    {
        if (!Enum.TryParse<DayOfWeek>(dayName, true, out var target))
            return from;

        int daysUntil = ((int)target - (int)from.DayOfWeek + 7) % 7;
        if (daysUntil == 0) daysUntil = 7;
        return from.AddDays(daysUntil);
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
