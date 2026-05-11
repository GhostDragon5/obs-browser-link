using BrowserLink.Models;
using BrowserLink.Services;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;

namespace BrowserLink;

public partial class MainWindow : Window
{
    private readonly DataService _dataService;
    private ObservableCollection<LinkItem> _links = new();
    private AppSettings _settings = new();
    private NotifyIcon? _notifyIcon;
    private bool _isLocked = true;
    private bool _isFocused = true;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
        Activated += MainWindow_Activated;
        Deactivated += MainWindow_Deactivated;
        _dataService = new DataService();
        SetupTray();
        LoadData();
        ShowLockScreen();
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateButtonColors();
    }

    private void MainWindow_Activated(object? sender, EventArgs e)
    {
        _isFocused = true;
        UpdateButtonColors();
    }

    private void MainWindow_Deactivated(object? sender, EventArgs e)
    {
        _isFocused = false;
        UpdateButtonColors();
    }

    private void UpdateButtonColors()
    {
        var color = _isFocused ? "#ffffff" : "#666666";
        MinimizeBtn.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
        CloseBtn.Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(color));
    }

    private void SetupTray()
    {
        string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "icon.ico");
        _notifyIcon = new NotifyIcon
        {
            Icon = File.Exists(iconPath) ? new Icon(iconPath) : SystemIcons.Application,
            Visible = true,
            Text = "BrowserLink"
        };

        var contextMenu = new ContextMenuStrip();
        contextMenu.Items.Add("Öffnen", null, (s, e) => ShowWindow());
        contextMenu.Items.Add("Lock Mode", null, (s, e) => { Lock_Click(s, new RoutedEventArgs()); });
        contextMenu.Items.Add("Beenden", null, (s, e) => ExitApp());

        _notifyIcon.ContextMenuStrip = contextMenu;
        _notifyIcon.DoubleClick += (s, e) => ShowWindow();
    }

    private void ShowWindow()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
    }

    private void ExitApp()
    {
        _notifyIcon?.Dispose();
        System.Windows.Application.Current.Shutdown();
    }

    private void Window_StateChanged(object sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            Hide();
            _notifyIcon?.ShowBalloonTip(2000, "BrowserLink", "Läuft im Hintergrund", ToolTipIcon.Info);
        }
    }

    private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Window_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void Minimize_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Hide();
        _notifyIcon?.ShowBalloonTip(2000, "BrowserLink", "Läuft im Hintergrund", ToolTipIcon.Info);
    }

    private void LoadData()
    {
        _links = new ObservableCollection<LinkItem>(_dataService.LoadLinks());
        _settings = _dataService.LoadSettings();

        LinkList.ItemsSource = _links;
        OutputUrlText.Text = _dataService.GetOutputUrl();
        AutoGenerateCheck.IsChecked = _settings.AutoGenerate;
        StatusText.Text = _settings.LastStatusText;

        UpdateEmptyState();

        if (_settings.AutoGenerate && _links.Count > 0)
        {
            RegenerateOutput();
        }
    }

    private void ShowLockScreen()
    {
        _isLocked = true;
        LockScreen.Visibility = Visibility.Visible;
        EditPanel.Visibility = Visibility.Collapsed;
    }

    private void Unlock_Click(object sender, RoutedEventArgs e)
    {
        _isLocked = false;
        LockScreen.Visibility = Visibility.Collapsed;
        EditPanel.Visibility = Visibility.Visible;
    }

    private void Lock_Click(object sender, RoutedEventArgs e)
    {
        _settings.LockMode = true;
        _dataService.SaveSettings(_settings);
        ShowLockScreen();
    }

    private void UpdateEmptyState()
    {
        EmptyState.Visibility = _links.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RegenerateOutput()
    {
        var html = _dataService.GenerateHtml(_links.ToList());
        _dataService.SaveHtml(html);
        StatusText.Text = "Aktualisiert";
    }

    private void AddLink_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;

        var name = NameInput.Text.Trim();
        var url = UrlInput.Text.Trim();

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(url))
            return;

        var link = new LinkItem
        {
            Name = name,
            Url = url,
            Enabled = true
        };

        _links.Add(link);
        _dataService.SaveLinks(_links.ToList());

        NameInput.Text = "";
        UrlInput.Text = "";

        UpdateEmptyState();

        if (_settings.AutoGenerate)
        {
            RegenerateOutput();
        }
    }

    private void RemoveLink_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;

        if (sender is System.Windows.Controls.Button btn && btn.Tag is string id)
        {
            var link = _links.FirstOrDefault(l => l.Id == id);
            if (link != null)
            {
                _links.Remove(link);
                _dataService.SaveLinks(_links.ToList());
                UpdateEmptyState();

                if (_settings.AutoGenerate)
                {
                    RegenerateOutput();
                }
            }
        }
    }

    private void LinkEnabled_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;

        _dataService.SaveLinks(_links.ToList());

        if (_settings.AutoGenerate)
        {
            RegenerateOutput();
        }
    }

    private void NameEditor_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isLocked) return;

        if (sender is System.Windows.Controls.TextBox textBox)
        {
            var link = textBox.DataContext as LinkItem;
            if (link != null)
            {
                _dataService.SaveLinks(_links.ToList());
                if (_settings.AutoGenerate)
                {
                    RegenerateOutput();
                }
            }
        }
    }

    private void UrlEditor_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isLocked) return;

        if (sender is System.Windows.Controls.TextBox textBox)
        {
            var link = textBox.DataContext as LinkItem;
            if (link != null)
            {
                _dataService.SaveLinks(_links.ToList());
                if (_settings.AutoGenerate)
                {
                    RegenerateOutput();
                }
            }
        }
    }

    private void AutoGenerate_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;

        _settings.AutoGenerate = AutoGenerateCheck.IsChecked == true;
        _dataService.SaveSettings(_settings);

        if (_settings.AutoGenerate)
        {
            RegenerateOutput();
        }
    }

    private void Regenerate_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;
        RegenerateOutput();
    }

    private void CopyUrl_Click(object sender, RoutedEventArgs e)
    {
        System.Windows.Clipboard.SetText(_dataService.GetOutputUrl());
        StatusText.Text = "Kopiert!";
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;
        _dataService.OpenOutputFolder();
    }

    private void Import_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;

        var (links, settings) = _dataService.ImportJson();
        if (links != null)
        {
            _links = new ObservableCollection<LinkItem>(links);
            LinkList.ItemsSource = _links;
            _dataService.SaveLinks(_links.ToList());
        }
        if (settings != null)
        {
            _settings = settings;
            AutoGenerateCheck.IsChecked = _settings.AutoGenerate;
        }
        _dataService.SaveSettings(_settings);
        UpdateEmptyState();

        if (_settings.AutoGenerate)
        {
            RegenerateOutput();
        }
    }

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        if (_isLocked) return;
        _dataService.ExportJson(_links.ToList(), _settings);
    }

    protected override void OnClosed(EventArgs e)
    {
        _notifyIcon?.Dispose();
        base.OnClosed(e);
    }
}