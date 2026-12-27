using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using NOVA.Clip.App.ViewModels;
using NOVA.Clip.Core.Configuration;
using NOVA.Clip.Core.Interfaces;
using NOVA.Clip.Core.Models;
using NOVA.Clip.Infrastructure.Windows;

namespace NOVA.Clip.App.Views;

public partial class FloatingPanelWindow : Window
{
    private readonly FloatingPanelViewModel _viewModel;
    private readonly AppSettings _settings;
    private readonly SystemControlsService _systemControls;
    private readonly DispatcherTimer _clockTimer;
    private readonly DispatcherTimer _collapseTimer;

    private IntPtr _targetWindowHwnd = IntPtr.Zero;
    private Point _dragStartPoint;
    private ItemCardViewModel? _draggedCard;
    private NotchShelfItem? _draggedShelfItem;
    private bool _hasDragged;

    public FloatingPanelWindow(
        FloatingPanelViewModel viewModel,
        AppSettings settings,
        SystemControlsService? systemControls = null)
    {
        _viewModel = viewModel;
        _settings = settings;
        _systemControls = systemControls ?? new SystemControlsService();
        DataContext = _viewModel;
        InitializeComponent();

        _viewModel.CloseRequested += () =>
        {
            if (_settings.NotchAutoCollapse)
            {
                CollapseNotch();
            }
            else
            {
                Hide();
            }
        };

        _viewModel.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(FloatingPanelViewModel.IsExpanded) ||
                e.PropertyName == nameof(FloatingPanelViewModel.ActiveTab))
            {
                Dispatcher.InvokeAsync(RestoreWindowPosition);
            }
        };

        _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _clockTimer.Tick += (s, e) =>
        {
            _viewModel.RefreshDynamicState();
            UpdateIdleAndFullscreenState();
        };
        _clockTimer.Start();

        _collapseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(450) };
        _collapseTimer.Tick += (s, e) =>
        {
            _collapseTimer.Stop();
            if (_settings.NotchAutoCollapse && !IsMouseOver && !IsKeyboardFocusWithin)
            {
                CollapseNotch();
            }
        };

        Loaded += (s, e) =>
        {
            _viewModel.IsExpanded = !_settings.NotchAutoCollapse;
            _viewModel.RefreshDynamicState();
            RestoreWindowPosition();
            _ = _viewModel.LoadItemsAsync();
        };

        Closing += (s, e) =>
        {
            e.Cancel = true;
            Hide();
        };
    }

    public void ShowPanel(IntPtr previousForegroundHwnd, string? initialTab = null)
    {
        _targetWindowHwnd = previousForegroundHwnd;
        if (!string.IsNullOrWhiteSpace(initialTab))
        {
            _viewModel.SelectTab(initialTab);
        }

        ExpandNotch();
        Show();
        Activate();
        _ = _viewModel.LoadItemsAsync();

        if (initialTab == "Search")
        {
            Dispatcher.InvokeAsync(() => QuickSearchBox.Focus(), DispatcherPriority.Input);
        }
    }

    public void ApplySettingsLive()
    {
        _viewModel.RefreshDynamicState();
        if (!_settings.NotchEnabled)
        {
            Hide();
            return;
        }

        if (!_settings.NotchAutoCollapse)
        {
            _viewModel.IsExpanded = true;
        }

        UpdateIdleAndFullscreenState();
        RestoreWindowPosition();
        if (!IsVisible) Show();
    }

    private void ExpandNotch()
    {
        _collapseTimer.Stop();
        _viewModel.RefreshDynamicState();
        _viewModel.IsExpanded = true;
        RestoreWindowPosition();
    }

    private void CollapseNotch()
    {
        _collapseTimer.Stop();
        _viewModel.IsExpanded = false;
        RestoreWindowPosition();
    }

    private void UpdateIdleAndFullscreenState()
    {
        if (!_settings.NotchEnabled)
        {
            if (IsVisible) Hide();
            return;
        }

        if (_settings.NotchHideInFullscreen && !_viewModel.IsExpanded)
        {
            IntPtr ownHwnd = new WindowInteropHelper(this).Handle;
            if (_systemControls.IsForegroundFullscreen(ownHwnd))
            {
                Opacity = 0.0;
                return;
            }
        }

        if (!_viewModel.IsExpanded)
        {
            switch (_settings.NotchIdleStyle)
            {
                case "Hidden":
                    Opacity = 0.02; // Invisible until hovered
                    CollapsedPillContent.Visibility = Visibility.Collapsed;
                    CollapsedPillBorder.Width = 180;
                    CollapsedPillBorder.Height = 14;
                    break;
                case "ThinLine":
                    Opacity = _settings.FloatingPanelOpacity;
                    CollapsedPillContent.Visibility = Visibility.Collapsed;
                    CollapsedPillBorder.Width = 120;
                    CollapsedPillBorder.Height = 7;
                    break;
                case "MinimalPill":
                    Opacity = _settings.FloatingPanelOpacity;
                    CollapsedPillContent.Visibility = Visibility.Visible;
                    CollapsedPillBorder.Width = double.NaN;
                    CollapsedPillBorder.Height = 28;
                    break;
                default: // "Clock"
                    Opacity = _settings.FloatingPanelOpacity;
                    CollapsedPillContent.Visibility = Visibility.Visible;
                    CollapsedPillBorder.Width = double.NaN;
                    CollapsedPillBorder.Height = double.NaN;
                    break;
            }
        }
        else
        {
            Opacity = _settings.FloatingPanelOpacity;
        }
    }

    private void RestoreWindowPosition()
    {
        var workArea = SystemParameters.WorkArea;
        double targetWidth = _viewModel.IsExpanded
            ? Math.Round(Math.Clamp(workArea.Width * 0.44, 680, 940))
            : 280;

        Width = targetWidth;
        Opacity = _settings.FloatingPanelOpacity;
        Left = workArea.Left + (workArea.Width - Width) / 2.0;
        Top = workArea.Top + 6;
    }

    private void Window_MouseEnter(object sender, MouseEventArgs e)
    {
        _collapseTimer.Stop();
        if (!_viewModel.IsExpanded && _settings.NotchOpenOnHover)
        {
            ExpandNotch();
        }
    }

    private void Window_MouseLeave(object sender, MouseEventArgs e)
    {
        if (_viewModel.IsExpanded && _settings.NotchAutoCollapse)
        {
            _collapseTimer.Start();
        }
    }

    private void CollapsedPill_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        e.Handled = true;
        ExpandNotch();
        Activate();
    }

    private void Island_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed &&
            e.OriginalSource is not Button &&
            e.OriginalSource is not System.Windows.Shapes.Path &&
            e.OriginalSource is not TextBox)
        {
            try
            {
                DragMove();
            }
            catch { }
        }
    }

    private void Window_DragEnter(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
            if (!_viewModel.IsExpanded) ExpandNotch();
            if (_settings.NotchShowFileShelfTab)
            {
                _viewModel.SelectTab("Shelf");
            }
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
    }

    private void Window_Drop(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0)
            {
                _viewModel.AddShelfFiles(files);
                if (_settings.NotchShowFileShelfTab)
                {
                    _viewModel.SelectTab("Shelf");
                }
            }
        }
    }

    private void ShelfItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            _dragStartPoint = e.GetPosition(null);
            _draggedShelfItem = (sender as FrameworkElement)?.DataContext as NotchShelfItem;
            _hasDragged = false;
        }
    }

    private void ShelfItem_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && _draggedShelfItem != null && !_hasDragged)
        {
            Point currentPoint = e.GetPosition(null);
            Vector diff = _dragStartPoint - currentPoint;
            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                _hasDragged = true;
                var dataObj = new DataObject();
                var files = new System.Collections.Specialized.StringCollection { _draggedShelfItem.FilePath };
                dataObj.SetFileDropList(files);
                if (sender is DependencyObject dragSource)
                {
                    DragDrop.DoDragDrop(dragSource, dataObj, DragDropEffects.Copy);
                }
            }
        }
    }

    private void Slot_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            _dragStartPoint = e.GetPosition(null);
            _draggedCard = (sender as FrameworkElement)?.DataContext as ItemCardViewModel;
            _hasDragged = false;
        }
    }

    private async void Slot_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed && _draggedCard != null && !_draggedCard.IsEmptySlot && !_hasDragged)
        {
            Point currentPoint = e.GetPosition(null);
            Vector diff = _dragStartPoint - currentPoint;

            if (Math.Abs(diff.X) > SystemParameters.MinimumHorizontalDragDistance ||
                Math.Abs(diff.Y) > SystemParameters.MinimumVerticalDragDistance)
            {
                _hasDragged = true;

                var clipboardService = App.ServiceProvider?.GetService<IClipboardService>();
                if (clipboardService == null) return;

                var payload = await clipboardService.GetPayloadAsync(_draggedCard.Model);
                if (payload == null) return;

                var dataObj = new DataObject();

                switch (_draggedCard.Type)
                {
                    case ClipContentType.Files:
                        if (payload.FilePaths != null && payload.FilePaths.Length > 0)
                        {
                            var collection = new System.Collections.Specialized.StringCollection();
                            collection.AddRange(payload.FilePaths);
                            dataObj.SetFileDropList(collection);
                        }
                        break;

                    case ClipContentType.Image:
                        if (!string.IsNullOrEmpty(_draggedCard.StorageAssetPath) && File.Exists(_draggedCard.StorageAssetPath))
                        {
                            try
                            {
                                var bmp = new BitmapImage(new Uri(_draggedCard.StorageAssetPath));
                                dataObj.SetImage(bmp);
                            }
                            catch { }
                        }
                        break;

                    default:
                        if (!string.IsNullOrEmpty(payload.PlainText))
                        {
                            dataObj.SetText(payload.PlainText);
                        }
                        break;
                }

                if (sender is DependencyObject dragSource)
                {
                    DragDrop.DoDragDrop(dragSource, dataObj, DragDropEffects.Copy);
                }
            }
        }
    }

    private void Slot_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_hasDragged && _draggedCard != null && !_draggedCard.IsEmptySlot)
        {
            _ = _viewModel.SlotClickedAsync(_draggedCard);
        }
    }

    private void TodoInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _viewModel.AddTodo();
            e.Handled = true;
        }
    }

    private void QuickSearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && _viewModel.QuickSearchResults.Count > 0)
        {
            _viewModel.ExecuteQuickLaunch(_viewModel.QuickSearchResults[0]);
            e.Handled = true;
        }
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settings.NotchAutoCollapse)
        {
            CollapseNotch();
        }
        else
        {
            Hide();
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            if (_settings.NotchAutoCollapse)
            {
                CollapseNotch();
            }
            else
            {
                Hide();
            }
            e.Handled = true;
        }
    }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        if (_settings.NotchAutoCollapse && _viewModel.IsExpanded && !IsMouseOver)
        {
            CollapseNotch();
        }
    }
}
