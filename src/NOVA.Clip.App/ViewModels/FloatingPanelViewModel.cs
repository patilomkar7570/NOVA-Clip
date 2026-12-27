using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NOVA.Clip.Core.Configuration;
using NOVA.Clip.Core.Interfaces;
using NOVA.Clip.Core.Models;
using NOVA.Clip.Infrastructure.Notch;
using NOVA.Clip.Infrastructure.Windows;

namespace NOVA.Clip.App.ViewModels;

public partial class FloatingPanelViewModel : ObservableObject
{
    private readonly IClipRepository _repository;
    private readonly IClipboardService _clipboardService;
    private readonly IInputSimulator _inputSimulator;
    private readonly Action _openMainWindow;
    private readonly Action<ItemCardViewModel> _addToQueue;
    private readonly Action _openSettings;
    private readonly IPhoneSyncServer? _phoneSyncServer;
    private readonly AppSettings _settings;
    private readonly NotchProductivityService _productivityService;
    private readonly SystemControlsService _systemControls;

    public string PhoneSyncUrl => _phoneSyncServer?.ServerUrl ?? "http://localhost:5892";
    public string PhoneSyncHint => $"Open on phone: {PhoneSyncUrl}";

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _selectedFilter = "All"; // "All", "Favorites", "Text", "Links", "Images", "Files"

    [ObservableProperty]
    private int _selectedIndex = 0;

    [ObservableProperty]
    private ItemCardViewModel? _selectedItem;

    [ObservableProperty]
    private bool _isLoading;

    // Dynamic Notch State
    [ObservableProperty]
    private bool _isExpanded = true;

    [ObservableProperty]
    private string _activeTab = "Clips"; // "Clips", "Media", "Shelf", "Controls", "Notes", "Search"

    [ObservableProperty]
    private string _clockText = DateTime.Now.ToString("HH:mm");

    [ObservableProperty]
    private MediaPlaybackInfo _mediaInfo = new();

    [ObservableProperty]
    private string _notesText = string.Empty;

    [ObservableProperty]
    private string _todoInput = string.Empty;

    [ObservableProperty]
    private string _quickSearchQuery = string.Empty;

    [ObservableProperty]
    private string _notchStatusBanner = string.Empty;

    public bool ShowMediaTab => _settings.NotchShowMediaTab;
    public bool ShowFileShelfTab => _settings.NotchShowFileShelfTab;
    public bool ShowControlsTab => _settings.NotchShowControlsTab;
    public bool ShowNotesTab => _settings.NotchShowNotesTab;
    public bool ShowSearchTab => _settings.NotchShowSearchTab;

    public ObservableCollection<ItemCardViewModel> Items { get; } = [];
    public ObservableCollection<ItemCardViewModel> RecentSlots { get; } = [];
    public ObservableCollection<NotchShelfItem> ShelfItems { get; } = [];
    public ObservableCollection<NotchTodoItem> Todos { get; } = [];
    public ObservableCollection<QuickLaunchResult> QuickSearchResults { get; } = [];

    public event Action? CloseRequested;
    public event Action<string, string>? NotificationRequested;

    public FloatingPanelViewModel(
        IClipRepository repository,
        IClipboardService clipboardService,
        IInputSimulator inputSimulator,
        Action openMainWindow,
        Action<ItemCardViewModel> addToQueue,
        Action openSettings,
        IPhoneSyncServer? phoneSyncServer = null,
        AppSettings? settings = null,
        NotchProductivityService? productivityService = null,
        SystemControlsService? systemControls = null)
    {
        _repository = repository;
        _clipboardService = clipboardService;
        _inputSimulator = inputSimulator;
        _openMainWindow = openMainWindow;
        _addToQueue = addToQueue;
        _openSettings = openSettings;
        _phoneSyncServer = phoneSyncServer;
        _settings = settings ?? new AppSettings();
        _productivityService = productivityService ?? new NotchProductivityService();
        _systemControls = systemControls ?? new SystemControlsService();

        _notesText = _productivityService.LoadNotes();
        foreach (var t in _productivityService.LoadTodos())
        {
            Todos.Add(t);
        }

        RefreshQuickSearch();
        _clipboardService.ItemCaptured += item => System.Windows.Application.Current?.Dispatcher.InvokeAsync(() => LoadItemsAsync());
    }

