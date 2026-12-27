namespace NOVA.Clip.Core.Models;

public sealed class NotchTodoItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Text { get; set; } = string.Empty;
    public string DueHint { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public sealed class NotchShelfItem
{
    public string FilePath { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FileSizeDisplay { get; set; } = string.Empty;
    public bool IsDirectory { get; set; }
}

public sealed class QuickLaunchResult
{
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string TargetPath { get; set; } = string.Empty;
    public string Kind { get; set; } = "App"; // "Calc", "App", "Command", "Path"
}

public sealed class MediaPlaybackInfo
{
    public string Title { get; set; } = "Nothing Playing";
    public string Subtitle { get; set; } = "Play audio in Spotify, browser, or media player";
    public bool IsActive { get; set; }
    public string SourceApp { get; set; } = string.Empty;
}
