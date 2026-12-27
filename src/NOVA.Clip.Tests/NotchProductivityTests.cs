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
    public void ParseTodoInput_ExtractsDayAndTimeHints()
    {
        var item = NotchProductivityService.ParseTodoInput("call mum tomorrow 6pm");
        item.Text.Should().Be("call mum");
        item.DueHint.Should().Be("Tomorrow 6PM");
        item.IsCompleted.Should().BeFalse();
    }

    [Fact]
    public void ParseTodoInput_ExtractsWeekdayHint()
    {
        var item = NotchProductivityService.ParseTodoInput("pay rent friday");
        item.Text.Should().Be("pay rent");
        item.DueHint.Should().Be("Friday");
    }

    [Fact]
    public void TryEvaluateExpression_EvaluatesArithmeticCorrectly()
    {
        bool ok = NotchProductivityService.TryEvaluateExpression("(12 + 8) * 5", out string result);
        ok.Should().BeTrue();
        result.Should().Be("100");
    }

    [Fact]
    public void TryEvaluateExpression_RejectsPlainText()
    {
        bool ok = NotchProductivityService.TryEvaluateExpression("hello world", out _);
        ok.Should().BeFalse();
    }

    [Fact]
    public void NotesAndTodos_PersistAcrossReload()
    {
        _service.SaveNotes("Buy groceries\nShip v1.1.0");
        _service.LoadNotes().Should().Be("Buy groceries\nShip v1.1.0");

        var todo = NotchProductivityService.ParseTodoInput("submit report today 5pm");
        _service.SaveTodos([todo]);
        var loaded = _service.LoadTodos();
        loaded.Should().HaveCount(1);
        loaded[0].Text.Should().Be("submit report");
        loaded[0].DueHint.Should().Be("Today 5PM");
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
        settings.NotchShowMediaTab.Should().BeTrue();
        settings.NotchShowFileShelfTab.Should().BeTrue();
        settings.NotchShowControlsTab.Should().BeTrue();
        settings.NotchShowNotesTab.Should().BeTrue();
        settings.NotchShowSearchTab.Should().BeTrue();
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