    partial void OnNotesTextChanged(string value)
    {
        _productivityService.SaveNotes(value);
    }

    partial void OnQuickSearchQueryChanged(string value)
    {
        RefreshQuickSearch();
    }

    public void RefreshDynamicState()
    {
        ClockText = _settings.NotchShowClockDate
            ? DateTime.Now.ToString("ddd, MMM d · HH:mm")
            : DateTime.Now.ToString("HH:mm");

        MediaInfo = _systemControls.GetCurrentMediaInfo();
        OnPropertyChanged(nameof(ShowMediaTab));
        OnPropertyChanged(nameof(ShowFileShelfTab));
        OnPropertyChanged(nameof(ShowControlsTab));
        OnPropertyChanged(nameof(ShowNotesTab));
        OnPropertyChanged(nameof(ShowSearchTab));
    }

    private void RefreshQuickSearch()
    {
        QuickSearchResults.Clear();
        foreach (var r in _productivityService.SearchQuickLaunch(QuickSearchQuery))
        {
            QuickSearchResults.Add(r);
        }
    }

    partial void OnSearchQueryChanged(string value)
    {
        _ = LoadItemsAsync();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        _ = LoadItemsAsync();
    }

    [RelayCommand]
    public async Task LoadItemsAsync()
    {
        IsLoading = true;
        try
        {
            IReadOnlyList<ClipItem> results;

            if (SelectedFilter == "Favorites")
            {
                if (string.IsNullOrWhiteSpace(SearchQuery))
                {
                    results = await _repository.GetFavoritesAsync(limit: 50);
                }
                else
                {
                    var matches = await _repository.SearchItemsAsync(SearchQuery, limit: 100);
                    results = matches.Where(m => m.IsFavorite).Take(50).ToList();
                }
            }
            else
            {
                ClipContentType? type = SelectedFilter switch
                {
                    "Text" => ClipContentType.Text,
                    "Links" => ClipContentType.Link,
                    "Images" => ClipContentType.Image,
                    "Files" => ClipContentType.Files,
                    _ => null
                };

                if (string.IsNullOrWhiteSpace(SearchQuery))
                {
                    results = type.HasValue
                        ? await _repository.GetItemsByTypeAsync(type.Value, limit: 50)
                        : await _repository.GetAllItemsAsync(limit: 50);
                }
                else
                {
                    results = await _repository.SearchItemsAsync(SearchQuery, type, limit: 50);
                }
            }

            Items.Clear();
            foreach (var item in results)
            {
                Items.Add(new ItemCardViewModel(
                    item,
                    _clipboardService,
                    _repository,
                    onDeleted: card => Items.Remove(card),
                    onAddToQueue: card => _addToQueue(card),
                    onViewDetails: null,
                    phoneSyncServer: _phoneSyncServer));
            }

            RecentSlots.Clear();
            for (int i = 0; i < 4; i++)
            {
                if (i < Items.Count)
                {
                    var card = Items[i];
                    card.SlotNumber = i + 1;
                    card.IsEmptySlot = false;
                    RecentSlots.Add(card);
                }
                else
                {
                    RecentSlots.Add(ItemCardViewModel.CreateEmptySlot(i + 1));
                }
            }

            if (Items.Count > 0)
            {
                SelectedIndex = 0;
                SelectedItem = Items[0];
            }
            else
            {
                SelectedIndex = -1;
                SelectedItem = null;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task SlotClickedAsync(ItemCardViewModel? card)
    {
        if (card == null || card.IsEmptySlot) return;

        bool copied = await _clipboardService.RestoreToClipboardAsync(card.Model);
        if (copied)
        {
            await _repository.UpdateLastUsedAsync(card.Id);
            card.IsCopied = true;
            _phoneSyncServer?.PushTextFromPc(card.Title, card.TypeLabel, "Top Island");
            await Task.Delay(350);
            card.IsCopied = false;
            CloseRequested?.Invoke();
            NotificationRequested?.Invoke("Copied", card.Title);
        }
    }

    public void MoveSelectionUp()
    {
        if (Items.Count == 0) return;
        if (SelectedIndex > 0)
        {
            SelectedIndex--;
            SelectedItem = Items[SelectedIndex];
        }
    }

    public void MoveSelectionDown()
    {
        if (Items.Count == 0) return;
        if (SelectedIndex < Items.Count - 1)
        {
            SelectedIndex++;
            SelectedItem = Items[SelectedIndex];
        }
    }

    [RelayCommand]
    public async Task PasteSelectedItemAsync()
    {
        if (SelectedItem != null)
        {
            await PasteItemAsync(SelectedItem, IntPtr.Zero);
        }
    }

    public async Task PasteItemAsync(ItemCardViewModel? card, IntPtr targetHwnd)
    {
        var targetCard = card ?? SelectedItem;
        if (targetCard == null) return;

        CloseRequested?.Invoke();

        bool copied = await _clipboardService.RestoreToClipboardAsync(targetCard.Model);
        if (copied)
        {
            await _repository.UpdateLastUsedAsync(targetCard.Id);
            if (targetHwnd != IntPtr.Zero)
            {
                await _inputSimulator.SimulatePasteAsync(targetHwnd);
            }
        }
    }

    [RelayCommand]
    public async Task CopyItemAsync(ItemCardViewModel? card)
    {
        var targetCard = card ?? SelectedItem;
        if (targetCard == null) return;

        bool copied = await _clipboardService.RestoreToClipboardAsync(targetCard.Model);
        if (copied)
        {
            await _repository.UpdateLastUsedAsync(targetCard.Id);
            CloseRequested?.Invoke();
            NotificationRequested?.Invoke("Copied", targetCard.Title);
        }
    }

    [RelayCommand]
    public void OpenFullApp()
    {
        CloseRequested?.Invoke();
        _openMainWindow();
    }

    [RelayCommand]
    public void OpenPhoneSync()
    {
        if (RecentSlots.Count > 0 && !RecentSlots[0].IsEmptySlot && !string.IsNullOrWhiteSpace(RecentSlots[0].Title))
        {
            _phoneSyncServer?.PushTextFromPc(RecentSlots[0].Title, RecentSlots[0].TypeLabel, "Top Island");
        }

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo
            {
                FileName = PhoneSyncUrl,
                UseShellExecute = true
            };
            System.Diagnostics.Process.Start(psi);
        }
        catch { }

        NotificationRequested?.Invoke("Phone Sync", $"Two-Way Sync active! Open on phone: {PhoneSyncUrl}");
    }

    [RelayCommand]
    public void OpenSettings()
    {
        CloseRequested?.Invoke();
        _openSettings();
    }

    [RelayCommand]
    public void AddToQueue(ItemCardViewModel? card)
    {
        var target = card ?? SelectedItem;
        if (target != null)
        {
            _addToQueue(target);
            NotificationRequested?.Invoke("Added to Queue", target.Title);
        }
    }

    [RelayCommand]
    public void SelectTab(string tabName)
    {
        if (!string.IsNullOrWhiteSpace(tabName))
        {
            ActiveTab = tabName;
            if (tabName == "Search")
            {
                RefreshQuickSearch();
            }
            else if (tabName == "Media")
            {
                MediaInfo = _systemControls.GetCurrentMediaInfo();
            }
        }
    }

    [RelayCommand]
    public void MediaPlayPause() => _systemControls.MediaPlayPause();

    [RelayCommand]
    public void MediaNext() => _systemControls.MediaNext();

    [RelayCommand]
    public void MediaPrevious() => _systemControls.MediaPrevious();

    [RelayCommand]
    public void VolumeUp()
    {
        _systemControls.VolumeUp();
        NotchStatusBanner = "Volume +";
    }

    [RelayCommand]
    public void VolumeDown()
    {
        _systemControls.VolumeDown();
        NotchStatusBanner = "Volume -";
    }

    [RelayCommand]
    public void VolumeMute()
    {
        _systemControls.VolumeMuteToggle();
        NotchStatusBanner = "Mute toggled";
    }

    [RelayCommand]
    public void ScreenSnip() => _systemControls.TriggerScreenSnip();

    [RelayCommand]
    public void OpenDownloads() => _systemControls.OpenDownloadsFolder();

    [RelayCommand]
    public void OpenWindowsSettings(string uri) => _systemControls.OpenWindowsSettings(string.IsNullOrWhiteSpace(uri) ? "ms-settings:" : uri);

    [RelayCommand]
    public void CopyPhoneSyncUrl()
    {
        try
        {
            System.Windows.Clipboard.SetText(PhoneSyncUrl);
            NotchStatusBanner = "Phone Sync URL copied!";
        }
        catch { }
    }

    public void AddShelfFiles(string[] paths)
    {
        if (paths == null) return;
        foreach (string p in paths)
        {
            if (ShelfItems.Any(s => string.Equals(s.FilePath, p, StringComparison.OrdinalIgnoreCase))) continue;
            var item = NotchProductivityService.CreateShelfItem(p);
            if (item != null)
            {
                ShelfItems.Add(item);
            }
        }
    }

    [RelayCommand]
    public void RemoveShelfItem(NotchShelfItem? item)
    {
        if (item != null) ShelfItems.Remove(item);
    }

    [RelayCommand]
    public void ClearShelf() => ShelfItems.Clear();

    [RelayCommand]
    public void OpenShelfItem(NotchShelfItem? item)
    {
        if (item == null || string.IsNullOrWhiteSpace(item.FilePath)) return;
        try
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = item.FilePath,
                UseShellExecute = true
            });
        }
        catch { }
    }

    [RelayCommand]
    public void AddTodo()
    {
        if (string.IsNullOrWhiteSpace(TodoInput)) return;
        var parsed = NotchProductivityService.ParseTodoInput(TodoInput);
        if (string.IsNullOrWhiteSpace(parsed.Text)) return;
        Todos.Insert(0, parsed);
        TodoInput = string.Empty;
        _productivityService.SaveTodos(Todos);
    }

    [RelayCommand]
    public void ToggleTodo(NotchTodoItem? item)
    {
        if (item == null) return;
        item.IsCompleted = !item.IsCompleted;
        _productivityService.SaveTodos(Todos);
        // Refresh collection item binding
        int idx = Todos.IndexOf(item);
        if (idx >= 0)
        {
            Todos.RemoveAt(idx);
            Todos.Insert(idx, item);
        }
    }

    [RelayCommand]
    public void RemoveTodo(NotchTodoItem? item)
    {
        if (item == null) return;
        Todos.Remove(item);
        _productivityService.SaveTodos(Todos);
    }

    [RelayCommand]
    public void ExecuteQuickLaunch(QuickLaunchResult? item)
    {
        if (item == null) return;
        if (item.Kind == "Calc")
        {
            try
            {
                System.Windows.Clipboard.SetText(item.TargetPath);
                NotchStatusBanner = $"Copied {item.TargetPath}";
            }
            catch { }
            return;
        }

        NotchProductivityService.LaunchItem(item);
        if (_settings.NotchAutoCollapse)
        {
            IsExpanded = false;
        }
    }
}
