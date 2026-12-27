using System.IO;
using FluentAssertions;
using NOVA.Clip.Core.Configuration;
using NOVA.Clip.Infrastructure.Notch;

namespace NOVA.Clip.Tests;

public class NotchProductivityTests : IDisposable
{
    private readonly string _tempDir;
    private readonly NotchProductivityService _service;

    public NotchProductivityTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), "NovaClipNotchTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_tempDir);
        _service = new NotchProductivityService(_tempDir);
    }

    [Fact]
    public void ParseReminderInput_ExtractsDayAndTimeHints()
    {
        var item = NotchProductivityService.ParseReminderInput("call mum tomorrow 6pm");
        item.Text.Should().Be("call mum");
        item.DueHint.Should().Be("Tomorrow 6PM");
        item.DueDate.Should().Be(DateTime.Today.AddDays(1));
        item.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void ParseReminderInput_ExtractsWeekdayHint()
    {
        var item = NotchProductivityService.ParseReminderInput("pay rent friday");
        item.Text.Should().Be("pay rent");
        item.DueHint.Should().Be("Friday");
    }

    [Fact]
    public void ParseReminderInput_UsesSelectedCalendarDateWhenNoKeyword()
    {
        var target = new DateTime(2026, 12, 31);
        var item = NotchProductivityService.ParseReminderInput("year end review 4pm", target);
        item.Text.Should().Be("year end review");
        item.DueDate.Should().Be(target);
        item.DueHint.Should().Contain("4PM");
    }

    [Fact]
    public void Reminders_PersistAcrossReload()
    {
        var reminder = NotchProductivityService.ParseReminderInput("submit report today 5pm");
        _service.SaveReminders([reminder]);
        var loaded = _service.LoadReminders();
        loaded.Should().HaveCount(1);
        loaded[0].Text.Should().Be("submit report");
        loaded[0].DueHint.Should().Be("Today 5PM");
    }

    [Fact]
    public void CreateShelfItem_ReadsFileMetadata()
    {
        string tempFile = Path.Combine(_tempDir, "sample.txt");
        File.WriteAllText(tempFile, "hello world");
        var item = NotchProductivityService.CreateShelfItem(tempFile);
        item.Should().NotBeNull();
        item!.FileName.Should().Be("sample.txt");
        item.IsDirectory.Should().BeFalse();
    }

    [Fact]
    public void AppSettings_VersionAndNotchDefaults_AreConfigured()
    {
        AppSettings.Version.Should().Be("1.1.0");
        var settings = new AppSettings();
        settings.NotchEnabled.Should().BeTrue();
        settings.NotchAutoCollapse.Should().BeTrue();
        settings.NotchOpenOnHover.Should().BeTrue();
        settings.NotchHideInFullscreen.Should().BeTrue();
        settings.NotchIdleStyle.Should().Be("Clock");
        settings.NotchShowCalendarTab.Should().BeTrue();
        settings.NotchShowDropDockTab.Should().BeTrue();
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, true);
        }
        catch { }
    }
}
