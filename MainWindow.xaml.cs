using Microsoft.Win32;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WindowsSettingsClone;

public partial class MainWindow
{
    private readonly List<SettingCategory> _categories;
    private readonly Brush _accentBrush = new SolidColorBrush(Color.FromRgb(0, 120, 215));
    private readonly Brush _textBrush = new SolidColorBrush(Color.FromRgb(26, 26, 26));
    private readonly Brush _secondaryTextBrush = new SolidColorBrush(Color.FromRgb(94, 94, 94));
    private SettingCategory? _selectedCategory;
    private SettingPage? _selectedPage;

    public MainWindow()
    {
        InitializeComponent();

        _categories = BuildCategories();
        RenderHome(_categories);
        RenderSidebar();
    }

    private void RenderHome(IEnumerable<SettingCategory> categories)
    {
        CategoryPanel.Children.Clear();

        foreach (var category in categories)
        {
            CategoryPanel.Children.Add(CreateCategoryTile(category));
        }

        HomeHint.Text = CategoryPanel.Children.Count == 0
            ? "没有找到匹配的设置"
            : "Windows 10 Enterprise LTSC 2021 设置分类";
    }

    private Button CreateCategoryTile(SettingCategory category)
    {
        var button = new Button
        {
            Style = (Style)FindResource("TileButtonStyle"),
            Tag = category
        };

        button.Click += (_, _) => ShowCategory(category);

        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        var icon = new TextBlock
        {
            Text = category.IconGlyph,
            FontFamily = new FontFamily("Segoe MDL2 Assets"),
            FontSize = 28,
            Foreground = _accentBrush,
            VerticalAlignment = VerticalAlignment.Top,
            Margin = new Thickness(0, 3, 0, 0)
        };

        var copy = new StackPanel { Margin = new Thickness(4, 0, 0, 0) };
        copy.Children.Add(new TextBlock
        {
            Text = category.Title,
            FontSize = 17,
            Foreground = _textBrush,
            Margin = new Thickness(0, 0, 0, 5)
        });
        copy.Children.Add(new TextBlock
        {
            Text = category.Summary,
            FontSize = 12,
            LineHeight = 18,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap
        });

        Grid.SetColumn(icon, 0);
        Grid.SetColumn(copy, 1);
        layout.Children.Add(icon);
        layout.Children.Add(copy);

        button.Content = layout;
        return button;
    }

    private void ShowCategory(SettingCategory category)
    {
        _selectedCategory = category;
        _selectedPage = null;
        HomeView.Visibility = Visibility.Collapsed;
        CategoryView.Visibility = Visibility.Visible;
        BackButton.Visibility = Visibility.Visible;
        HeaderTitle.Text = category.Title;

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            SearchBox.Text = string.Empty;
        }

        RenderSidebar();
        RenderCategory(category, category.Pages);
    }

    private void RenderSidebar()
    {
        SidebarPanel.Children.Clear();

        foreach (var category in _categories)
        {
            var isSelected = category == _selectedCategory;
            var row = new DockPanel();

            var icon = new TextBlock
            {
                Text = category.IconGlyph,
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 15,
                Foreground = isSelected ? _accentBrush : _secondaryTextBrush,
                Width = 28,
                VerticalAlignment = VerticalAlignment.Center
            };

            var label = new TextBlock
            {
                Text = category.Title,
                Foreground = _textBrush,
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center
            };

            DockPanel.SetDock(icon, Dock.Left);
            row.Children.Add(icon);
            row.Children.Add(label);

            var button = new Button
            {
                Style = (Style)FindResource("SidebarButtonStyle"),
                Background = isSelected ? Brushes.White : Brushes.Transparent,
                BorderBrush = isSelected ? _accentBrush : Brushes.Transparent,
                Content = row,
                Tag = category
            };

            button.Click += (_, _) => ShowCategory(category);
            SidebarPanel.Children.Add(button);
        }
    }

    private void RenderCategory(SettingCategory category, IEnumerable<SettingPage> pages)
    {
        PagePanel.Children.Clear();

        PagePanel.Children.Add(new TextBlock
        {
            Text = category.Title,
            FontSize = 30,
            FontWeight = FontWeights.Light,
            Foreground = _textBrush,
            Margin = new Thickness(0, 0, 0, 8)
        });

        PagePanel.Children.Add(new TextBlock
        {
            Text = category.Description,
            FontSize = 13,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 18)
        });

        var pageList = pages.ToList();
        if (pageList.Count == 0)
        {
            PagePanel.Children.Add(new TextBlock
            {
                Text = "没有找到匹配的设置",
                FontSize = 14,
                Foreground = _secondaryTextBrush,
                Margin = new Thickness(0, 14, 0, 0)
            });
            return;
        }

        foreach (var page in pageList)
        {
            PagePanel.Children.Add(CreatePageRow(page));
        }
    }

    private Border CreatePageRow(SettingPage page)
    {
        var border = new Border
        {
            Width = 760,
            MinHeight = 78,
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(218, 218, 218)),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 0, 9),
            Padding = new Thickness(18, 14, 16, 14),
            Cursor = Cursors.Hand
        };
        border.MouseLeftButtonUp += (_, _) => ShowSettingsPage(page);

        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(40) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var icon = new TextBlock
        {
            Text = page.IconGlyph,
            FontFamily = new FontFamily("Segoe MDL2 Assets"),
            FontSize = 20,
            Foreground = _accentBrush,
            VerticalAlignment = VerticalAlignment.Center
        };

        var text = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
        text.Children.Add(new TextBlock
        {
            Text = page.Title,
            FontSize = 15,
            Foreground = _textBrush,
            Margin = new Thickness(0, 0, 0, 4)
        });
        text.Children.Add(new TextBlock
        {
            Text = page.Description,
            FontSize = 12,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap
        });

        var openButton = new Button
        {
            Style = (Style)FindResource("ActionButtonStyle"),
            Content = SupportsNativePage(page) ? "修改" : "进入",
            Tag = page,
            VerticalAlignment = VerticalAlignment.Center
        };
        openButton.Click += (_, _) => ShowSettingsPage(page);

        Grid.SetColumn(icon, 0);
        Grid.SetColumn(text, 1);
        Grid.SetColumn(openButton, 2);
        layout.Children.Add(icon);
        layout.Children.Add(text);
        layout.Children.Add(openButton);

        border.Child = layout;
        return border;
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedPage is not null && _selectedCategory is not null)
        {
            _selectedPage = null;
            HeaderTitle.Text = _selectedCategory.Title;
            RenderCategory(_selectedCategory, _selectedCategory.Pages);
            return;
        }

        _selectedCategory = null;
        _selectedPage = null;
        HeaderTitle.Text = "Windows 设置";
        BackButton.Visibility = Visibility.Collapsed;
        CategoryView.Visibility = Visibility.Collapsed;
        HomeView.Visibility = Visibility.Visible;

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            SearchBox.Text = string.Empty;
        }

        RenderHome(_categories);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        SearchPlaceholder.Visibility = string.IsNullOrWhiteSpace(SearchBox.Text)
            ? Visibility.Visible
            : Visibility.Collapsed;

        var query = SearchBox.Text.Trim();
        if (_selectedCategory is null)
        {
            var filteredCategories = string.IsNullOrWhiteSpace(query)
                ? _categories
                : _categories
                    .Where(category => Matches(category, query)
                        || category.Pages.Any(page => Matches(page, query)))
                    .ToList();

            RenderHome(filteredCategories);
            return;
        }

        var pages = string.IsNullOrWhiteSpace(query)
            ? _selectedCategory.Pages
            : _selectedCategory.Pages.Where(page => Matches(page, query)).ToList();

        _selectedPage = null;
        HeaderTitle.Text = _selectedCategory.Title;
        RenderCategory(_selectedCategory, pages);
    }

    private void SearchPlaceholder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        SearchBox.Focus();
    }

    private void ShowSettingsPage(SettingPage page)
    {
        if (_selectedCategory is null)
        {
            return;
        }

        _selectedPage = page;
        HeaderTitle.Text = page.Title;
        PagePanel.Children.Clear();

        PagePanel.Children.Add(new TextBlock
        {
            Text = page.Title,
            FontSize = 30,
            FontWeight = FontWeights.Light,
            Foreground = _textBrush,
            Margin = new Thickness(0, 0, 0, 8)
        });

        PagePanel.Children.Add(new TextBlock
        {
            Text = page.Description,
            FontSize = 13,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 18)
        });

        try
        {
            RenderNativeSettingsPage(page);
        }
        catch (Exception ex)
        {
            AddMessageCard("读取设置失败", ex.Message);
        }
    }

    private void RenderNativeSettingsPage(SettingPage page)
    {
        switch (page.Uri)
        {
            case "server:overview":
                RenderServerOverviewPage();
                break;
            case "server:operation-log":
                RenderOperationLogPage();
                break;
            case "server:system-properties":
                RenderSystemPropertiesPage();
                break;
            case "server:firewall":
                RenderServerFirewallPage();
                break;
            case "server:local-security":
                RenderLocalSecurityPage();
                break;
            case "server:network-advanced":
                RenderNetworkAdvancedPage();
                break;
            case "server:sharing":
                RenderSharingPage();
                break;
            case "server:remote-management":
                RenderServerRemoteManagementPage();
                break;
            case "server:features":
                RenderServerFeaturesPage();
                break;
            case "server:services":
                RenderServerServicesPage();
                break;
            case "server:windows-update":
                RenderServerWindowsUpdatePage();
                break;
            case "server:event-logs":
                RenderServerEventLogsPage();
                break;
            case "server:bitlocker":
                RenderBitLockerPage();
                break;
            case "server:processes":
                RenderProcessManagerPage();
                break;
            case "server:pnp-devices":
                RenderPnpDevicesPage();
                break;
            case "server:volumes":
                RenderDiskVolumesPage();
                break;
            case "server:scheduled-tasks":
                RenderScheduledTasksPage();
                break;
            case "server:environment":
                RenderEnvironmentVariablesPage();
                break;
            case "ms-settings:display":
                RenderDisplayPage();
                break;
            case "ms-settings:sound":
                RenderSoundPage();
                break;
            case "ms-settings:about":
                RenderAboutPage();
                break;
            case "ms-settings:personalization-background":
                RenderBackgroundPage();
                break;
            case "ms-settings:personalization-colors":
                RenderColorsPage();
                break;
            case "ms-settings:lockscreen":
                RenderLockScreenPage();
                break;
            case "ms-settings:themes":
                RenderThemesPage();
                break;
            case "ms-settings:fonts":
                RenderFontsPage();
                break;
            case "ms-settings:notifications":
                RenderNotificationsPage();
                break;
            case "ms-settings:quiethours":
                RenderFocusAssistPage();
                break;
            case "ms-settings:powersleep":
                RenderPowerSleepPage();
                break;
            case "ms-settings:batterysaver":
                RenderBatteryPage();
                break;
            case "ms-settings:tabletmode":
                RenderTabletModePage();
                break;
            case "ms-settings:multitasking":
                RenderMultitaskingPage();
                break;
            case "ms-settings:remotedesktop":
                RenderRemoteDesktopPage();
                break;
            case "ms-settings:project":
                RenderProjectionPage();
                break;
            case "ms-settings:storagesense":
                RenderStoragePage();
                break;
            case "ms-settings:mousetouchpad":
                RenderMousePage();
                break;
            case "ms-settings:printers":
                RenderPrintersPage();
                break;
            case "ms-settings:typing":
                RenderTypingPage();
                break;
            case "ms-settings:autoplay":
                RenderAutoPlayPage();
                break;
            case "ms-settings:usb":
                RenderUsbPage();
                break;
            case "ms-settings:clipboard":
                RenderClipboardPage();
                break;
            case "ms-settings:crossdevice":
                RenderSharedExperiencesPage();
                break;
            case "ms-settings:bluetooth":
                RenderServiceStatusPage("蓝牙", "读取蓝牙相关服务状态。Server Core 上这些组件可能不存在。", "bthserv", "BTAGService", "BluetoothUserService");
                break;
            case "ms-settings:devices-touchpad":
                RenderTouchpadPage();
                break;
            case "ms-settings:pen":
                RenderPenPage();
                break;
            case "ms-settings:network-proxy":
                RenderProxyPage();
                break;
            case "ms-settings:network-status":
                RenderNetworkAdaptersPage("网络状态", _ => true);
                break;
            case "ms-settings:network-wifi":
                RenderNetworkAdaptersPage("WLAN", adapter => adapter.Type == "Wireless80211");
                break;
            case "ms-settings:network-ethernet":
                RenderNetworkAdaptersPage("以太网", adapter => adapter.Type == "Ethernet");
                break;
            case "ms-settings:network-dialup":
                RenderRasPhoneBookPage("拨号", entry => !entry.Device.Contains("vpn", StringComparison.OrdinalIgnoreCase) && !entry.Name.Contains("vpn", StringComparison.OrdinalIgnoreCase));
                break;
            case "ms-settings:network-vpn":
                RenderRasPhoneBookPage("VPN", entry => entry.Device.Contains("vpn", StringComparison.OrdinalIgnoreCase) || entry.Name.Contains("vpn", StringComparison.OrdinalIgnoreCase));
                break;
            case "ms-settings:network-airplanemode":
                RenderServiceStatusPage("飞行模式", "读取无线电管理、WLAN 和蓝牙服务状态。", "RmSvc", "WlanSvc", "bthserv");
                break;
            case "ms-settings:network-mobilehotspot":
                RenderServiceStatusPage("移动热点", "读取 Internet 连接共享、移动热点和 WLAN 服务状态。", "icssvc", "SharedAccess", "WlanSvc");
                break;
            case "ms-settings:gaming-gamebar":
                RenderGameBarPage();
                break;
            case "ms-settings:gaming-gamedvr":
                RenderGameCapturesPage();
                break;
            case "ms-settings:gaming-gamemode":
                RenderGameModePage();
                break;
            case "ms-settings:search-permissions":
                RenderSearchPermissionsPage();
                break;
            case "ms-settings:search-moredetails":
                RenderSearchWindowsPage();
                break;
            case "ms-settings:startupapps":
                RenderStartupAppsPage();
                break;
            case "ms-settings:appsfeatures":
                RenderAppsFeaturesPage();
                break;
            case "ms-settings:optionalfeatures":
                RenderOptionalFeaturesPage();
                break;
            case "ms-settings:defaultapps":
                RenderDefaultAppsPage();
                break;
            case "ms-settings:maps":
                RenderMapsPage();
                break;
            case "ms-settings:appsforwebsites":
                RenderAppsForWebsitesPage();
                break;
            case "ms-settings:videoplayback":
                RenderVideoPlaybackPage();
                break;
            case "ms-settings:personalization-start":
                RenderStartPage();
                break;
            case "ms-settings:taskbar":
                RenderTaskbarPage();
                break;
            case "ms-settings:yourinfo":
                RenderCurrentUserPage();
                break;
            case "ms-settings:emailandaccounts":
                RenderEmailAccountsPage();
                break;
            case "ms-settings:signinoptions":
                RenderSignInOptionsPage();
                break;
            case "ms-settings:workplace":
                RenderWorkplacePage();
                break;
            case "ms-settings:otherusers":
                RenderOtherUsersPage();
                break;
            case "ms-settings:sync":
                RenderSyncPage();
                break;
            case "ms-settings:assignedaccess":
                RenderAssignedAccessPage();
                break;
            case "ms-settings:privacy-general":
                RenderPrivacyGeneralPage();
                break;
            case "ms-settings:privacy-speech":
                RenderPrivacySpeechPage();
                break;
            case "ms-settings:privacy-speechtyping":
                RenderInkingTypingPrivacyPage();
                break;
            case "ms-settings:privacy-feedback":
                RenderFeedbackDiagnosticsPage();
                break;
            case "ms-settings:privacy-activityhistory":
                RenderActivityHistoryPage();
                break;
            case "ms-settings:easeofaccess-keyboard":
                RenderEaseKeyboardPage();
                break;
            case "ms-settings:privacy-location":
                RenderPrivacyCapabilityPage("位置", "location");
                break;
            case "ms-settings:privacy-webcam":
                RenderPrivacyCapabilityPage("相机", "webcam");
                break;
            case "ms-settings:privacy-microphone":
                RenderPrivacyCapabilityPage("麦克风", "microphone");
                break;
            case "ms-settings:privacy-voiceactivation":
                RenderPrivacyCapabilityPage("语音激活", "voiceActivation");
                break;
            case "ms-settings:privacy-notifications":
                RenderPrivacyCapabilityPage("通知", "userNotificationListener");
                break;
            case "ms-settings:privacy-accountinfo":
                RenderPrivacyCapabilityPage("帐户信息", "userAccountInformation");
                break;
            case "ms-settings:privacy-contacts":
                RenderPrivacyCapabilityPage("联系人", "contacts");
                break;
            case "ms-settings:privacy-calendar":
                RenderPrivacyCapabilityPage("日历", "appointments");
                break;
            case "ms-settings:privacy-phonecalls":
                RenderPrivacyCapabilityPage("电话呼叫", "phoneCall");
                break;
            case "ms-settings:privacy-callhistory":
                RenderPrivacyCapabilityPage("通话记录", "phoneCallHistory");
                break;
            case "ms-settings:privacy-email":
                RenderPrivacyCapabilityPage("电子邮件", "email");
                break;
            case "ms-settings:privacy-tasks":
                RenderPrivacyCapabilityPage("任务", "userDataTasks");
                break;
            case "ms-settings:privacy-messaging":
                RenderPrivacyCapabilityPage("消息", "chat");
                break;
            case "ms-settings:privacy-radios":
                RenderPrivacyCapabilityPage("无线电收发器", "radios");
                break;
            case "ms-settings:privacy-customdevices":
                RenderPrivacyCapabilityPage("其他设备", "customDevice");
                break;
            case "ms-settings:privacy-backgroundapps":
                RenderBackgroundAppsPrivacyPage();
                break;
            case "ms-settings:privacy-appdiagnostics":
                RenderPrivacyCapabilityPage("应用诊断", "appDiagnostics");
                break;
            case "ms-settings:privacy-documents":
                RenderPrivacyCapabilityPage("文档", "documentsLibrary");
                break;
            case "ms-settings:privacy-pictures":
                RenderPrivacyCapabilityPage("图片", "picturesLibrary");
                break;
            case "ms-settings:privacy-videos":
                RenderPrivacyCapabilityPage("视频", "videosLibrary");
                break;
            case "ms-settings:privacy-broadfilesystemaccess":
                RenderPrivacyCapabilityPage("文件系统", "broadFileSystemAccess");
                break;
            case "ms-settings:privacy-automaticfiledownloads":
                RenderAutomaticFileDownloadsPage();
                break;
            case "ms-settings:dateandtime":
                RenderDateTimePage();
                break;
            case "ms-settings:regionformatting":
                RenderRegionPage();
                break;
            case "ms-settings:regionlanguage":
                RenderLanguagePage();
                break;
            case "ms-settings:keyboard-advanced":
                RenderKeyboardAdvancedPage();
                break;
            case "ms-settings:speech":
                RenderSpeechPage();
                break;
            case "ms-settings:easeofaccess-display":
                RenderEaseDisplayPage();
                break;
            case "ms-settings:easeofaccess-mousepointer":
                RenderMousePointerPage();
                break;
            case "ms-settings:easeofaccess-cursor":
                RenderTextCursorPage();
                break;
            case "ms-settings:easeofaccess-magnifier":
                RenderMagnifierPage();
                break;
            case "ms-settings:easeofaccess-colorfilter":
                RenderColorFiltersPage();
                break;
            case "ms-settings:easeofaccess-highcontrast":
                RenderHighContrastPage();
                break;
            case "ms-settings:easeofaccess-audio":
                RenderEaseAudioPage();
                break;
            case "ms-settings:easeofaccess-mouse":
                RenderEaseMousePage();
                break;
            case "ms-settings:easeofaccess-narrator":
                RenderNarratorPage();
                break;
            case "ms-settings:easeofaccess-closedcaptioning":
                RenderClosedCaptioningPage();
                break;
            case "ms-settings:easeofaccess-speechrecognition":
                RenderSpeechRecognitionPage();
                break;
            case "ms-settings:windowsupdate":
                RenderServerWindowsUpdatePage();
                break;
            case "ms-settings:delivery-optimization":
                RenderDeliveryOptimizationPage();
                break;
            case "ms-settings:windowsdefender":
                RenderDefenderPage();
                break;
            case "ms-settings:backup":
                RenderBackupPage();
                break;
            case "ms-settings:recovery":
                RenderRecoveryPage();
                break;
            case "ms-settings:troubleshoot":
                RenderServiceStatusPage("疑难解答", "读取 Windows 诊断相关服务状态。", "DPS", "WdiServiceHost", "WdiSystemHost");
                break;
            case "ms-settings:findmydevice":
                RenderFindMyDevicePage();
                break;
            case "ms-settings:activation":
                RenderActivationPage();
                break;
            case "ms-settings:developers":
                RenderDeveloperOptionsPage();
                break;
            default:
                RenderNotImplementedPage(page);
                break;
        }
    }

    private void RenderAboutPage()
    {
        AddInfoCard("设备规格", NativeSettings.GetDeviceInfo());
        AddInfoCard("Windows 规格", NativeSettings.GetWindowsInfo());

        var card = AddSettingsCard("复制规格", "把设备规格和 Windows 规格复制到剪贴板。");
        var copyButton = CreateActionButton("复制");
        copyButton.Click += (_, _) =>
        {
            var lines = NativeSettings.GetDeviceInfo()
                .Concat(NativeSettings.GetWindowsInfo())
                .Select(row => $"{row.Label}: {row.Value}");

            Clipboard.SetText(string.Join(Environment.NewLine, lines));
            MessageBox.Show("已复制系统信息。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        };
        card.Children.Add(copyButton);
    }

    private void RenderServerOverviewPage()
    {
        AddInfoCard("服务器规格", NativeSettings.GetDeviceInfo());
        AddInfoCard("Windows 规格", NativeSettings.GetWindowsInfo());
        AddInfoCard("运行状态",
        [
            ("管理员身份", NativeSettings.IsRunningAsAdministrator() ? "是" : "否"),
            ("程序路径", NativeSettings.CurrentProcessPath),
            ("操作日志", NativeSettings.OperationLogPath)
        ]);

        var adminCard = AddSettingsCard("管理员权限", "需要写入 HKLM、服务、防火墙、设备和系统策略时，建议以管理员身份运行。");
        var adminButton = CreateActionButton(NativeSettings.IsRunningAsAdministrator() ? "当前已是管理员" : "以管理员身份重启");
        adminButton.IsEnabled = !NativeSettings.IsRunningAsAdministrator();
        adminButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("要以管理员身份重新启动此应用吗？当前窗口会关闭。", "管理员权限", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            NativeSettings.RestartCurrentProcessAsAdministrator();
            Application.Current.Shutdown();
        });
        adminCard.Children.Add(adminButton);

        AddMessageCard(
            "Server Core 说明",
            "这个分类按 Windows Server Core 场景设计，不依赖控制面板或 UWP 设置。需要写入 HKLM、服务或防火墙策略的操作通常需要以管理员身份运行。");
    }

    private void RenderOperationLogPage()
    {
        AddInfoCard("运行状态",
        [
            ("管理员身份", NativeSettings.IsRunningAsAdministrator() ? "是" : "否"),
            ("程序路径", NativeSettings.CurrentProcessPath),
            ("日志文件", NativeSettings.OperationLogPath)
        ]);

        var actionsCard = AddSettingsCard("权限和日志操作", "操作日志记录页面、成功/失败和错误摘要，不记录命令参数原文。");
        var row = new WrapPanel();

        var adminButton = CreateActionButton(NativeSettings.IsRunningAsAdministrator() ? "当前已是管理员" : "以管理员身份重启");
        adminButton.IsEnabled = !NativeSettings.IsRunningAsAdministrator();
        adminButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("要以管理员身份重新启动此应用吗？当前窗口会关闭。", "管理员权限", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            NativeSettings.RestartCurrentProcessAsAdministrator();
            Application.Current.Shutdown();
        });
        row.Children.Add(adminButton);

        var exportButton = CreateActionButton("导出操作日志");
        exportButton.Click += (_, _) => TryApply(() =>
        {
            var dialog = new SaveFileDialog
            {
                Title = "导出操作日志",
                FileName = $"WindowsSettingsClone-operations-{DateTime.Now:yyyyMMdd-HHmmss}.jsonl",
                Filter = "JSON Lines|*.jsonl|文本文件|*.txt|所有文件|*.*"
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            var message = NativeSettings.ExportOperationLog(dialog.FileName);
            MessageBox.Show(message, "操作日志", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(exportButton);

        var clearButton = CreateActionButton("清空操作日志");
        clearButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要清空应用操作日志吗？", "操作日志", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var message = NativeSettings.ClearOperationLog();
            MessageBox.Show(message, "操作日志", MessageBoxButton.OK, MessageBoxImage.Information);
            if (_selectedPage is not null)
            {
                ShowSettingsPage(_selectedPage);
            }
        }, logSuccess: false);
        row.Children.Add(clearButton);
        actionsCard.Children.Add(row);

        var entries = NativeSettings.GetOperationLogEntries(80);
        if (entries.Count == 0)
        {
            AddMessageCard("最近操作", "还没有记录到应用操作。");
            return;
        }

        var logCard = AddSettingsCard("最近操作", $"显示最近 {entries.Count} 条记录。");
        foreach (var entry in entries)
        {
            var state = entry.Succeeded ? "成功" : "失败";
            logCard.Children.Add(CreateSmallLabel($"{entry.Timestamp.LocalDateTime:yyyy-MM-dd HH:mm:ss} · {state} · {entry.Page} · {entry.Message}"));
        }
    }

    private void RenderSystemPropertiesPage()
    {
        var properties = NativeSettings.GetSystemProperties();
        AddInfoCard("系统属性",
        [
            ("计算机名", properties.ComputerName),
            ("DNS 主机名", properties.DnsHostName),
            ("域", properties.Domain),
            ("工作组", properties.Workgroup),
            ("已加入域", properties.PartOfDomain ? "是" : "否"),
            ("角色", properties.DomainRole),
            ("制造商", properties.Manufacturer),
            ("型号", properties.Model),
            ("系统类型", properties.SystemType),
            ("远程协助", properties.RemoteAssistanceEnabled ? "已启用" : "已关闭")
        ]);

        var renameCard = AddSettingsCard("计算机名", "修改计算机名。命令执行后通常需要重启才会完全生效。");
        renameCard.Children.Add(CreateSmallLabel("新计算机名，最多 15 个字符，只能使用英文字母、数字和连字符"));
        var computerNameBox = CreateTextInput(properties.ComputerName);
        computerNameBox.Width = 260;
        computerNameBox.HorizontalAlignment = HorizontalAlignment.Left;
        renameCard.Children.Add(computerNameBox);

        var renameButton = CreateActionButton("重命名计算机");
        renameButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要把计算机名改为 {computerNameBox.Text} 吗？", "系统属性", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.RenameComputer(computerNameBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "重命名命令已发送。请重启系统让新名称完全生效。" : output, "系统属性", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        renameCard.Children.Add(renameButton);

        var workgroupCard = AddSettingsCard("工作组", "加入或切换到指定工作组。域加入场景通常还需要凭据，这里先提供工作组切换。");
        workgroupCard.Children.Add(CreateSmallLabel("工作组名"));
        var workgroupBox = CreateTextInput(string.IsNullOrWhiteSpace(properties.Workgroup) ? "WORKGROUP" : properties.Workgroup);
        workgroupBox.Width = 260;
        workgroupBox.HorizontalAlignment = HorizontalAlignment.Left;
        workgroupCard.Children.Add(workgroupBox);

        var workgroupButton = CreateActionButton("设置工作组");
        workgroupButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要切换到工作组 {workgroupBox.Text} 吗？", "系统属性", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SetComputerWorkgroup(workgroupBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "工作组切换命令已发送。请重启系统让更改完全生效。" : output, "系统属性", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        workgroupCard.Children.Add(workgroupButton);

        AddToggle(
            "允许远程协助连接到此计算机",
            "写入传统远程协助开关。Server Core 镜像可能没有完整远程协助组件。",
            properties.RemoteAssistanceEnabled,
            NativeSettings.SetRemoteAssistanceEnabled);
    }

    private void RenderServerFirewallPage()
    {
        foreach (var profile in NativeSettings.GetFirewallProfiles())
        {
            AddToggle(
                profile.Name,
                "修改 Windows Defender 防火墙配置文件开关。需要管理员权限。",
                profile.Enabled,
                value => NativeSettings.SetFirewallProfileEnabled(profile.KeyName, value));
        }

        var ruleCard = AddSettingsCard("端口规则", "创建、查看或删除简单的 TCP/UDP 端口规则。");
        ruleCard.Children.Add(CreateSmallLabel("规则名称"));
        var ruleNameBox = CreateTextInput("自定义端口规则");
        ruleNameBox.Width = 360;
        ruleNameBox.HorizontalAlignment = HorizontalAlignment.Left;
        ruleCard.Children.Add(ruleNameBox);

        ruleCard.Children.Add(CreateSmallLabel("端口"));
        var portBox = CreateTextInput("3389");
        portBox.Width = 160;
        portBox.HorizontalAlignment = HorizontalAlignment.Left;
        ruleCard.Children.Add(portBox);

        ruleCard.Children.Add(CreateSmallLabel("协议"));
        var protocolBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        protocolBox.Items.Add(new ComboBoxItem { Content = "TCP", Tag = "TCP" });
        protocolBox.Items.Add(new ComboBoxItem { Content = "UDP", Tag = "UDP" });
        SelectComboBoxItem(protocolBox, "TCP");
        ruleCard.Children.Add(protocolBox);

        ruleCard.Children.Add(CreateSmallLabel("方向"));
        var portDirectionBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        portDirectionBox.Items.Add(new ComboBoxItem { Content = "入站", Tag = "Inbound" });
        portDirectionBox.Items.Add(new ComboBoxItem { Content = "出站", Tag = "Outbound" });
        SelectComboBoxItem(portDirectionBox, "Inbound");
        ruleCard.Children.Add(portDirectionBox);

        var ruleRow = new WrapPanel();
        var allowButton = CreateActionButton("允许端口");
        allowButton.Click += (_, _) => TryApply(() =>
        {
            var protocol = protocolBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "TCP";
            var direction = portDirectionBox.SelectedItem is ComboBoxItem { Tag: string selectedDirection } ? selectedDirection : "Inbound";
            var output = NativeSettings.AddFirewallPortRuleAdvanced(ruleNameBox.Text, portBox.Text, protocol, direction, allow: true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "防火墙允许规则已创建。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        ruleRow.Children.Add(allowButton);

        var blockButton = CreateActionButton("阻止端口");
        blockButton.Click += (_, _) => TryApply(() =>
        {
            var protocol = protocolBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "TCP";
            var direction = portDirectionBox.SelectedItem is ComboBoxItem { Tag: string selectedDirection } ? selectedDirection : "Inbound";
            var output = NativeSettings.AddFirewallPortRuleAdvanced(ruleNameBox.Text, portBox.Text, protocol, direction, allow: false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "防火墙阻止规则已创建。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        ruleRow.Children.Add(blockButton);

        var showButton = CreateActionButton("查看规则");
        showButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ShowFirewallRule(ruleNameBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回防火墙规则。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        ruleRow.Children.Add(showButton);

        var deleteButton = CreateActionButton("删除规则");
        deleteButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要删除防火墙规则 {ruleNameBox.Text} 吗？", "防火墙", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.DeleteFirewallRule(ruleNameBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "防火墙规则删除命令已发送。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        ruleRow.Children.Add(deleteButton);
        ruleCard.Children.Add(ruleRow);

        var programCard = AddSettingsCard("程序规则", "按程序路径创建入站或出站允许/阻止规则。程序路径必须指向本机已存在的 .exe。");
        programCard.Children.Add(CreateSmallLabel("规则名称"));
        var programRuleNameBox = CreateTextInput("自定义程序规则");
        programRuleNameBox.Width = 360;
        programRuleNameBox.HorizontalAlignment = HorizontalAlignment.Left;
        programCard.Children.Add(programRuleNameBox);

        programCard.Children.Add(CreateSmallLabel("程序路径，例如 C:\\Windows\\System32\\notepad.exe"));
        var programPathBox = CreateTextInput(string.Empty);
        programPathBox.Width = 560;
        programPathBox.HorizontalAlignment = HorizontalAlignment.Left;
        programCard.Children.Add(programPathBox);

        programCard.Children.Add(CreateSmallLabel("方向"));
        var programDirectionBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        programDirectionBox.Items.Add(new ComboBoxItem { Content = "入站", Tag = "Inbound" });
        programDirectionBox.Items.Add(new ComboBoxItem { Content = "出站", Tag = "Outbound" });
        SelectComboBoxItem(programDirectionBox, "Outbound");
        programCard.Children.Add(programDirectionBox);

        var programRow = new WrapPanel();
        var allowProgramButton = CreateActionButton("允许程序");
        allowProgramButton.Click += (_, _) => TryApply(() =>
        {
            var direction = programDirectionBox.SelectedItem is ComboBoxItem { Tag: string selectedDirection } ? selectedDirection : "Outbound";
            var output = NativeSettings.AddFirewallProgramRule(programRuleNameBox.Text, programPathBox.Text, direction, allow: true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "程序允许规则已创建。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        programRow.Children.Add(allowProgramButton);

        var blockProgramButton = CreateActionButton("阻止程序");
        blockProgramButton.Click += (_, _) => TryApply(() =>
        {
            var direction = programDirectionBox.SelectedItem is ComboBoxItem { Tag: string selectedDirection } ? selectedDirection : "Outbound";
            var output = NativeSettings.AddFirewallProgramRule(programRuleNameBox.Text, programPathBox.Text, direction, allow: false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "程序阻止规则已创建。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        programRow.Children.Add(blockProgramButton);
        programCard.Children.Add(programRow);

        var listCard = AddSettingsCard("现有规则", "显示前 80 条防火墙规则，可按方向和名称筛选，并启用或禁用现有规则。");
        listCard.Children.Add(CreateSmallLabel("方向"));
        var listDirectionBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        listDirectionBox.Items.Add(new ComboBoxItem { Content = "全部", Tag = "Any" });
        listDirectionBox.Items.Add(new ComboBoxItem { Content = "入站", Tag = "Inbound" });
        listDirectionBox.Items.Add(new ComboBoxItem { Content = "出站", Tag = "Outbound" });
        SelectComboBoxItem(listDirectionBox, "Any");
        listCard.Children.Add(listDirectionBox);

        listCard.Children.Add(CreateSmallLabel("筛选文本，可匹配规则名、显示名称或规则组"));
        var ruleSearchBox = CreateTextInput(string.Empty);
        ruleSearchBox.Width = 360;
        ruleSearchBox.HorizontalAlignment = HorizontalAlignment.Left;
        listCard.Children.Add(ruleSearchBox);

        var listButton = CreateActionButton("查看匹配规则");
        listButton.Click += (_, _) => TryApply(() =>
        {
            var direction = listDirectionBox.SelectedItem is ComboBoxItem { Tag: string selectedDirection } ? selectedDirection : "Any";
            var matchingRules = NativeSettings.GetFirewallRules(direction, ruleSearchBox.Text, 80);
            var lines = matchingRules.Select(rule => $"{rule.Enabled} · {rule.Direction} · {rule.Action} · {rule.DisplayName} ({rule.Name})");
            var output = string.Join(Environment.NewLine, lines);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有匹配的防火墙规则。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        listCard.Children.Add(listButton);

        var rules = NativeSettings.GetFirewallRules("Any", string.Empty, 80);
        foreach (var rule in rules)
        {
            var displayName = string.IsNullOrWhiteSpace(rule.DisplayName) ? rule.Name : rule.DisplayName;
            var currentRuleCard = AddSettingsCard(displayName, $"{rule.Enabled} · {rule.Direction} · {rule.Action} · {rule.DisplayGroup}");
            currentRuleCard.Children.Add(CreateSmallLabel($"内部名称：{rule.Name}"));
            currentRuleCard.Children.Add(CreateSmallLabel($"配置文件：{rule.Profile}"));
            if (!string.IsNullOrWhiteSpace(rule.Protocol) || !string.IsNullOrWhiteSpace(rule.LocalPort))
            {
                currentRuleCard.Children.Add(CreateSmallLabel($"协议/端口：{rule.Protocol} / {rule.LocalPort}"));
            }

            if (!string.IsNullOrWhiteSpace(rule.RemoteAddress))
            {
                currentRuleCard.Children.Add(CreateSmallLabel($"远程地址：{rule.RemoteAddress}"));
            }

            if (!string.IsNullOrWhiteSpace(rule.Program))
            {
                currentRuleCard.Children.Add(CreateSmallLabel($"程序：{rule.Program}"));
            }

            if (!string.IsNullOrWhiteSpace(rule.Description))
            {
                currentRuleCard.Children.Add(CreateSmallLabel(rule.Description.Length > 240 ? $"{rule.Description[..240]}..." : rule.Description));
            }

            if (rule.Enabled == "错误" || string.IsNullOrWhiteSpace(rule.Name))
            {
                continue;
            }

            var currentRuleRow = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            var enableRuleButton = CreateActionButton("启用规则");
            enableRuleButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetFirewallRuleEnabled(rule.Name, true);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "防火墙规则已启用。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            currentRuleRow.Children.Add(enableRuleButton);

            var disableRuleButton = CreateActionButton("禁用规则");
            disableRuleButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要禁用规则 {displayName} 吗？", "防火墙", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.SetFirewallRuleEnabled(rule.Name, false);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "防火墙规则已禁用。" : output, "防火墙", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            currentRuleRow.Children.Add(disableRuleButton);
            currentRuleCard.Children.Add(currentRuleRow);
        }
    }

    private void RenderLocalSecurityPage()
    {
        static string Preview(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "没有输出。";
            }

            return value.Length > maxLength ? $"{value[..maxLength]}..." : value;
        }

        var settings = NativeSettings.GetLocalSecuritySettings();

        var accountCard = AddSettingsCard("账户密码策略", "使用 net accounts 查看和修改本机账户密码策略。修改需要管理员权限。");
        accountCard.Children.Add(CreateSmallLabel(Preview(settings.NetAccountsOutput, 1400)));
        accountCard.Children.Add(CreateSmallLabel("最小密码长度：0-14"));
        var minLengthBox = CreateTextInput(string.Empty);
        minLengthBox.Width = 120;
        minLengthBox.HorizontalAlignment = HorizontalAlignment.Left;
        accountCard.Children.Add(minLengthBox);

        accountCard.Children.Add(CreateSmallLabel("最短密码使用天数：0-999"));
        var minAgeBox = CreateTextInput(string.Empty);
        minAgeBox.Width = 120;
        minAgeBox.HorizontalAlignment = HorizontalAlignment.Left;
        accountCard.Children.Add(minAgeBox);

        accountCard.Children.Add(CreateSmallLabel("最长密码使用天数：1-999"));
        var maxAgeBox = CreateTextInput(string.Empty);
        maxAgeBox.Width = 120;
        maxAgeBox.HorizontalAlignment = HorizontalAlignment.Left;
        accountCard.Children.Add(maxAgeBox);

        accountCard.Children.Add(CreateSmallLabel("记住的旧密码数量：0-24"));
        var historyBox = CreateTextInput(string.Empty);
        historyBox.Width = 120;
        historyBox.HorizontalAlignment = HorizontalAlignment.Left;
        accountCard.Children.Add(historyBox);

        var accountButton = CreateActionButton("应用账户策略");
        accountButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetPasswordPolicy(minLengthBox.Text, minAgeBox.Text, maxAgeBox.Text, historyBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "账户策略命令已发送。" : output, "本地安全", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        accountCard.Children.Add(accountButton);

        AddInfoCard("UAC 状态",
        [
            ("启用 UAC", settings.UacEnabled ? "是" : "否"),
            ("安全桌面提示", settings.UacSecureDesktopEnabled ? "是" : "否"),
            ("管理员提升提示行为", settings.ConsentPromptBehaviorAdmin.ToString(CultureInfo.InvariantCulture))
        ]);

        AddToggle(
            "启用 UAC",
            "写入 EnableLUA。关闭或重新启用 UAC 通常需要重启后完全生效。",
            settings.UacEnabled,
            NativeSettings.SetUacEnabled);

        AddToggle(
            "UAC 使用安全桌面",
            "控制提升权限提示是否切换到安全桌面。",
            settings.UacSecureDesktopEnabled,
            NativeSettings.SetUacSecureDesktopEnabled);

        var uacCard = AddSettingsCard("管理员提升提示行为", "设置 ConsentPromptBehaviorAdmin。数值越低越宽松，默认通常是 5。");
        var behaviorBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        behaviorBox.Items.Add(new ComboBoxItem { Content = "0 - 直接提升，不提示", Tag = 0 });
        behaviorBox.Items.Add(new ComboBoxItem { Content = "1 - 安全桌面上提示凭据", Tag = 1 });
        behaviorBox.Items.Add(new ComboBoxItem { Content = "2 - 安全桌面上提示同意", Tag = 2 });
        behaviorBox.Items.Add(new ComboBoxItem { Content = "3 - 提示凭据", Tag = 3 });
        behaviorBox.Items.Add(new ComboBoxItem { Content = "4 - 提示同意", Tag = 4 });
        behaviorBox.Items.Add(new ComboBoxItem { Content = "5 - 非 Windows 二进制文件提示同意", Tag = 5 });
        SelectComboBoxItem(behaviorBox, settings.ConsentPromptBehaviorAdmin);
        uacCard.Children.Add(behaviorBox);

        var behaviorButton = CreateActionButton("应用提示行为");
        behaviorButton.Click += (_, _) => TryApply(() =>
        {
            var value = behaviorBox.SelectedItem is ComboBoxItem { Tag: int selectedValue } ? selectedValue : 5;
            NativeSettings.SetConsentPromptBehaviorAdmin(value);
            MessageBox.Show("UAC 管理员提升提示行为已写入。", "本地安全", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        uacCard.Children.Add(behaviorButton);

        var auditCard = AddSettingsCard("审核策略", "读取 auditpol /get /category:* 的当前输出。这里先提供查看，不直接批量改审核策略。");
        auditCard.Children.Add(CreateSmallLabel(Preview(settings.AuditPolicyOutput, 1800)));
        var auditButton = CreateActionButton("查看完整审核策略");
        auditButton.Click += (_, _) => TryApply(() =>
        {
            MessageBox.Show(settings.AuditPolicyOutput, "审核策略", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        auditCard.Children.Add(auditButton);
    }

    private void RenderNetworkAdvancedPage()
    {
        var profiles = NativeSettings.GetNetworkProfiles();
        if (profiles.Count == 0)
        {
            AddMessageCard("网络配置文件", "没有读取到网络配置文件。");
        }
        else
        {
            foreach (var profile in profiles)
            {
                var profileTitle = string.IsNullOrWhiteSpace(profile.Name) ? profile.InterfaceAlias : profile.Name;
                var profileCard = AddSettingsCard(profileTitle, $"{profile.NetworkCategory} · {profile.InterfaceAlias}");
                profileCard.Children.Add(CreateSmallLabel($"接口索引：{(string.IsNullOrWhiteSpace(profile.InterfaceIndex) ? "未知" : profile.InterfaceIndex)}"));
                profileCard.Children.Add(CreateSmallLabel($"IPv4 连接：{(string.IsNullOrWhiteSpace(profile.IPv4Connectivity) ? "未知" : profile.IPv4Connectivity)}"));
                profileCard.Children.Add(CreateSmallLabel($"IPv6 连接：{(string.IsNullOrWhiteSpace(profile.IPv6Connectivity) ? "未知" : profile.IPv6Connectivity)}"));

                if (string.IsNullOrWhiteSpace(profile.InterfaceAlias) || profile.NetworkCategory == "错误")
                {
                    continue;
                }

                var row = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
                var privateButton = CreateActionButton("设为专用");
                privateButton.Click += (_, _) => TryApply(() =>
                {
                    var output = NativeSettings.SetNetworkProfileCategory(profile.InterfaceAlias, "Private");
                    MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络配置文件已设为专用。" : output, "网络高级", MessageBoxButton.OK, MessageBoxImage.Information);
                });
                row.Children.Add(privateButton);

                var publicButton = CreateActionButton("设为公用");
                publicButton.Click += (_, _) => TryApply(() =>
                {
                    var output = NativeSettings.SetNetworkProfileCategory(profile.InterfaceAlias, "Public");
                    MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络配置文件已设为公用。" : output, "网络高级", MessageBoxButton.OK, MessageBoxImage.Information);
                });
                row.Children.Add(publicButton);
                profileCard.Children.Add(row);
            }
        }

        var routeCard = AddSettingsCard("IPv4 路由", "添加或删除持久化之外的当前 IPv4 路由。需要管理员权限。");
        routeCard.Children.Add(CreateSmallLabel("目标前缀，例如 0.0.0.0/0 或 192.168.50.0/24"));
        var destinationBox = CreateTextInput("0.0.0.0/0");
        destinationBox.Width = 220;
        destinationBox.HorizontalAlignment = HorizontalAlignment.Left;
        routeCard.Children.Add(destinationBox);

        routeCard.Children.Add(CreateSmallLabel("下一跳，例如 192.168.1.1"));
        var nextHopBox = CreateTextInput(string.Empty);
        nextHopBox.Width = 220;
        nextHopBox.HorizontalAlignment = HorizontalAlignment.Left;
        routeCard.Children.Add(nextHopBox);

        routeCard.Children.Add(CreateSmallLabel("接口别名，例如 Ethernet"));
        var interfaceBox = CreateTextInput(profiles.FirstOrDefault(profile => !string.IsNullOrWhiteSpace(profile.InterfaceAlias))?.InterfaceAlias ?? string.Empty);
        interfaceBox.Width = 260;
        interfaceBox.HorizontalAlignment = HorizontalAlignment.Left;
        routeCard.Children.Add(interfaceBox);

        routeCard.Children.Add(CreateSmallLabel("跃点数，可留空"));
        var metricBox = CreateTextInput(string.Empty);
        metricBox.Width = 120;
        metricBox.HorizontalAlignment = HorizontalAlignment.Left;
        routeCard.Children.Add(metricBox);

        var routeRow = new WrapPanel();
        var addRouteButton = CreateActionButton("添加路由");
        addRouteButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.AddIpv4Route(destinationBox.Text, nextHopBox.Text, interfaceBox.Text, metricBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "IPv4 路由添加命令已发送。" : output, "网络高级", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        routeRow.Children.Add(addRouteButton);

        var deleteRouteButton = CreateActionButton("删除路由");
        deleteRouteButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要删除 {destinationBox.Text} -> {nextHopBox.Text} 吗？", "网络高级", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.DeleteIpv4Route(destinationBox.Text, nextHopBox.Text, interfaceBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "IPv4 路由删除命令已发送。" : output, "网络高级", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        routeRow.Children.Add(deleteRouteButton);
        routeCard.Children.Add(routeRow);

        var routes = NativeSettings.GetIpv4Routes();
        if (routes.Count == 0)
        {
            AddMessageCard("当前 IPv4 路由", "没有读取到 IPv4 路由。");
            return;
        }

        foreach (var route in routes.Take(80))
        {
            AddInfoCard($"{route.DestinationPrefix} -> {(string.IsNullOrWhiteSpace(route.NextHop) ? "本地链路" : route.NextHop)}",
            [
                ("接口", route.InterfaceAlias),
                ("接口索引", route.InterfaceIndex),
                ("跃点数", route.RouteMetric),
                ("协议", route.Protocol),
                ("策略存储", route.PolicyStore)
            ]);
        }
    }

    private void RenderSharingPage()
    {
        var shares = NativeSettings.GetSmbShares();
        var firewallCard = AddSettingsCard("共享防火墙规则", "控制文件和打印共享、网络发现相关防火墙规则。需要管理员权限。");
        firewallCard.Children.Add(CreateSmallLabel(NativeSettings.GetSharingFirewallStatus()));

        var firewallRow = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        var enableFileSharingButton = CreateActionButton("启用文件共享");
        enableFileSharingButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetFileAndPrinterSharingFirewallRules(true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "文件和打印共享规则已启用。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(enableFileSharingButton);

        var disableFileSharingButton = CreateActionButton("关闭文件共享");
        disableFileSharingButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要关闭文件和打印共享防火墙规则吗？", "共享和 SMB", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SetFileAndPrinterSharingFirewallRules(false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "文件和打印共享规则已关闭。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(disableFileSharingButton);

        var enableDiscoveryButton = CreateActionButton("启用网络发现");
        enableDiscoveryButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetNetworkDiscoveryFirewallRules(true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络发现规则已启用。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(enableDiscoveryButton);

        var disableDiscoveryButton = CreateActionButton("关闭网络发现");
        disableDiscoveryButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要关闭网络发现防火墙规则吗？", "共享和 SMB", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SetNetworkDiscoveryFirewallRules(false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络发现规则已关闭。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(disableDiscoveryButton);
        firewallCard.Children.Add(firewallRow);

        var createCard = AddSettingsCard("创建 SMB 共享", "创建本机文件夹共享。共享权限不是 NTFS 权限，实际访问还会受文件系统 ACL 限制。");
        createCard.Children.Add(CreateSmallLabel("共享名称"));
        var shareNameBox = CreateTextInput(string.Empty);
        shareNameBox.Width = 260;
        shareNameBox.HorizontalAlignment = HorizontalAlignment.Left;
        createCard.Children.Add(shareNameBox);

        createCard.Children.Add(CreateSmallLabel("本地路径，例如 C:\\Share"));
        var pathBox = CreateTextInput(string.Empty);
        pathBox.Width = 520;
        pathBox.HorizontalAlignment = HorizontalAlignment.Left;
        createCard.Children.Add(pathBox);

        createCard.Children.Add(CreateSmallLabel("说明"));
        var descriptionBox = CreateTextInput(string.Empty);
        descriptionBox.Width = 520;
        descriptionBox.HorizontalAlignment = HorizontalAlignment.Left;
        createCard.Children.Add(descriptionBox);

        createCard.Children.Add(CreateSmallLabel("访问主体，默认 Everyone"));
        var accountBox = CreateTextInput("Everyone");
        accountBox.Width = 260;
        accountBox.HorizontalAlignment = HorizontalAlignment.Left;
        createCard.Children.Add(accountBox);

        createCard.Children.Add(CreateSmallLabel("共享权限"));
        var accessBox = new ComboBox
        {
            Width = 180,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        accessBox.Items.Add(new ComboBoxItem { Content = "读取", Tag = "Read" });
        accessBox.Items.Add(new ComboBoxItem { Content = "更改", Tag = "Change" });
        accessBox.Items.Add(new ComboBoxItem { Content = "完全控制", Tag = "Full" });
        SelectComboBoxItem(accessBox, "Change");
        createCard.Children.Add(accessBox);

        var createButton = CreateActionButton("创建共享");
        createButton.Click += (_, _) => TryApply(() =>
        {
            var access = accessBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "Change";
            var output = NativeSettings.CreateSmbShare(shareNameBox.Text, pathBox.Text, descriptionBox.Text, access, accountBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "SMB 共享已创建。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        createCard.Children.Add(createButton);

        if (shares.Count == 0)
        {
            AddMessageCard("当前 SMB 共享", "没有读取到 SMB 共享。请确认 SMB PowerShell 模块可用。");
        }
        else
        {
            foreach (var share in shares.Take(120))
            {
                var title = share.Special ? $"{share.Name}（系统共享）" : share.Name;
                var shareCard = AddSettingsCard(title, $"{share.ShareState} · 当前用户 {share.CurrentUsers}");
                shareCard.Children.Add(CreateSmallLabel($"路径：{(string.IsNullOrWhiteSpace(share.Path) ? "未指定" : share.Path)}"));
                if (!string.IsNullOrWhiteSpace(share.Description))
                {
                    shareCard.Children.Add(CreateSmallLabel($"说明：{share.Description}"));
                }

                shareCard.Children.Add(CreateSmallLabel($"枚举模式：{share.FolderEnumerationMode}"));
                shareCard.Children.Add(CreateSmallLabel($"缓存模式：{share.CachingMode}"));

                if (share.Special || share.ShareState == "错误" || string.IsNullOrWhiteSpace(share.Name))
                {
                    continue;
                }

                var deleteButton = CreateActionButton("删除共享");
                deleteButton.Click += (_, _) => TryApply(() =>
                {
                    if (MessageBox.Show($"确认要删除共享 {share.Name} 吗？不会删除磁盘上的文件。", "共享和 SMB", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    var output = NativeSettings.RemoveSmbShare(share.Name);
                    MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "SMB 共享已删除。" : output, "共享和 SMB", MessageBoxButton.OK, MessageBoxImage.Information);
                });
                shareCard.Children.Add(deleteButton);
            }
        }

        foreach (var service in NativeSettings.GetServiceSnapshots("LanmanServer", "LanmanWorkstation", "FDResPub", "fdPHost", "SSDPSRV", "upnphost"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderServerRemoteManagementPage()
    {
        var settings = NativeSettings.GetRemoteManagementSettings();
        AddInfoCard("服务状态",
        [
            ("WinRM", settings.WinRmState),
            ("Remote Registry", settings.RemoteRegistryState)
        ]);

        AddToggle(
            "启用 WinRM 服务",
            "把 WinRM 服务启动类型设为自动；关闭时设为禁用。服务启动/停止可以后续再补。",
            settings.WinRmEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteManagementSettings();
                NativeSettings.SaveRemoteManagementSettings(current with { WinRmEnabled = value });
            });

        AddToggle(
            "启用 Remote Registry 服务",
            "把 Remote Registry 服务启动类型设为手动；关闭时设为禁用。",
            settings.RemoteRegistryEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteManagementSettings();
                NativeSettings.SaveRemoteManagementSettings(current with { RemoteRegistryEnabled = value });
            });

        AddToggle(
            "启用远程桌面",
            "写入远程桌面核心开关。防火墙规则可在远程桌面页面中单独控制。",
            settings.RemoteDesktopEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteManagementSettings();
                NativeSettings.SaveRemoteManagementSettings(current with { RemoteDesktopEnabled = value });
            });

        AddToggle(
            "要求网络级别身份验证",
            "控制 RDP Network Level Authentication。",
            settings.NetworkLevelAuthenticationEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteManagementSettings();
                NativeSettings.SaveRemoteManagementSettings(current with { NetworkLevelAuthenticationEnabled = value });
            });
    }

    private void RenderServerFeaturesPage()
    {
        var features = NativeSettings.GetServerFeatures();
        if (features.Count == 0)
        {
            AddMessageCard("角色和功能", "没有读取到 DISM 功能列表。请确认 dism.exe 可用，并以足够权限运行。");
            return;
        }

        AddMessageCard("角色和功能", $"读取到 {features.Count} 个 Windows 功能。当前页面先只读，后续可以加安装/卸载按钮。");
        foreach (var feature in features.Take(180))
        {
            AddSettingsCard(feature.Name, feature.State);
        }

        if (features.Count > 180)
        {
            AddMessageCard("列表已截断", "为了保持界面流畅，当前只显示前 180 个功能。后续可以加搜索和分页。");
        }
    }

    private void RenderServerServicesPage()
    {
        AddMessageCard("重要服务", "这些是 Server Core 作为工作站使用时常见的基础服务。可以直接修改启动类型、启动或停止。");
        foreach (var service in NativeSettings.GetImportantServerServices())
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderServerWindowsUpdatePage()
    {
        var settings = NativeSettings.GetWindowsUpdateServerSettings();
        AddInfoCard("更新服务",
        [
            ("Windows Update 状态", settings.WindowsUpdateServiceState),
            ("Windows Update 启动类型", settings.WindowsUpdateServiceStartup),
            ("BITS 状态", settings.BitsServiceState),
            ("BITS 启动类型", settings.BitsServiceStartup),
            ("需要重启", settings.RebootRequired ? "是" : "否")
        ]);

        AddToggle(
            "启用自动更新",
            "写入 Windows Update 策略 NoAutoUpdate。需要管理员权限。",
            settings.AutomaticUpdatesEnabled,
            value =>
            {
                var current = NativeSettings.GetWindowsUpdateServerSettings();
                NativeSettings.SaveWindowsUpdateServerSettings(current with { AutomaticUpdatesEnabled = value });
            });

        var card = AddSettingsCard("自动更新模式", "写入 Windows Update 策略 AUOptions。");
        var modeBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        modeBox.Items.Add(new ComboBoxItem { Content = "2 - 通知下载和自动安装", Tag = 2 });
        modeBox.Items.Add(new ComboBoxItem { Content = "3 - 自动下载并通知安装", Tag = 3 });
        modeBox.Items.Add(new ComboBoxItem { Content = "4 - 自动下载并计划安装", Tag = 4 });
        modeBox.Items.Add(new ComboBoxItem { Content = "5 - 允许本地管理员选择设置", Tag = 5 });
        SelectComboBoxItem(modeBox, settings.AutoUpdateMode);
        card.Children.Add(modeBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetWindowsUpdateServerSettings();
            NativeSettings.SaveWindowsUpdateServerSettings(current with { AutoUpdateMode = GetSelectedInt(modeBox) });
            MessageBox.Show("Windows Update 策略已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);

        var toolsCard = AddSettingsCard("更新操作", "使用 Windows Update Agent 扫描、下载并安装系统更新。扫描和安装可能需要较长时间。");
        var toolsRow = new WrapPanel();

        var scanButton = CreateActionButton("扫描更新");
        scanButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ScanWindowsUpdates();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "扫描完成，没有返回输出。" : output, "Windows 更新", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(scanButton);

        var downloadButton = CreateActionButton("下载更新");
        downloadButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.DownloadWindowsUpdates();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "下载命令已完成，没有返回输出。" : output, "Windows 更新", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(downloadButton);

        var installButton = CreateActionButton("安装已下载更新");
        installButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.InstallDownloadedWindowsUpdates();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "安装命令已完成，没有返回输出。" : output, "Windows 更新", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(installButton);

        var refreshButton = CreateActionButton("刷新策略");
        refreshButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.RefreshWindowsUpdateSettings();
            MessageBox.Show(output, "Windows 更新", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(refreshButton);
        toolsCard.Children.Add(toolsRow);

        foreach (var service in NativeSettings.GetServiceSnapshots("wuauserv", "BITS", "UsoSvc", "DoSvc"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderServerEventLogsPage()
    {
        var card = AddSettingsCard("事件日志", "查看常用 Windows 事件日志的基本信息和最近事件，也可以清空指定日志。");
        card.Children.Add(CreateSmallLabel("日志"));
        var logBox = new ComboBox
        {
            Width = 240,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var logName in new[] { "System", "Application", "Security", "Setup", "ForwardedEvents" })
        {
            logBox.Items.Add(new ComboBoxItem { Content = logName, Tag = logName });
        }

        SelectComboBoxItem(logBox, "System");
        card.Children.Add(logBox);

        card.Children.Add(CreateSmallLabel("最近事件数量"));
        var countBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var count in new[] { 10, 20, 50, 100 })
        {
            countBox.Items.Add(new ComboBoxItem { Content = count.ToString(), Tag = count });
        }

        SelectComboBoxItem(countBox, 20);
        card.Children.Add(countBox);

        var row = new WrapPanel();
        var infoButton = CreateActionButton("日志信息");
        infoButton.Click += (_, _) => TryApply(() =>
        {
            var logName = logBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "System";
            var output = NativeSettings.GetEventLogInfo(logName);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回日志信息。" : output, "事件日志", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(infoButton);

        var recentButton = CreateActionButton("最近事件");
        recentButton.Click += (_, _) => TryApply(() =>
        {
            var logName = logBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "System";
            var output = NativeSettings.GetRecentEventLogEntries(logName, GetSelectedInt(countBox));
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有读取到最近事件。" : output, "事件日志", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(recentButton);

        var clearButton = CreateActionButton("清空日志");
        clearButton.Click += (_, _) => TryApply(() =>
        {
            var logName = logBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : "System";
            if (MessageBox.Show($"确认要清空 {logName} 事件日志吗？", "事件日志", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.ClearEventLog(logName);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "事件日志已清空。" : output, "事件日志", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(clearButton);
        card.Children.Add(row);

        foreach (var service in NativeSettings.GetServiceSnapshots("EventLog"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderBitLockerPage()
    {
        var card = AddSettingsCard("BitLocker", "使用 manage-bde 查看卷状态，并临时暂停或恢复保护器。");
        card.Children.Add(CreateSmallLabel("卷，例如 C:"));
        var volumeBox = CreateTextInput("C:");
        volumeBox.Width = 160;
        volumeBox.HorizontalAlignment = HorizontalAlignment.Left;
        card.Children.Add(volumeBox);

        var row = new WrapPanel();
        var statusButton = CreateActionButton("查看状态");
        statusButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.GetBitLockerStatus(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回 BitLocker 状态。" : output, "BitLocker", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(statusButton);

        var suspendButton = CreateActionButton("暂停保护一次重启");
        suspendButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要临时暂停 {volumeBox.Text} 的 BitLocker 保护器吗？", "BitLocker", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SuspendBitLockerProtection(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "BitLocker 保护器暂停命令已发送。" : output, "BitLocker", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(suspendButton);

        var resumeButton = CreateActionButton("恢复保护");
        resumeButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ResumeBitLockerProtection(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "BitLocker 保护器恢复命令已发送。" : output, "BitLocker", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(resumeButton);
        card.Children.Add(row);

        foreach (var service in NativeSettings.GetServiceSnapshots("BDESVC"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderProcessManagerPage()
    {
        var processes = NativeSettings.GetRunningProcesses();
        AddMessageCard("进程", $"显示内存占用最高的 {processes.Count} 个进程。结束进程会立即影响正在运行的程序。");

        var killCard = AddSettingsCard("按 PID 结束进程", "用于处理列表里没有显示、但你知道 PID 的进程。");
        killCard.Children.Add(CreateSmallLabel("PID"));
        var pidBox = CreateTextInput(string.Empty);
        pidBox.Width = 160;
        pidBox.HorizontalAlignment = HorizontalAlignment.Left;
        killCard.Children.Add(pidBox);

        var killByPidButton = CreateActionButton("结束进程");
        killByPidButton.Click += (_, _) => TryApply(() =>
        {
            if (!int.TryParse(pidBox.Text, out var processId))
            {
                throw new InvalidOperationException("请输入有效 PID。");
            }

            if (MessageBox.Show($"确认要结束 PID {processId} 吗？", "进程", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.KillProcessById(processId);
            MessageBox.Show(output, "进程", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        killCard.Children.Add(killByPidButton);

        foreach (var process in processes.Take(80))
        {
            var processCard = AddSettingsCard($"{process.Name} ({process.Id})", $"{process.MemoryText} · CPU 时间 {process.CpuTime}");
            if (!string.IsNullOrWhiteSpace(process.MainWindowTitle))
            {
                processCard.Children.Add(CreateSmallLabel($"窗口：{process.MainWindowTitle}"));
            }

            if (!string.IsNullOrWhiteSpace(process.Path))
            {
                processCard.Children.Add(CreateSmallLabel($"路径：{process.Path}"));
            }

            var killButton = CreateActionButton("结束进程");
            killButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要结束 {process.Name} ({process.Id}) 吗？", "进程", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.KillProcessById(process.Id);
                MessageBox.Show(output, "进程", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            processCard.Children.Add(killButton);
        }
    }

    private void RenderPnpDevicesPage()
    {
        var filterCard = AddSettingsCard("设备类别", "默认显示全部类别的前 120 个 PnP 设备。类别筛选用于快速查看常见设备组。");
        filterCard.Children.Add(CreateSmallLabel("类别"));
        var classBox = new ComboBox
        {
            Width = 240,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };

        foreach (var item in new (string Label, string Value)[]
        {
            ("全部", string.Empty),
            ("网络适配器", "Net"),
            ("显示设备", "Display"),
            ("蓝牙", "Bluetooth"),
            ("音频", "MEDIA"),
            ("人机接口", "HIDClass"),
            ("键盘", "Keyboard"),
            ("鼠标", "Mouse"),
            ("USB", "USB"),
            ("系统设备", "System"),
            ("端口", "Ports")
        })
        {
            classBox.Items.Add(new ComboBoxItem { Content = item.Label, Tag = item.Value });
        }

        SelectComboBoxItem(classBox, string.Empty);
        filterCard.Children.Add(classBox);

        var filterActions = new WrapPanel();
        var classResultButton = CreateActionButton("查看所选类别");
        classResultButton.Click += (_, _) => TryApply(() =>
        {
            var classFilter = classBox.SelectedItem is ComboBoxItem { Tag: string value } ? value : string.Empty;
            var devices = NativeSettings.GetPnpDevices(classFilter, 60);
            var lines = devices.Select(device => $"{device.Status} · {device.Class} · {device.FriendlyName}");
            MessageBox.Show(string.Join(Environment.NewLine, lines), "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        filterActions.Children.Add(classResultButton);

        var scanButton = CreateActionButton("扫描硬件改动");
        scanButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ScanForPnpDeviceChanges();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "硬件扫描命令已发送。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
            if (_selectedPage is not null)
            {
                ShowSettingsPage(_selectedPage);
            }
        });
        filterActions.Children.Add(scanButton);
        filterCard.Children.Add(filterActions);

        var driverCard = AddSettingsCard("第三方驱动包", "读取非 Inbox 驱动包；删除和卸载操作使用 pnputil，不加 /force。通常需要管理员权限。");
        driverCard.Children.Add(CreateSmallLabel("发布名称，例如 oem42.inf"));
        var publishedNameBox = CreateTextInput(string.Empty);
        publishedNameBox.Width = 180;
        publishedNameBox.HorizontalAlignment = HorizontalAlignment.Left;
        driverCard.Children.Add(publishedNameBox);
        driverCard.Children.Add(CreateSmallLabel("备份目录"));
        var backupDirectoryBox = CreateTextInput(NativeSettings.DefaultDriverBackupDirectory);
        backupDirectoryBox.Width = 520;
        backupDirectoryBox.HorizontalAlignment = HorizontalAlignment.Left;
        driverCard.Children.Add(backupDirectoryBox);

        var driverActions = new WrapPanel();
        var listDriversButton = CreateActionButton("查看驱动包");
        listDriversButton.Click += (_, _) => TryApply(() =>
        {
            var packages = NativeSettings.GetThirdPartyDriverPackages(80);
            if (packages.Count == 0)
            {
                MessageBox.Show("没有读取到第三方驱动包。", "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var lines = packages.Select(package =>
                $"{package.PublishedName} · {package.ProviderName} · {package.ClassName} · {package.Version} · {package.OriginalFileName}");
            MessageBox.Show(string.Join(Environment.NewLine, lines), "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        driverActions.Children.Add(listDriversButton);

        var exportDriverButton = CreateActionButton("导出驱动包");
        exportDriverButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ExportDriverPackage(publishedNameBox.Text, backupDirectoryBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "驱动包导出命令已发送。" : output, "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        driverActions.Children.Add(exportDriverButton);

        var exportAllDriversButton = CreateActionButton("导出全部驱动包");
        exportAllDriversButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"要把系统中可导出的驱动包导出到 {backupDirectoryBox.Text} 吗？", "驱动包", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.ExportAllDriverPackages(backupDirectoryBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "全部驱动包导出命令已发送。" : output, "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        driverActions.Children.Add(exportAllDriversButton);

        var deleteDriverButton = CreateActionButton("删除未使用驱动包");
        deleteDriverButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要删除驱动包 {publishedNameBox.Text} 吗？如果正在使用，系统会拒绝。", "驱动包", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.DeleteDriverPackage(publishedNameBox.Text, uninstallDevices: false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "驱动包删除命令已发送。" : output, "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        driverActions.Children.Add(deleteDriverButton);

        var uninstallDriverButton = CreateActionButton("卸载并删除驱动包");
        uninstallDriverButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要卸载使用 {publishedNameBox.Text} 的设备并删除驱动包吗？这个操作可能让相关硬件停止工作。", "驱动包", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.DeleteDriverPackage(publishedNameBox.Text, uninstallDevices: true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "驱动包卸载命令已发送。" : output, "驱动包", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        driverActions.Children.Add(uninstallDriverButton);
        driverCard.Children.Add(driverActions);

        var pnpDevices = NativeSettings.GetPnpDevices(string.Empty, 120);
        if (pnpDevices.Count == 0)
        {
            AddMessageCard("PnP 设备", "没有读取到 PnP 设备。请确认 PowerShell Get-PnpDevice 可用。");
            return;
        }

        foreach (var device in pnpDevices.Take(120))
        {
            var title = string.IsNullOrWhiteSpace(device.FriendlyName) ? device.InstanceId : device.FriendlyName;
            var deviceCard = AddSettingsCard(title, $"{device.Status} · {device.Class} · Present={device.Present}");
            deviceCard.Children.Add(CreateSmallLabel($"实例 ID：{device.InstanceId}"));

            if (string.IsNullOrWhiteSpace(device.InstanceId) || device.FriendlyName == "无法读取 PnP 设备")
            {
                continue;
            }

            var row = new WrapPanel();
            var detailsButton = CreateActionButton("详细信息");
            detailsButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.GetPnpDeviceDetails(device.InstanceId);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有读取到设备详细信息。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(detailsButton);

            var ejectButton = CreateActionButton("安全移除");
            ejectButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"要请求安全移除 {title} 吗？如果设备正在使用，系统会拒绝。", "PnP 设备", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.RequestPnpDeviceEject(device.InstanceId);
                MessageBox.Show(output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            row.Children.Add(ejectButton);

            var restartButton = CreateActionButton("重启设备");
            restartButton.Click += (_, _) => TryApply(() =>
            {
                if (!ConfirmPnpDeviceAction(
                    "重启设备",
                    title,
                    device,
                    "应用会先禁用再启用该设备，网络、显示、磁盘、USB 控制器或系统设备可能会暂时中断。"))
                {
                    return;
                }

                var output = NativeSettings.RestartPnpDevice(device.InstanceId);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "设备重启命令已发送。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            row.Children.Add(restartButton);

            var enableButton = CreateActionButton("启用设备");
            enableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.EnablePnpDevice(device.InstanceId);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "设备启用命令已发送。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            row.Children.Add(enableButton);

            var disableButton = CreateActionButton("禁用设备");
            disableButton.Click += (_, _) => TryApply(() =>
            {
                if (!ConfirmPnpDeviceAction(
                    "禁用设备",
                    title,
                    device,
                    "禁用关键设备可能导致网络、输入、显示、磁盘或系统功能中断。"))
                {
                    return;
                }

                var output = NativeSettings.DisablePnpDevice(device.InstanceId);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "设备禁用命令已发送。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            row.Children.Add(disableButton);

            var removeButton = CreateActionButton("移除设备");
            removeButton.Click += (_, _) => TryApply(() =>
            {
                if (!ConfirmPnpDeviceAction(
                    "移除设备节点",
                    title,
                    device,
                    "这不会删除驱动包，扫描硬件后设备可能会重新出现；关键设备被移除可能影响当前会话。"))
                {
                    return;
                }

                var output = NativeSettings.RemovePnpDevice(device.InstanceId);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "设备移除命令已发送。" : output, "PnP 设备", MessageBoxButton.OK, MessageBoxImage.Information);
                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            row.Children.Add(removeButton);
            deviceCard.Children.Add(row);
        }
    }

    private bool ConfirmPnpDeviceAction(string action, string title, PnpDeviceInfo device, string consequence)
    {
        var criticalPrefix = IsPotentiallyCriticalDevice(device)
            ? "这是可能影响启动、网络、磁盘、输入、显示或系统稳定性的设备。\n\n"
            : string.Empty;

        return MessageBox.Show(
            $"{criticalPrefix}确认要{action} {title} 吗？\n\n{consequence}",
            "PnP 设备",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No) == MessageBoxResult.Yes;
    }

    private static bool IsPotentiallyCriticalDevice(PnpDeviceInfo device)
    {
        var deviceClass = device.Class ?? string.Empty;
        var text = $"{device.FriendlyName} {device.InstanceId}".ToUpperInvariant();
        var criticalClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Computer",
            "DiskDrive",
            "Display",
            "HDC",
            "Keyboard",
            "Mouse",
            "Net",
            "Processor",
            "SCSIAdapter",
            "System",
            "USB"
        };

        if (criticalClasses.Contains(deviceClass))
        {
            return true;
        }

        return text.Contains("ROOT\\", StringComparison.OrdinalIgnoreCase)
            || text.Contains("ACPI", StringComparison.OrdinalIgnoreCase)
            || text.Contains("PCI\\VEN_", StringComparison.OrdinalIgnoreCase)
            || text.Contains("BOOT", StringComparison.OrdinalIgnoreCase)
            || text.Contains("STORAGE", StringComparison.OrdinalIgnoreCase)
            || text.Contains("CONTROLLER", StringComparison.OrdinalIgnoreCase);
    }

    private void RenderDiskVolumesPage()
    {
        var volumes = NativeSettings.GetVolumes();
        if (volumes.Count == 0)
        {
            AddMessageCard("磁盘和卷", "没有读取到带盘符的卷。");
        }
        else
        {
            foreach (var volume in volumes)
            {
                AddInfoCard($"{volume.Label} ({volume.DriveLetter})",
                [
                    ("盘符", volume.DriveLetter),
                    ("文件系统", volume.FileSystem),
                    ("驱动器类型", volume.DriveType),
                    ("健康状态", volume.HealthStatus),
                    ("运行状态", volume.OperationalStatus),
                    ("可用空间", volume.FreeText),
                    ("总容量", volume.TotalText)
                ]);
            }
        }

        var card = AddSettingsCard("卷维护", "检查文件系统、分析/优化卷，并修改卷标。不会格式化磁盘，也不会修改分区。");
        card.Children.Add(CreateSmallLabel("卷，例如 C:"));
        var volumeBox = CreateTextInput("C:");
        volumeBox.Width = 160;
        volumeBox.HorizontalAlignment = HorizontalAlignment.Left;
        card.Children.Add(volumeBox);

        card.Children.Add(CreateSmallLabel("新卷标"));
        var labelBox = CreateTextInput(string.Empty);
        labelBox.Width = 260;
        labelBox.HorizontalAlignment = HorizontalAlignment.Left;
        card.Children.Add(labelBox);

        var row = new WrapPanel();
        var checkButton = CreateActionButton("检查卷");
        checkButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.CheckVolume(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "磁盘检查完成，没有返回输出。" : output, "磁盘和卷", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(checkButton);

        var analyzeButton = CreateActionButton("分析优化");
        analyzeButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.AnalyzeVolume(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "卷优化分析完成，没有返回输出。" : output, "磁盘和卷", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(analyzeButton);

        var optimizeButton = CreateActionButton("优化卷");
        optimizeButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show($"确认要优化 {volumeBox.Text} 吗？", "磁盘和卷", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.OptimizeVolume(volumeBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "卷优化命令已完成。" : output, "磁盘和卷", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(optimizeButton);

        var labelButton = CreateActionButton("设置卷标");
        labelButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetVolumeLabel(volumeBox.Text, labelBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "卷标设置命令已发送。" : output, "磁盘和卷", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(labelButton);
        card.Children.Add(row);
    }

    private void RenderScheduledTasksPage()
    {
        var filterCard = AddSettingsCard("任务路径", "默认显示前 160 个计划任务。可以输入路径缩小范围，例如 \\Microsoft\\Windows\\WindowsUpdate\\。");
        filterCard.Children.Add(CreateSmallLabel("路径"));
        var pathBox = CreateTextInput(string.Empty);
        pathBox.Width = 380;
        pathBox.HorizontalAlignment = HorizontalAlignment.Left;
        filterCard.Children.Add(pathBox);

        var filterButton = CreateActionButton("查看这个路径");
        filterButton.Click += (_, _) => TryApply(() =>
        {
            var filteredTasks = NativeSettings.GetScheduledTasks(pathBox.Text, 120);
            var lines = filteredTasks.Select(task => $"{task.State} · {task.TaskPath}{task.TaskName}");
            var output = string.Join(Environment.NewLine, lines);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "这个路径下没有读取到计划任务。" : output, "计划任务", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        filterCard.Children.Add(filterButton);

        var tasks = NativeSettings.GetScheduledTasks(string.Empty, 160);
        if (tasks.Count == 0)
        {
            AddMessageCard("计划任务", "没有读取到计划任务。请确认系统计划任务服务和 PowerShell ScheduledTasks 模块可用。");
            return;
        }

        foreach (var task in tasks.Take(120))
        {
            var taskName = string.IsNullOrWhiteSpace(task.TaskName) ? "(未命名任务)" : task.TaskName;
            var taskPath = string.IsNullOrWhiteSpace(task.TaskPath) ? "\\" : task.TaskPath;
            var summary = $"{task.State} · {taskPath}";
            if (!string.IsNullOrWhiteSpace(task.LastTaskResult))
            {
                summary += $" · 上次结果 {task.LastTaskResult}";
            }

            var taskCard = AddSettingsCard(taskName, summary);
            if (!string.IsNullOrWhiteSpace(task.Description))
            {
                taskCard.Children.Add(CreateSmallLabel(task.Description.Length > 260 ? $"{task.Description[..260]}..." : task.Description));
            }

            taskCard.Children.Add(CreateSmallLabel($"上次运行：{(string.IsNullOrWhiteSpace(task.LastRunTime) ? "未知" : task.LastRunTime)}"));
            taskCard.Children.Add(CreateSmallLabel($"下次运行：{(string.IsNullOrWhiteSpace(task.NextRunTime) ? "未知" : task.NextRunTime)}"));
            if (!string.IsNullOrWhiteSpace(task.Author))
            {
                taskCard.Children.Add(CreateSmallLabel($"作者：{task.Author}"));
            }

            if (task.State == "错误" || string.IsNullOrWhiteSpace(task.TaskName))
            {
                continue;
            }

            var row = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            var startButton = CreateActionButton("启动");
            startButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.StartScheduledTask(taskPath, taskName);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "计划任务启动命令已发送。" : output, "计划任务", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(startButton);

            var stopButton = CreateActionButton("停止");
            stopButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要停止 {taskPath}{taskName} 吗？", "计划任务", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.StopScheduledTask(taskPath, taskName);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "计划任务停止命令已发送。" : output, "计划任务", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(stopButton);

            var enableButton = CreateActionButton("启用");
            enableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.EnableScheduledTask(taskPath, taskName);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "计划任务启用命令已发送。" : output, "计划任务", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(enableButton);

            var disableButton = CreateActionButton("禁用");
            disableButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要禁用 {taskPath}{taskName} 吗？", "计划任务", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.DisableScheduledTask(taskPath, taskName);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "计划任务禁用命令已发送。" : output, "计划任务", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(disableButton);
            taskCard.Children.Add(row);
        }
    }

    private void RenderEnvironmentVariablesPage()
    {
        static string Shorten(string value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "空";
            }

            return value.Length > maxLength ? $"{value[..maxLength]}..." : value;
        }

        var editCard = AddSettingsCard("新增或修改环境变量", "修改用户变量不需要管理员权限；修改系统变量通常需要管理员权限。应用后会通知系统刷新环境。");
        editCard.Children.Add(CreateSmallLabel("目标"));
        var targetBox = new ComboBox
        {
            Width = 160,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        targetBox.Items.Add(new ComboBoxItem { Content = "用户", Tag = "User" });
        targetBox.Items.Add(new ComboBoxItem { Content = "系统", Tag = "Machine" });
        SelectComboBoxItem(targetBox, "User");
        editCard.Children.Add(targetBox);

        editCard.Children.Add(CreateSmallLabel("名称"));
        var nameBox = CreateTextInput(string.Empty);
        nameBox.Width = 300;
        nameBox.HorizontalAlignment = HorizontalAlignment.Left;
        editCard.Children.Add(nameBox);

        editCard.Children.Add(CreateSmallLabel("值"));
        var valueBox = CreateTextInput(string.Empty);
        valueBox.Width = 640;
        valueBox.HorizontalAlignment = HorizontalAlignment.Left;
        editCard.Children.Add(valueBox);

        var editRow = new WrapPanel();
        var setButton = CreateActionButton("保存变量");
        setButton.Click += (_, _) => TryApply(() =>
        {
            var target = targetBox.SelectedItem is ComboBoxItem { Tag: string selectedTarget } ? selectedTarget : "User";
            NativeSettings.SetEnvironmentVariableValue(target, nameBox.Text, valueBox.Text);
            MessageBox.Show("环境变量已保存。新进程会读取新值，已经运行的进程可能需要重启。", "环境变量", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        editRow.Children.Add(setButton);

        var deleteButton = CreateActionButton("删除变量");
        deleteButton.Click += (_, _) => TryApply(() =>
        {
            var target = targetBox.SelectedItem is ComboBoxItem { Tag: string selectedTarget } ? selectedTarget : "User";
            if (MessageBox.Show($"确认要删除 {nameBox.Text} 吗？", "环境变量", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            NativeSettings.DeleteEnvironmentVariableValue(target, nameBox.Text);
            MessageBox.Show("环境变量已删除。", "环境变量", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        editRow.Children.Add(deleteButton);
        editCard.Children.Add(editRow);

        var variables = NativeSettings.GetEnvironmentVariables();
        if (variables.Count == 0)
        {
            AddMessageCard("当前环境变量", "没有读取到用户或系统环境变量。");
            return;
        }

        foreach (var variable in variables.Take(160))
        {
            AddInfoCard($"{variable.Name} ({variable.Target})",
            [
                ("值", Shorten(variable.Value, 700))
            ]);
        }
    }

    private void RenderDisplayPage()
    {
        var displays = NativeSettings.GetDisplayInfo();
        if (displays.Count == 0)
        {
            AddMessageCard("显示器", "没有读取到活动显示器。");
            return;
        }

        foreach (var display in displays)
        {
            var modes = NativeSettings.GetDisplayModes(display.DeviceName);
            var currentMode = modes.FirstOrDefault(mode => mode.Current);
            var card = AddSettingsCard(
                display.Primary ? $"{display.FriendlyName}（主显示器）" : display.FriendlyName,
                "读取当前显示模式，并可切换到显示器和驱动报告支持的分辨率、刷新率和颜色深度。");

            card.Children.Add(CreateSmallLabel($"设备：{display.DeviceName}"));
            card.Children.Add(CreateSmallLabel($"当前：{display.Resolution} · {display.RefreshRate} · {display.ColorDepth}"));

            if (modes.Count == 0)
            {
                card.Children.Add(CreateSmallLabel("没有读取到可切换的显示模式。"));
                continue;
            }

            card.Children.Add(CreateSmallLabel("显示模式"));
            var modeBox = new ComboBox
            {
                Width = 340,
                Height = 32,
                Margin = new Thickness(0, 6, 0, 12),
                HorizontalAlignment = HorizontalAlignment.Left
            };

            foreach (var mode in modes.Take(160))
            {
                modeBox.Items.Add(new ComboBoxItem
                {
                    Content = mode.Current ? $"{mode.DisplayText}（当前）" : mode.DisplayText,
                    Tag = mode
                });
            }

            if (currentMode is not null)
            {
                SelectComboBoxItem(modeBox, currentMode);
            }
            else
            {
                modeBox.SelectedIndex = 0;
            }

            card.Children.Add(modeBox);

            var applyButton = CreateActionButton("应用显示模式");
            applyButton.Click += (_, _) => TryApply(() =>
            {
                if (modeBox.SelectedItem is not ComboBoxItem { Tag: DisplayModeInfo selectedMode })
                {
                    return;
                }

                if (selectedMode.Current)
                {
                    MessageBox.Show("当前已经是这个显示模式。", "显示", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                if (MessageBox.Show(
                    $"要把 {display.FriendlyName} 切换到 {selectedMode.DisplayText} 吗？",
                    "显示",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning,
                    MessageBoxResult.No) != MessageBoxResult.Yes)
                {
                    return;
                }

                var originalMode = NativeSettings.GetDisplayModes(display.DeviceName).FirstOrDefault(mode => mode.Current) ?? currentMode;
                var message = NativeSettings.SetDisplayMode(selectedMode);
                var keep = MessageBox.Show(
                    $"{message}\n\n是否保留新的显示模式？选择“否”会恢复之前的显示模式。",
                    "显示",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No);

                if (keep != MessageBoxResult.Yes && originalMode is not null)
                {
                    var restoreMessage = NativeSettings.SetDisplayMode(originalMode);
                    MessageBox.Show($"已恢复之前显示模式。{restoreMessage}", "显示", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                if (_selectedPage is not null)
                {
                    ShowSettingsPage(_selectedPage);
                }
            });
            card.Children.Add(applyButton);
        }

        AddMessageCard("说明", "显示模式切换使用 Windows 显示驱动报告的模式列表。缩放、夜间模式和亮度还需要后续单独实现。");
    }

    private void RenderSoundPage()
    {
        var endpoints = NativeSettings.GetAudioEndpoints();
        if (endpoints.Count == 0)
        {
            AddMessageCard("Core Audio 端点", "没有读取到现代音频端点。Server Core 上如果没有安装音频组件，这是正常情况。");
        }
        else
        {
            foreach (var endpoint in endpoints)
            {
                var defaultRoles = FormatDefaultRoles(endpoint);
                var card = AddSettingsCard(
                    $"{endpoint.Direction} - {endpoint.Name}",
                    defaultRoles == "无"
                        ? endpoint.State
                        : $"{endpoint.State} · 默认：{defaultRoles}");

                card.Children.Add(CreateSmallLabel($"默认角色：{defaultRoles}"));
                card.Children.Add(CreateSmallLabel($"端点 ID：{endpoint.Id}"));

                if (endpoint.State.Equals("活动", StringComparison.OrdinalIgnoreCase) && defaultRoles != "控制台、媒体、通信")
                {
                    var button = CreateActionButton(endpoint.Direction == "录制" ? "设为默认录音设备" : "设为默认播放设备");
                    button.Margin = new Thickness(0, 10, 0, 0);
                    button.Click += (_, _) => TryApply(() =>
                    {
                        var message = NativeSettings.SetDefaultAudioEndpoint(endpoint.Id);
                        MessageBox.Show(message, "声音", MessageBoxButton.OK, MessageBoxImage.Information);
                        if (_selectedPage is not null)
                        {
                            ShowSettingsPage(_selectedPage);
                        }
                    });
                    card.Children.Add(button);
                }
            }
        }

        var devices = NativeSettings.GetAudioDevices();
        if (devices.Count == 0)
        {
            AddMessageCard("声音设备", "没有读取到传统音频输入或输出设备。Server Core 上如果没有音频组件，这是正常情况。");
        }
        else
        {
            foreach (var group in devices.GroupBy(device => device.Direction))
            {
                foreach (var device in group)
                {
                    AddInfoCard($"{device.Direction} - {device.Name}",
                    [
                        ("设备 ID", device.DeviceId.ToString()),
                        ("方向", device.Direction)
                    ]);
                }
            }
        }

        var volume = NativeSettings.GetWaveOutVolumePercent();
        var card = AddSettingsCard("主音量", "使用传统 WinMM 接口设置默认 Wave 输出音量。某些现代音频设备可能不会响应这个接口。");
        var valueLabel = new TextBlock
        {
            Text = $"{volume}%",
            FontSize = 13,
            Foreground = _secondaryTextBrush,
            Margin = new Thickness(0, 6, 0, 0)
        };
        var slider = new Slider
        {
            Minimum = 0,
            Maximum = 100,
            TickFrequency = 5,
            IsSnapToTickEnabled = true,
            Value = volume,
            Width = 320,
            Margin = new Thickness(0, 8, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        slider.ValueChanged += (_, _) => valueLabel.Text = $"{(int)slider.Value}%";
        card.Children.Add(slider);
        card.Children.Add(valueLabel);

        var applyButton = CreateActionButton("应用");
        applyButton.Margin = new Thickness(0, 12, 0, 0);
        applyButton.Click += (_, _) => TryApply(() => NativeSettings.SetWaveOutVolumePercent((int)slider.Value));
        card.Children.Add(applyButton);

        static string FormatDefaultRoles(AudioEndpointInfo endpoint)
        {
            var roles = new List<string>();
            if (endpoint.DefaultConsole)
            {
                roles.Add("控制台");
            }

            if (endpoint.DefaultMultimedia)
            {
                roles.Add("媒体");
            }

            if (endpoint.DefaultCommunications)
            {
                roles.Add("通信");
            }

            return roles.Count == 0 ? "无" : string.Join("、", roles);
        }
    }

    private void RenderBackgroundPage()
    {
        var card = AddSettingsCard("桌面背景", "选择本地图片并直接写入 Windows 桌面背景设置。");

        var pathBox = new TextBox
        {
            Text = NativeSettings.CurrentWallpaperPath,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 8),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        card.Children.Add(pathBox);

        var buttonRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 12)
        };

        var browseButton = CreateActionButton("浏览");
        browseButton.Click += (_, _) =>
        {
            var dialog = new OpenFileDialog
            {
                Title = "选择桌面背景",
                Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp|所有文件|*.*"
            };

            if (dialog.ShowDialog(this) == true)
            {
                pathBox.Text = dialog.FileName;
            }
        };
        buttonRow.Children.Add(browseButton);

        card.Children.Add(buttonRow);
        card.Children.Add(CreateSmallLabel("选择契合度"));

        var layoutBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };

        foreach (var (layout, label) in GetWallpaperLayoutOptions())
        {
            layoutBox.Items.Add(new ComboBoxItem { Content = label, Tag = layout });
        }

        SelectComboBoxItem(layoutBox, NativeSettings.CurrentWallpaperLayout);
        card.Children.Add(layoutBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SetWallpaper(pathBox.Text, GetSelectedWallpaperLayout(layoutBox));
            MessageBox.Show("桌面背景已更新。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderColorsPage()
    {
        AddToggle(
            "应用使用浅色模式",
            "关闭后，支持系统主题的应用会使用深色模式。",
            NativeSettings.AppsUseLightTheme,
            value => NativeSettings.AppsUseLightTheme = value);

        AddToggle(
            "Windows 使用浅色模式",
            "控制开始菜单、任务栏和系统外壳的深浅模式。",
            NativeSettings.SystemUsesLightTheme,
            value => NativeSettings.SystemUsesLightTheme = value);

        AddToggle(
            "透明效果",
            "控制开始菜单、任务栏和窗口材质的透明效果。",
            NativeSettings.TransparencyEnabled,
            value => NativeSettings.TransparencyEnabled = value);

        AddToggle(
            "在开始菜单、任务栏和操作中心显示强调色",
            "写入当前用户的强调色显示设置。",
            NativeSettings.StartTaskbarAccentEnabled,
            value => NativeSettings.StartTaskbarAccentEnabled = value);

        AddToggle(
            "在标题栏和窗口边框显示强调色",
            "写入桌面窗口管理器的标题栏强调色设置。",
            NativeSettings.TitleBarAccentEnabled,
            value => NativeSettings.TitleBarAccentEnabled = value);

        AddMessageCard("提示", "部分颜色设置会立即生效；已经打开的应用可能需要重启后才会读取新的主题。");
    }

    private void RenderFontsPage()
    {
        var families = Fonts.SystemFontFamilies
            .Select(font => font.Source)
            .Distinct(StringComparer.CurrentCultureIgnoreCase)
            .OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        AddMessageCard("字体", $"找到 {families.Count} 个系统字体系列。当前页面先做只读列表，后面可以继续加字体预览和安装/卸载。");

        foreach (var family in families.Take(160))
        {
            var card = AddSettingsCard(family, "已安装字体系列");
            card.Children.Add(new TextBlock
            {
                Text = family,
                FontFamily = new FontFamily(family),
                FontSize = 24,
                Foreground = _textBrush,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 8, 0, 0)
            });
        }

        if (families.Count > 160)
        {
            AddMessageCard("列表已截断", "为了保持界面流畅，当前只显示前 160 个字体系列。后面可以继续加搜索。");
        }
    }

    private void RenderNotificationsPage()
    {
        AddToggle(
            "获取来自应用和其他发送者的通知",
            "直接修改当前用户的 Windows 通知总开关。",
            NativeSettings.ToastNotificationsEnabled,
            value => NativeSettings.ToastNotificationsEnabled = value);
    }

    private void RenderPowerSleepPage()
    {
        var settings = NativeSettings.GetPowerSleepSettings();
        var card = AddSettingsCard("屏幕和睡眠", "修改当前电源计划里的屏幕关闭和睡眠超时时间。0 表示从不。");

        card.Children.Add(CreateSmallLabel("接通电源后，经过以下时间关闭屏幕"));
        var displayAcBox = CreateMinutesComboBox(settings.DisplayOffPluggedInMinutes);
        card.Children.Add(displayAcBox);

        card.Children.Add(CreateSmallLabel("使用电池电源时，经过以下时间关闭屏幕"));
        var displayDcBox = CreateMinutesComboBox(settings.DisplayOffBatteryMinutes);
        card.Children.Add(displayDcBox);

        card.Children.Add(CreateSmallLabel("接通电源后，电脑经过以下时间进入睡眠状态"));
        var sleepAcBox = CreateMinutesComboBox(settings.SleepPluggedInMinutes);
        card.Children.Add(sleepAcBox);

        card.Children.Add(CreateSmallLabel("使用电池电源时，电脑经过以下时间进入睡眠状态"));
        var sleepDcBox = CreateMinutesComboBox(settings.SleepBatteryMinutes);
        card.Children.Add(sleepDcBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Margin = new Thickness(0, 8, 0, 0);
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SavePowerSleepSettings(new PowerSleepSettings(
                GetSelectedMinutes(displayAcBox),
                GetSelectedMinutes(displayDcBox),
                GetSelectedMinutes(sleepAcBox),
                GetSelectedMinutes(sleepDcBox)));

            MessageBox.Show("电源和睡眠设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderBatteryPage()
    {
        var status = NativeSettings.GetBatteryStatusInfo();
        AddInfoCard("电池状态",
        [
            ("电源状态", status.PowerLineStatus),
            ("电池状态", status.BatteryStatus),
            ("剩余电量", status.BatteryPercent),
            ("预计剩余时间", status.BatteryLifeRemaining)
        ]);

        AddMessageCard("说明", "当前页面先读取系统电源状态。Server Core 或台式机可能没有电池，这种情况下会显示无系统电池或未知。");
    }

    private void RenderTabletModePage()
    {
        var settings = NativeSettings.GetTabletModeSettings();

        AddToggle(
            "使用平板模式",
            "修改当前用户的 Immersive Shell 平板模式开关。没有触摸硬件时也可以保存该偏好。",
            settings.TabletModeEnabled,
            value =>
            {
                var current = NativeSettings.GetTabletModeSettings();
                NativeSettings.SaveTabletModeSettings(current with { TabletModeEnabled = value });
            });

        var card = AddSettingsCard("登录和平板提示", "设置登录后默认模式，以及设备切换形态时是否询问。");
        var signInBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        signInBox.Items.Add(new ComboBoxItem { Content = "0 - 根据硬件选择合适模式", Tag = 0 });
        signInBox.Items.Add(new ComboBoxItem { Content = "1 - 使用桌面模式", Tag = 1 });
        signInBox.Items.Add(new ComboBoxItem { Content = "2 - 使用平板模式", Tag = 2 });
        SelectComboBoxItem(signInBox, settings.SignInMode);
        card.Children.Add(CreateSmallLabel("登录后"));
        card.Children.Add(signInBox);

        var promptBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        promptBox.Items.Add(new ComboBoxItem { Content = "0 - 不询问也不切换", Tag = 0 });
        promptBox.Items.Add(new ComboBoxItem { Content = "1 - 切换前询问", Tag = 1 });
        promptBox.Items.Add(new ComboBoxItem { Content = "2 - 不询问并自动切换", Tag = 2 });
        SelectComboBoxItem(promptBox, settings.PromptMode);
        card.Children.Add(CreateSmallLabel("设备切换平板形态时"));
        card.Children.Add(promptBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetTabletModeSettings();
            NativeSettings.SaveTabletModeSettings(current with
            {
                SignInMode = GetSelectedInt(signInBox),
                PromptMode = GetSelectedInt(promptBox)
            });
            MessageBox.Show("平板模式设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderMultitaskingPage()
    {
        var settings = NativeSettings.GetMultitaskingSettings();

        AddToggle(
            "贴靠窗口",
            "拖动窗口到屏幕边缘时自动排列窗口。",
            settings.SnapWindowsEnabled,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { SnapWindowsEnabled = value });
            });

        AddToggle(
            "贴靠窗口时自动调整大小以填充可用空间",
            "对应 Windows 10 的 Snap Fill 行为。",
            settings.SnapFillEnabled,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { SnapFillEnabled = value });
            });

        AddToggle(
            "贴靠窗口时显示可贴靠在其旁边的内容",
            "对应 Snap Assist 建议。",
            settings.SnapAssistEnabled,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { SnapAssistEnabled = value });
            });

        AddToggle(
            "调整贴靠窗口大小时同时调整相邻贴靠窗口",
            "控制两个贴靠窗口之间的联合调整大小。",
            settings.JointResizeEnabled,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { JointResizeEnabled = value });
            });

        AddToggle(
            "在任务栏上显示所有桌面中的窗口",
            "控制虚拟桌面任务栏过滤。",
            settings.ShowTaskbarWindowsOnAllDesktops,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { ShowTaskbarWindowsOnAllDesktops = value });
            });

        AddToggle(
            "按 Alt+Tab 时显示所有桌面中的窗口",
            "控制虚拟桌面 Alt+Tab 过滤。",
            settings.ShowAltTabWindowsOnAllDesktops,
            value =>
            {
                var current = NativeSettings.GetMultitaskingSettings();
                NativeSettings.SaveMultitaskingSettings(current with { ShowAltTabWindowsOnAllDesktops = value });
            });
    }

    private void RenderRemoteDesktopPage()
    {
        var settings = NativeSettings.GetRemoteDesktopSettings();

        AddInfoCard("电脑名称",
        [
            ("电脑名称", settings.ComputerName)
        ]);

        AddToggle(
            "启用远程桌面",
            "写入系统远程桌面开关。普通权限运行时可能会失败，需要以管理员身份运行。",
            settings.RemoteDesktopEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteDesktopSettings();
                NativeSettings.SaveRemoteDesktopSettings(current with { RemoteDesktopEnabled = value });
            });

        AddToggle(
            "要求使用网络级别身份验证",
            "控制 RDP 的 Network Level Authentication 设置。普通权限运行时可能会失败。",
            settings.NetworkLevelAuthenticationEnabled,
            value =>
            {
                var current = NativeSettings.GetRemoteDesktopSettings();
                NativeSettings.SaveRemoteDesktopSettings(current with { NetworkLevelAuthenticationEnabled = value });
            });

        var firewallCard = AddSettingsCard("远程桌面防火墙", "启用或关闭系统内置远程桌面入站规则。");
        var firewallRow = new WrapPanel();

        var enableFirewallButton = CreateActionButton("启用规则");
        enableFirewallButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetRemoteDesktopFirewallRules(true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "远程桌面防火墙规则已启用。" : output, "远程桌面", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(enableFirewallButton);

        var disableFirewallButton = CreateActionButton("关闭规则");
        disableFirewallButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要关闭远程桌面入站防火墙规则吗？", "远程桌面", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SetRemoteDesktopFirewallRules(false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "远程桌面防火墙规则已关闭。" : output, "远程桌面", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(disableFirewallButton);

        var statusButton = CreateActionButton("查看规则");
        statusButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.GetRemoteDesktopFirewallRules();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回远程桌面防火墙规则。" : output, "远程桌面", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        firewallRow.Children.Add(statusButton);
        firewallCard.Children.Add(firewallRow);

        foreach (var service in NativeSettings.GetServiceSnapshots("TermService"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderStoragePage()
    {
        var drives = NativeSettings.GetDriveStorageInfo();
        if (drives.Count == 0)
        {
            AddMessageCard("本地存储", "没有找到可读取的本地磁盘。");
        }
        else
        {
            foreach (var drive in drives)
            {
                var card = AddSettingsCard($"{drive.Label} ({drive.Name})", $"{drive.UsedText} 已用，共 {drive.TotalText}。可用空间：{drive.FreeText}。文件系统：{drive.DriveFormat}");
                card.Children.Add(new ProgressBar
                {
                    Width = 360,
                    Height = 10,
                    Maximum = 100,
                    Value = Math.Clamp(drive.UsedPercent, 0, 100),
                    Margin = new Thickness(0, 10, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left
                });
            }
        }

        var settings = NativeSettings.GetStorageSettings();
        var senseCard = AddSettingsCard("存储感知", "控制当前用户的 Storage Sense 自动清理设置。");

        var enableSense = new CheckBox
        {
            Content = "开启存储感知",
            IsChecked = settings.StorageSenseEnabled,
            FontSize = 13,
            Margin = new Thickness(0, 10, 0, 8)
        };
        senseCard.Children.Add(enableSense);

        var cleanupTemp = new CheckBox
        {
            Content = "删除我的应用未使用的临时文件",
            IsChecked = settings.TemporaryFilesCleanupEnabled,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 12)
        };
        senseCard.Children.Add(cleanupTemp);

        senseCard.Children.Add(CreateSmallLabel("运行存储感知"));
        var cadenceBox = new ComboBox
        {
            Width = 240,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        cadenceBox.Items.Add(new ComboBoxItem { Content = "Windows 决定", Tag = 0 });
        cadenceBox.Items.Add(new ComboBoxItem { Content = "每天", Tag = 1 });
        cadenceBox.Items.Add(new ComboBoxItem { Content = "每周", Tag = 7 });
        cadenceBox.Items.Add(new ComboBoxItem { Content = "每月", Tag = 30 });
        SelectComboBoxItem(cadenceBox, settings.CadenceDays);
        senseCard.Children.Add(cadenceBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveStorageSettings(new StorageSettings(
                enableSense.IsChecked == true,
                cleanupTemp.IsChecked == true,
                GetSelectedInt(cadenceBox)));

            MessageBox.Show("存储设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        senseCard.Children.Add(applyButton);

        foreach (var target in NativeSettings.GetStorageMaintenanceTargets())
        {
            AddInfoCard(target.Name,
            [
                ("路径", target.Path),
                ("可清理大小", target.SizeText),
                ("明细", target.Details)
            ]);
        }

        var maintenanceCard = AddSettingsCard("维护操作", "清理临时文件、回收站、Windows Update 下载缓存，并运行组件存储维护。清理操作需要管理员权限时会由系统拒绝。");
        var maintenanceRow = new WrapPanel();

        var userTempButton = CreateActionButton("清理用户临时文件");
        userTempButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要清理当前用户临时文件吗？只会处理超过一天未修改的项目。", "存储", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.CleanUserTempFiles();
            MessageBox.Show(output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(userTempButton);

        var windowsTempButton = CreateActionButton("清理 Windows 临时文件");
        windowsTempButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要清理 Windows 临时文件吗？只会处理超过一天未修改的项目。", "存储", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.CleanWindowsTempFiles();
            MessageBox.Show(output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(windowsTempButton);

        var recycleButton = CreateActionButton("清空回收站");
        recycleButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要清空回收站吗？", "存储", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.EmptyRecycleBin();
            MessageBox.Show(output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(recycleButton);

        var updateCacheButton = CreateActionButton("清理更新缓存");
        updateCacheButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要清理 Windows Update 下载缓存吗？这会临时停止 Windows Update 和 BITS 服务。", "存储", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.CleanWindowsUpdateDownloadCache();
            MessageBox.Show(output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(updateCacheButton);

        var analyzeButton = CreateActionButton("分析组件存储");
        analyzeButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.AnalyzeComponentStore();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "组件存储分析完成，没有返回输出。" : output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(analyzeButton);

        var componentCleanupButton = CreateActionButton("清理组件存储");
        componentCleanupButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要运行组件存储清理吗？此操作可能需要较长时间。", "存储", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.StartComponentCleanup();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "组件存储清理命令已完成。" : output, "存储", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        maintenanceRow.Children.Add(componentCleanupButton);

        maintenanceCard.Children.Add(maintenanceRow);
    }

    private void RenderMousePage()
    {
        var primaryCard = AddSettingsCard("选择主按钮", "直接调用 Win32 系统参数切换鼠标主按钮。");
        var primaryBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        primaryBox.Items.Add(new ComboBoxItem { Content = "左键", Tag = false });
        primaryBox.Items.Add(new ComboBoxItem { Content = "右键", Tag = true });
        SelectComboBoxItem(primaryBox, NativeSettings.MouseButtonsSwapped);
        primaryCard.Children.Add(primaryBox);

        var primaryApplyButton = CreateActionButton("应用");
        primaryApplyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.MouseButtonsSwapped = GetSelectedBoolean(primaryBox);
        });
        primaryCard.Children.Add(primaryApplyButton);

        var wheelCard = AddSettingsCard("鼠标滚轮", "设置滚轮每次滚动的行数。");
        var wheelValue = new TextBlock
        {
            FontSize = 13,
            Foreground = _secondaryTextBrush,
            Margin = new Thickness(0, 4, 0, 0)
        };
        var wheelSlider = new Slider
        {
            Minimum = 1,
            Maximum = 10,
            TickFrequency = 1,
            IsSnapToTickEnabled = true,
            Value = Math.Clamp(NativeSettings.WheelScrollLines, 1, 10),
            Width = 260,
            Margin = new Thickness(0, 8, 0, 4),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        wheelValue.Text = $"{(int)wheelSlider.Value} 行";
        wheelSlider.ValueChanged += (_, _) => wheelValue.Text = $"{(int)wheelSlider.Value} 行";
        wheelCard.Children.Add(wheelSlider);
        wheelCard.Children.Add(wheelValue);

        var wheelApplyButton = CreateActionButton("应用");
        wheelApplyButton.Margin = new Thickness(0, 12, 0, 0);
        wheelApplyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.WheelScrollLines = (int)wheelSlider.Value;
        });
        wheelCard.Children.Add(wheelApplyButton);

        AddToggle(
            "当我悬停在非活动窗口上方时对其进行滚动",
            "修改当前用户的 MouseWheelRouting 设置。",
            NativeSettings.ScrollInactiveWindows,
            value => NativeSettings.ScrollInactiveWindows = value);
    }

    private void RenderPrintersPage()
    {
        var printers = NativeSettings.GetPrinters();
        if (printers.Count == 0)
        {
            AddMessageCard("打印机和扫描仪", "没有找到已安装的打印机。");
            return;
        }

        foreach (var printer in printers)
        {
            var card = AddSettingsCard(printer.Name, printer.IsDefault ? "默认打印机" : "已安装打印机");
            if (!string.IsNullOrWhiteSpace(printer.Details))
            {
                card.Children.Add(new TextBlock
                {
                    Text = printer.Details,
                    FontSize = 12,
                    Foreground = _secondaryTextBrush,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 8, 0, 0)
                });
            }

            if (!printer.IsDefault)
            {
                var button = CreateActionButton("设为默认值");
                button.Margin = new Thickness(0, 12, 0, 0);
                button.Click += (_, _) => TryApply(() =>
                {
                    NativeSettings.SetDefaultPrinter(printer.Name);
                    MessageBox.Show("默认打印机已更新。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
                    ShowSettingsPage(_selectedPage!);
                });
                card.Children.Add(button);
            }
        }
    }

    private void RenderTypingPage()
    {
        var settings = NativeSettings.GetTypingSettings();

        AddToggle(
            "自动更正拼写错误的单词",
            "修改当前用户输入设置里的自动更正开关。",
            settings.AutocorrectMisspelledWords,
            value =>
            {
                var current = NativeSettings.GetTypingSettings();
                NativeSettings.SaveTypingSettings(current with { AutocorrectMisspelledWords = value });
            });

        AddToggle(
            "突出显示拼写错误的单词",
            "修改当前用户输入设置里的拼写检查标记开关。",
            settings.HighlightMisspelledWords,
            value =>
            {
                var current = NativeSettings.GetTypingSettings();
                NativeSettings.SaveTypingSettings(current with { HighlightMisspelledWords = value });
            });

        AddToggle(
            "在硬件键盘上键入时显示文本建议",
            "修改硬件键盘文本建议开关。",
            settings.HardwareKeyboardTextSuggestions,
            value =>
            {
                var current = NativeSettings.GetTypingSettings();
                NativeSettings.SaveTypingSettings(current with { HardwareKeyboardTextSuggestions = value });
            });
    }

    private void RenderAutoPlayPage()
    {
        AddToggle(
            "为所有媒体和设备使用自动播放",
            "直接修改当前用户的自动播放总开关。",
            NativeSettings.AutoPlayEnabled,
            value => NativeSettings.AutoPlayEnabled = value);
    }

    private void RenderUsbPage()
    {
        var settings = NativeSettings.GetUsbSettings();

        AddToggle(
            "如果连接 USB 设备时出现问题，请通知我",
            "修改当前用户的 USB 错误通知开关。",
            settings.NotifyOnUsbErrors,
            value =>
            {
                var current = NativeSettings.GetUsbSettings();
                NativeSettings.SaveUsbSettings(current with { NotifyOnUsbErrors = value });
            });
    }

    private void RenderClipboardPage()
    {
        AddToggle(
            "剪贴板历史记录",
            "按 Win + V 可查看剪贴板历史记录。此处直接修改当前用户的剪贴板历史记录开关。",
            NativeSettings.ClipboardHistoryEnabled,
            value => NativeSettings.ClipboardHistoryEnabled = value);
    }

    private void RenderSharedExperiencesPage()
    {
        var settings = NativeSettings.GetSharedExperiencesSettings();

        AddToggle(
            "附近共享",
            "控制当前用户是否允许 Nearby Sharing 通道。",
            settings.NearbySharingEnabled,
            value =>
            {
                var current = NativeSettings.GetSharedExperiencesSettings();
                NativeSettings.SaveSharedExperiencesSettings(current with { NearbySharingEnabled = value });
            });

        AddToggle(
            "跨设备共享",
            "控制当前用户的 Connected Devices Platform 跨设备体验授权。",
            settings.ShareAcrossDevicesEnabled,
            value =>
            {
                var current = NativeSettings.GetSharedExperiencesSettings();
                NativeSettings.SaveSharedExperiencesSettings(current with { ShareAcrossDevicesEnabled = value });
            });
    }

    private void RenderProxyPage()
    {
        var settings = NativeSettings.GetProxySettings();
        var card = AddSettingsCard("代理设置", "修改当前用户的 WinINet 代理配置，应用后会通知系统刷新。");

        var autoDetect = new CheckBox
        {
            Content = "自动检测设置",
            IsChecked = settings.AutomaticallyDetectSettings,
            FontSize = 13,
            Margin = new Thickness(0, 10, 0, 8)
        };
        card.Children.Add(autoDetect);

        var useScript = new CheckBox
        {
            Content = "使用设置脚本",
            IsChecked = settings.UseSetupScript,
            FontSize = 13,
            Margin = new Thickness(0, 4, 0, 6)
        };
        card.Children.Add(useScript);
        card.Children.Add(CreateSmallLabel("脚本地址"));

        var scriptBox = new TextBox
        {
            Text = settings.SetupScriptAddress,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        card.Children.Add(scriptBox);

        var useProxy = new CheckBox
        {
            Content = "使用代理服务器",
            IsChecked = settings.UseProxyServer,
            FontSize = 13,
            Margin = new Thickness(0, 4, 0, 6)
        };
        card.Children.Add(useProxy);
        card.Children.Add(CreateSmallLabel("代理服务器，例如 127.0.0.1:7890"));

        var proxyServerBox = new TextBox
        {
            Text = settings.ProxyServer,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        card.Children.Add(proxyServerBox);
        card.Children.Add(CreateSmallLabel("不使用代理的地址，用分号分隔"));

        var bypassBox = new TextBox
        {
            Text = settings.ProxyBypass,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 8),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        card.Children.Add(bypassBox);

        var bypassLocal = new CheckBox
        {
            Content = "不将代理服务器用于本地地址",
            IsChecked = settings.BypassLocalAddresses,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 14)
        };
        card.Children.Add(bypassLocal);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveProxySettings(new ProxySettings(
                autoDetect.IsChecked == true,
                useScript.IsChecked == true,
                scriptBox.Text,
                useProxy.IsChecked == true,
                proxyServerBox.Text,
                bypassBox.Text,
                bypassLocal.IsChecked == true));

            MessageBox.Show("代理设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderNetworkAdaptersPage(string title, Func<NetworkAdapterInfo, bool> filter)
    {
        var adapters = NativeSettings.GetNetworkAdapters().Where(filter).ToList();
        if (adapters.Count == 0)
        {
            AddMessageCard(title, "没有找到匹配的网络适配器。");
            return;
        }

        foreach (var adapter in adapters)
        {
            var card = AddSettingsCard(adapter.Name, $"{adapter.Status} · {adapter.Type} · {adapter.Speed}");
            foreach (var (label, value) in new (string Label, string Value)[]
            {
                ("说明", adapter.Description),
                ("物理地址", adapter.MacAddress),
                ("IPv4 分配", adapter.DhcpEnabled ? "DHCP" : "手动/未知"),
                ("IP 地址", adapter.IpAddresses),
                ("默认网关", adapter.Gateways),
                ("DNS 服务器", adapter.DnsServers)
            })
            {
                card.Children.Add(new TextBlock
                {
                    Text = $"{label}: {(string.IsNullOrWhiteSpace(value) ? "未配置" : value)}",
                    FontSize = 13,
                    Foreground = _secondaryTextBrush,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 4, 0, 0)
                });
            }

            var row = new WrapPanel
            {
                Margin = new Thickness(0, 12, 0, 0)
            };

            var enableButton = CreateActionButton("启用");
            enableButton.Margin = new Thickness(0, 0, 8, 0);
            enableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetNetworkAdapterEnabled(adapter.Name, true);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络适配器启用命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(enableButton);

            var disableButton = CreateActionButton("禁用");
            disableButton.Margin = new Thickness(0, 0, 8, 0);
            disableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetNetworkAdapterEnabled(adapter.Name, false);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "网络适配器禁用命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(disableButton);

            var renewButton = CreateActionButton("续租 IP");
            renewButton.Margin = new Thickness(0, 0, 8, 0);
            renewButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.RenewNetworkAdapterAddress(adapter.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "IP 续租命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(renewButton);

            var flushDnsButton = CreateActionButton("刷新 DNS");
            flushDnsButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.FlushDnsCache();
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "DNS 缓存刷新命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(flushDnsButton);

            card.Children.Add(row);

            card.Children.Add(CreateSmallLabel("静态 IPv4"));
            var ipBox = CreateTextInput(string.Empty);
            ipBox.Width = 220;
            ipBox.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(ipBox);

            card.Children.Add(CreateSmallLabel("子网掩码"));
            var maskBox = CreateTextInput("255.255.255.0");
            maskBox.Width = 220;
            maskBox.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(maskBox);

            card.Children.Add(CreateSmallLabel("默认网关"));
            var gatewayBox = CreateTextInput(string.Empty);
            gatewayBox.Width = 220;
            gatewayBox.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(gatewayBox);

            var addressRow = new WrapPanel();
            var dhcpButton = CreateActionButton("使用 DHCP");
            dhcpButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetNetworkAdapterDhcp(adapter.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "DHCP 配置命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            addressRow.Children.Add(dhcpButton);

            var staticButton = CreateActionButton("设置静态 IPv4");
            staticButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要修改 {adapter.Name} 的 IPv4 地址吗？", "网络适配器", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.SetNetworkAdapterStaticIpv4(adapter.Name, ipBox.Text, maskBox.Text, gatewayBox.Text);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "静态 IPv4 配置命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            addressRow.Children.Add(staticButton);
            card.Children.Add(addressRow);

            card.Children.Add(CreateSmallLabel("首选 DNS"));
            var primaryDnsBox = CreateTextInput(string.Empty);
            primaryDnsBox.Width = 220;
            primaryDnsBox.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(primaryDnsBox);

            card.Children.Add(CreateSmallLabel("备用 DNS"));
            var secondaryDnsBox = CreateTextInput(string.Empty);
            secondaryDnsBox.Width = 220;
            secondaryDnsBox.HorizontalAlignment = HorizontalAlignment.Left;
            card.Children.Add(secondaryDnsBox);

            var dnsRow = new WrapPanel();
            var dnsDhcpButton = CreateActionButton("DNS 自动获取");
            dnsDhcpButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetNetworkAdapterDnsDhcp(adapter.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "DNS 自动获取命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            dnsRow.Children.Add(dnsDhcpButton);

            var dnsButton = CreateActionButton("设置 DNS");
            dnsButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.SetNetworkAdapterDnsServers(adapter.Name, primaryDnsBox.Text, secondaryDnsBox.Text);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "DNS 配置命令已发送。" : output, "网络适配器", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            dnsRow.Children.Add(dnsButton);
            card.Children.Add(dnsRow);
        }
    }

    private void RenderFocusAssistPage()
    {
        AddToggle(
            "显示应用和系统通知",
            "Focus Assist 依赖通知平台。这里先控制当前用户通知总开关，并显示通知服务状态。",
            NativeSettings.ToastNotificationsEnabled,
            value => NativeSettings.ToastNotificationsEnabled = value);

        RenderServiceStatusPage("通知平台服务", "Focus Assist 的规则存储在系统通知平台内部，当前页面不打开 UWP 设置。", "WpnService", "WpnUserService");
    }

    private void RenderProjectionPage()
    {
        var displays = NativeSettings.GetDisplayInfo();
        if (displays.Count == 0)
        {
            AddMessageCard("活动显示器", "没有读取到活动显示器。");
        }
        else
        {
            foreach (var display in displays)
            {
                AddInfoCard(display.Primary ? $"{display.FriendlyName}（主显示器）" : display.FriendlyName,
                [
                    ("设备名", display.DeviceName),
                    ("分辨率", display.Resolution),
                    ("刷新率", display.RefreshRate),
                    ("颜色深度", display.ColorDepth)
                ]);
            }
        }

        RenderServiceStatusPage("投影相关服务", "无线投影还依赖显卡、WLAN 驱动和 Wireless Display 可选功能。", "WlanSvc", "DeviceAssociationService");
    }

    private void RenderTouchpadPage()
    {
        var settings = NativeSettings.GetTouchpadSettings();

        AddToggle(
            "连接鼠标时保持触摸板开启",
            "修改 Precision Touchpad 当前用户偏好。没有精确式触摸板时系统可能忽略该值。",
            settings.LeaveOnWithMouse,
            value =>
            {
                var current = NativeSettings.GetTouchpadSettings();
                NativeSettings.SaveTouchpadSettings(current with { LeaveOnWithMouse = value });
            });

        var card = AddSettingsCard("触摸板灵敏度和速度", "写入当前用户 Precision Touchpad 偏好。");
        card.Children.Add(CreateSmallLabel("触摸板灵敏度"));
        var sensitivityBox = new ComboBox
        {
            Width = 320,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        sensitivityBox.Items.Add(new ComboBoxItem { Content = "0 - 最高灵敏度", Tag = 0 });
        sensitivityBox.Items.Add(new ComboBoxItem { Content = "1 - 高灵敏度", Tag = 1 });
        sensitivityBox.Items.Add(new ComboBoxItem { Content = "2 - 中等灵敏度", Tag = 2 });
        sensitivityBox.Items.Add(new ComboBoxItem { Content = "3 - 低灵敏度", Tag = 3 });
        SelectComboBoxItem(sensitivityBox, settings.Sensitivity);
        card.Children.Add(sensitivityBox);

        card.Children.Add(CreateSmallLabel("光标速度"));
        var speedBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var speed in Enumerable.Range(1, 20))
        {
            speedBox.Items.Add(new ComboBoxItem { Content = speed.ToString(), Tag = speed });
        }

        SelectComboBoxItem(speedBox, settings.CursorSpeed);
        card.Children.Add(speedBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetTouchpadSettings();
            NativeSettings.SaveTouchpadSettings(current with
            {
                Sensitivity = GetSelectedInt(sensitivityBox),
                CursorSpeed = GetSelectedInt(speedBox)
            });
            MessageBox.Show("触摸板设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderLockScreenPage()
    {
        var settings = NativeSettings.GetLockScreenSettings();

        AddInfoCard("锁屏策略",
        [
            ("策略锁屏图片", settings.LockScreenImage)
        ]);

        AddToggle(
            "Windows 聚焦锁屏",
            "修改当前用户的锁屏聚焦图片开关。",
            settings.SpotlightEnabled,
            value =>
            {
                var current = NativeSettings.GetLockScreenSettings();
                NativeSettings.SaveLockScreenSettings(current with { SpotlightEnabled = value });
            });

        AddToggle(
            "在锁屏上显示趣闻、提示等内容",
            "修改当前用户锁屏覆盖内容开关。",
            settings.OverlayEnabled,
            value =>
            {
                var current = NativeSettings.GetLockScreenSettings();
                NativeSettings.SaveLockScreenSettings(current with { OverlayEnabled = value });
            });
    }

    private void RenderThemesPage()
    {
        var status = NativeSettings.GetThemeStatus();
        AddInfoCard("当前主题",
        [
            ("主题文件", status.CurrentTheme),
            ("鼠标指针方案", status.CurrentCursorScheme),
            ("应用浅色模式", status.AppsUseLightTheme ? "开启" : "关闭"),
            ("系统浅色模式", status.SystemUsesLightTheme ? "开启" : "关闭"),
            ("透明效果", status.TransparencyEnabled ? "开启" : "关闭")
        ]);

        AddMessageCard("说明", "主题页先读取当前主题状态；颜色和背景已经在各自页面内可以直接修改。");
    }

    private void RenderDefaultAppsPage()
    {
        var toolsCard = AddSettingsCard("默认应用关联", "使用 DISM 导入或导出默认应用关联 XML。导入通常需要管理员权限。");
        var toolsRow = new StackPanel
        {
            Orientation = Orientation.Horizontal
        };

        var exportButton = CreateActionButton("导出 XML");
        exportButton.Margin = new Thickness(0, 0, 8, 0);
        exportButton.Click += (_, _) => TryApply(() =>
        {
            var dialog = new SaveFileDialog
            {
                Filter = "XML 文件 (*.xml)|*.xml|所有文件 (*.*)|*.*",
                FileName = "DefaultAppAssociations.xml"
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            var output = NativeSettings.ExportDefaultAppAssociations(dialog.FileName);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "默认应用关联已导出。" : output, "默认应用", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(exportButton);

        var importButton = CreateActionButton("导入 XML");
        importButton.Click += (_, _) => TryApply(() =>
        {
            var dialog = new OpenFileDialog
            {
                Filter = "XML 文件 (*.xml)|*.xml|所有文件 (*.*)|*.*"
            };

            if (dialog.ShowDialog(this) != true)
            {
                return;
            }

            var output = NativeSettings.ImportDefaultAppAssociations(dialog.FileName);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "默认应用关联导入命令已发送。" : output, "默认应用", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(importButton);

        toolsCard.Children.Add(toolsRow);

        foreach (var association in NativeSettings.GetDefaultAppAssociations())
        {
            AddInfoCard(association.Target,
            [
                ("ProgId", association.ProgId),
                ("状态", association.ApplicationId)
            ]);
        }

        AddMessageCard("说明", "Windows 10 的默认应用 UserChoice 带哈希保护，直接写注册表会破坏关联，因此这里先做安全读取。");
    }

    private void RenderMapsPage()
    {
        var status = NativeSettings.GetOfflineMapsStatus();
        AddInfoCard("离线地图",
        [
            ("MapsBroker 服务", status.MapsBrokerState),
            ("MapsBroker 启动类型", status.MapsBrokerStartup),
            ("地图数据目录", status.MapDataPath),
            ("目录状态", status.MapDataPathState)
        ]);

        foreach (var service in NativeSettings.GetServiceSnapshots("MapsBroker"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderAppsForWebsitesPage()
    {
        var associations = NativeSettings.GetAppWebsiteAssociations();
        if (associations.Count == 0)
        {
            AddMessageCard("用于网站的应用", "当前用户没有配置 App URL 关联。");
            return;
        }

        foreach (var association in associations)
        {
            AddInfoCard(association.Host,
            [
                ("ProgId", association.ProgId)
            ]);
        }
    }

    private void RenderVideoPlaybackPage()
    {
        var settings = NativeSettings.GetVideoPlaybackSettings();

        AddToggle(
            "自动增强视频",
            "写入当前用户视频播放增强偏好；是否生效取决于显卡驱动和系统组件。",
            settings.AutoEnhanceEnabled,
            value =>
            {
                var current = NativeSettings.GetVideoPlaybackSettings();
                NativeSettings.SaveVideoPlaybackSettings(current with { AutoEnhanceEnabled = value });
            });

        AddToggle(
            "允许 HDR 视频播放",
            "写入当前用户 HDR 视频播放偏好；需要显示器、驱动和系统支持。",
            settings.HdrPlaybackEnabled,
            value =>
            {
                var current = NativeSettings.GetVideoPlaybackSettings();
                NativeSettings.SaveVideoPlaybackSettings(current with { HdrPlaybackEnabled = value });
            });

        var card = AddSettingsCard("使用电池时", "设置视频播放的电池优化偏好。");
        var modeBox = new ComboBox
        {
            Width = 320,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        modeBox.Items.Add(new ComboBoxItem { Content = "0 - 优化电池寿命", Tag = 0 });
        modeBox.Items.Add(new ComboBoxItem { Content = "1 - 优化视频质量", Tag = 1 });
        SelectComboBoxItem(modeBox, settings.BatteryOptimizationMode);
        card.Children.Add(modeBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetVideoPlaybackSettings();
            NativeSettings.SaveVideoPlaybackSettings(current with { BatteryOptimizationMode = GetSelectedInt(modeBox) });
            MessageBox.Show("视频播放设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderEmailAccountsPage()
    {
        RenderServiceStatusPage("电子邮件和帐户", "读取凭据、令牌和 Microsoft 帐户相关服务状态。Server Core 上部分组件可能不存在。", "TokenBroker", "VaultSvc", "wlidsvc");
    }

    private void RenderSignInOptionsPage()
    {
        var status = NativeSettings.GetSignInOptionsStatus();
        AddInfoCard("登录选项",
        [
            ("自动登录", status.AutoAdminLogon),
            ("上次登录用户", status.LastLoggedOnUser),
            ("Windows Hello 服务", status.WindowsHelloServiceState),
            ("Windows Hello 启动类型", status.WindowsHelloServiceStartup),
            ("生物识别服务", status.BiometricServiceState),
            ("生物识别启动类型", status.BiometricServiceStartup)
        ]);
    }

    private void RenderWorkplacePage()
    {
        RenderServiceStatusPage("访问工作或学校", "读取设备注册、MDM 和令牌代理相关服务状态。", "DeviceManagementEnrollmentService", "dmwappushservice", "TokenBroker");
    }

    private void RenderOtherUsersPage()
    {
        var createCard = AddSettingsCard("添加本地用户", "使用 Windows net user 创建标准本地用户。需要管理员权限。");
        createCard.Children.Add(CreateSmallLabel("用户名"));
        var userNameBox = CreateTextInput(string.Empty);
        createCard.Children.Add(userNameBox);

        createCard.Children.Add(CreateSmallLabel("密码"));
        var passwordBox = new PasswordBox
        {
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            VerticalContentAlignment = VerticalAlignment.Center
        };
        createCard.Children.Add(passwordBox);

        var createButton = CreateActionButton("添加用户");
        createButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.CreateLocalUser(userNameBox.Text, passwordBox.Password);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "用户创建命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
            passwordBox.Clear();
        });
        createCard.Children.Add(createButton);

        foreach (var account in NativeSettings.GetLocalUserAccounts())
        {
            if (account.Name.StartsWith("无法读取", StringComparison.CurrentCulture))
            {
                AddInfoCard(account.Name,
                [
                    ("来源", account.Source)
                ]);
                continue;
            }

            var card = AddSettingsCard(account.Name, account.Source);
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            var enableButton = CreateActionButton("启用");
            enableButton.Margin = new Thickness(0, 0, 8, 0);
            enableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.EnableLocalUser(account.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "用户启用命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(enableButton);

            var disableButton = CreateActionButton("禁用");
            disableButton.Margin = new Thickness(0, 0, 8, 0);
            disableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.DisableLocalUser(account.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "用户禁用命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(disableButton);

            var adminButton = CreateActionButton("设为管理员");
            adminButton.Margin = new Thickness(0, 0, 8, 0);
            adminButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.AddLocalUserToAdministrators(account.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "管理员组添加命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(adminButton);

            var removeAdminButton = CreateActionButton("移出管理员");
            removeAdminButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.RemoveLocalUserFromAdministrators(account.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "管理员组移除命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(removeAdminButton);

            card.Children.Add(row);

            card.Children.Add(CreateSmallLabel("重置密码"));
            var resetPasswordBox = new PasswordBox
            {
                Height = 32,
                Margin = new Thickness(0, 6, 0, 12),
                VerticalContentAlignment = VerticalAlignment.Center
            };
            card.Children.Add(resetPasswordBox);

            var resetButton = CreateActionButton("重置密码");
            resetButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要重置用户 {account.Name} 的密码吗？", "本地用户", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.SetLocalUserPassword(account.Name, resetPasswordBox.Password);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "密码重置命令已发送。" : output, "本地用户", MessageBoxButton.OK, MessageBoxImage.Information);
                resetPasswordBox.Clear();
            });
            card.Children.Add(resetButton);
        }
    }

    private void RenderSyncPage()
    {
        var settings = NativeSettings.GetSyncSettings();

        AddToggle(
            "同步设置",
            "写入当前用户 SettingSync 总策略。",
            settings.SyncEnabled,
            value =>
            {
                var current = NativeSettings.GetSyncSettings();
                NativeSettings.SaveSyncSettings(current with { SyncEnabled = value });
            });

        AddToggle(
            "同步主题",
            "控制主题设置同步组。",
            settings.ThemeSyncEnabled,
            value =>
            {
                var current = NativeSettings.GetSyncSettings();
                NativeSettings.SaveSyncSettings(current with { ThemeSyncEnabled = value });
            });

        AddToggle(
            "同步密码",
            "控制凭据同步组；可能会受帐户和组织策略限制。",
            settings.PasswordSyncEnabled,
            value =>
            {
                var current = NativeSettings.GetSyncSettings();
                NativeSettings.SaveSyncSettings(current with { PasswordSyncEnabled = value });
            });

        AddToggle(
            "同步语言首选项",
            "控制语言设置同步组。",
            settings.LanguageSyncEnabled,
            value =>
            {
                var current = NativeSettings.GetSyncSettings();
                NativeSettings.SaveSyncSettings(current with { LanguageSyncEnabled = value });
            });
    }

    private void RenderAssignedAccessPage()
    {
        var status = NativeSettings.GetAssignedAccessStatus();
        AddInfoCard("分配的访问权限",
        [
            ("配置状态", status.ConfigurationState)
        ]);
        AddMessageCard("配置内容", status.Configuration);
    }

    private void RenderSpeechPage()
    {
        var status = NativeSettings.GetLanguageStatus();
        AddInfoCard("语音语言基础",
        [
            ("当前区域性", status.CurrentCulture),
            ("当前界面区域性", status.CurrentUiCulture),
            ("已安装界面语言", status.InstalledUiCulture)
        ]);

        RenderServiceStatusPage("音频服务", "语音设置依赖音频输入输出和已安装语音包。", "Audiosrv", "AudioEndpointBuilder");
    }

    private void RenderMousePointerPage()
    {
        var settings = NativeSettings.GetMousePointerSettings();
        AddInfoCard("当前指针方案",
        [
            ("方案", settings.CurrentScheme)
        ]);

        var card = AddSettingsCard("指针大小和颜色", "写入当前用户辅助功能指针偏好。部分效果需要重新登录后完全刷新。");
        card.Children.Add(CreateSmallLabel("指针大小"));
        var sizeBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var size in new[] { 16, 24, 32, 48, 64, 96, 128 })
        {
            sizeBox.Items.Add(new ComboBoxItem { Content = size.ToString(), Tag = size });
        }

        SelectComboBoxItem(sizeBox, settings.CursorSize);
        card.Children.Add(sizeBox);

        card.Children.Add(CreateSmallLabel("指针颜色类型"));
        var typeBox = new ComboBox
        {
            Width = 320,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        typeBox.Items.Add(new ComboBoxItem { Content = "0 - 白色", Tag = 0 });
        typeBox.Items.Add(new ComboBoxItem { Content = "1 - 黑色", Tag = 1 });
        typeBox.Items.Add(new ComboBoxItem { Content = "2 - 反色", Tag = 2 });
        typeBox.Items.Add(new ComboBoxItem { Content = "3 - 自定义", Tag = 3 });
        SelectComboBoxItem(typeBox, settings.CursorType);
        card.Children.Add(typeBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveMousePointerSettings(new MousePointerSettings(
                GetSelectedInt(sizeBox),
                GetSelectedInt(typeBox),
                settings.CurrentScheme));
            MessageBox.Show("鼠标指针设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderTextCursorPage()
    {
        var settings = NativeSettings.GetTextCursorSettings();
        var card = AddSettingsCard("文本光标", "修改当前用户文本光标宽度和闪烁速度。");

        card.Children.Add(CreateSmallLabel("光标宽度"));
        var widthBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var width in Enumerable.Range(1, 20))
        {
            widthBox.Items.Add(new ComboBoxItem { Content = width.ToString(), Tag = width });
        }

        SelectComboBoxItem(widthBox, settings.CaretWidth);
        card.Children.Add(widthBox);

        card.Children.Add(CreateSmallLabel("闪烁速度"));
        var blinkBox = new ComboBox
        {
            Width = 320,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var value in new[] { -1, 200, 530, 900, 1200 })
        {
            blinkBox.Items.Add(new ComboBoxItem { Content = value < 0 ? "不闪烁" : $"{value} 毫秒", Tag = value });
        }

        SelectComboBoxItem(blinkBox, settings.CursorBlinkRate);
        card.Children.Add(blinkBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveTextCursorSettings(new TextCursorSettings(
                GetSelectedInt(widthBox),
                GetSelectedInt(blinkBox)));
            MessageBox.Show("文本光标设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderNarratorPage()
    {
        var settings = NativeSettings.GetNarratorSettings();

        AddToggle(
            "允许讲述人快捷键",
            "控制讲述人快捷键偏好。",
            settings.ShortcutKeyEnabled,
            value =>
            {
                var current = NativeSettings.GetNarratorSettings();
                NativeSettings.SaveNarratorSettings(current with { ShortcutKeyEnabled = value });
            });

        AddToggle(
            "允许 Win + Enter 启动讲述人",
            "控制旧版讲述人启动快捷键偏好。",
            settings.WinEnterLaunchEnabled,
            value =>
            {
                var current = NativeSettings.GetNarratorSettings();
                NativeSettings.SaveNarratorSettings(current with { WinEnterLaunchEnabled = value });
            });
    }

    private void RenderClosedCaptioningPage()
    {
        var settings = NativeSettings.GetClosedCaptioningSettings();

        AddToggle(
            "使用自定义隐藏式字幕样式",
            "写入当前用户隐藏式字幕样式开关。",
            settings.CustomStyleEnabled,
            value =>
            {
                var current = NativeSettings.GetClosedCaptioningSettings();
                NativeSettings.SaveClosedCaptioningSettings(current with { CustomStyleEnabled = value });
            });

        var card = AddSettingsCard("字幕样式", "修改字幕颜色和大小偏好。");
        card.Children.Add(CreateSmallLabel("字幕颜色"));
        var colorBox = new ComboBox
        {
            Width = 260,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        colorBox.Items.Add(new ComboBoxItem { Content = "0 - 白色", Tag = 0 });
        colorBox.Items.Add(new ComboBoxItem { Content = "1 - 黑色", Tag = 1 });
        colorBox.Items.Add(new ComboBoxItem { Content = "2 - 红色", Tag = 2 });
        colorBox.Items.Add(new ComboBoxItem { Content = "3 - 绿色", Tag = 3 });
        colorBox.Items.Add(new ComboBoxItem { Content = "4 - 蓝色", Tag = 4 });
        colorBox.Items.Add(new ComboBoxItem { Content = "5 - 黄色", Tag = 5 });
        colorBox.Items.Add(new ComboBoxItem { Content = "6 - 洋红色", Tag = 6 });
        colorBox.Items.Add(new ComboBoxItem { Content = "7 - 青色", Tag = 7 });
        SelectComboBoxItem(colorBox, settings.CaptionColor);
        card.Children.Add(colorBox);

        card.Children.Add(CreateSmallLabel("字幕大小"));
        var sizeBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        foreach (var size in new[] { 50, 100, 150, 200 })
        {
            sizeBox.Items.Add(new ComboBoxItem { Content = $"{size}%", Tag = size });
        }

        SelectComboBoxItem(sizeBox, settings.CaptionSize);
        card.Children.Add(sizeBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetClosedCaptioningSettings();
            NativeSettings.SaveClosedCaptioningSettings(current with
            {
                CaptionColor = GetSelectedInt(colorBox),
                CaptionSize = GetSelectedInt(sizeBox)
            });
            MessageBox.Show("隐藏式字幕设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderSpeechRecognitionPage()
    {
        RenderServiceStatusPage("Windows 语音识别", "读取语音识别依赖的音频服务状态。语音包和识别器取决于系统安装内容。", "Audiosrv", "AudioEndpointBuilder");
    }

    private void RenderAutomaticFileDownloadsPage()
    {
        var status = NativeSettings.GetAutomaticFileDownloadsStatus();
        AddInfoCard("自动文件下载",
        [
            ("Cloud Files 服务", status.CloudFilesServiceState),
            ("Cloud Files 启动类型", status.CloudFilesServiceStartup),
            ("同步根数量", status.SyncRootCount.ToString())
        ]);

        foreach (var service in NativeSettings.GetServiceSnapshots("CldFlt"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderFindMyDevicePage()
    {
        var status = NativeSettings.GetFindMyDeviceStatus();
        AddInfoCard("查找我的设备",
        [
            ("位置同步", status.LocationSyncEnabled ? "已启用" : "未启用"),
            ("地理位置服务", status.GeolocationServiceState),
            ("地理位置启动类型", status.GeolocationServiceStartup)
        ]);

        AddToggle(
            "启用位置同步",
            "写入查找我的设备 LocationSyncEnabled。需要管理员权限。",
            status.LocationSyncEnabled,
            NativeSettings.SetFindMyDeviceLocationSync);

        foreach (var service in NativeSettings.GetServiceSnapshots("lfsvc"))
        {
            AddServiceControlCard(service);
        }

        AddMessageCard("说明", "查找我的设备还依赖 Microsoft 帐户、位置权限和系统版本能力。当前页面不打开 UWP 设置。");
    }

    private void RenderServiceStatusPage(string title, string description, params string[] serviceNames)
    {
        AddMessageCard(title, description);
        foreach (var service in NativeSettings.GetServiceSnapshots(serviceNames))
        {
            AddServiceControlCard(service);
        }
    }

    private void AddServiceControlCard(ServiceSnapshot service)
    {
        var card = AddSettingsCard(service.DisplayName, $"{service.Name} · 当前状态：{service.State}");
        card.Children.Add(CreateSmallLabel("启动类型"));

        var startupBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        startupBox.Items.Add(new ComboBoxItem { Content = "自动", Tag = 2 });
        startupBox.Items.Add(new ComboBoxItem { Content = "手动", Tag = 3 });
        startupBox.Items.Add(new ComboBoxItem { Content = "禁用", Tag = 4 });
        SelectComboBoxItem(startupBox, ServiceStartupTypeToValue(service.StartupType));
        card.Children.Add(startupBox);

        var buttonRow = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(0, 0, 0, 0)
        };

        var applyButton = CreateActionButton("应用启动类型");
        applyButton.Margin = new Thickness(0, 0, 8, 0);
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SetServiceStartupType(service.Name, GetSelectedInt(startupBox));
            MessageBox.Show("服务启动类型已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        buttonRow.Children.Add(applyButton);

        var startButton = CreateActionButton("启动");
        startButton.Margin = new Thickness(0, 0, 8, 0);
        startButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.StartService(service.Name);
            MessageBox.Show(output, "服务控制", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        buttonRow.Children.Add(startButton);

        var stopButton = CreateActionButton("停止");
        stopButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.StopService(service.Name);
            MessageBox.Show(output, "服务控制", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        buttonRow.Children.Add(stopButton);

        card.Children.Add(buttonRow);
    }

    private void RenderRasPhoneBookPage(string title, Func<RasPhoneBookEntry, bool> filter)
    {
        var entries = NativeSettings.GetRasPhoneBookEntries()
            .Where(filter)
            .ToList();

        if (entries.Count == 0)
        {
            AddMessageCard(title, "没有在当前用户或全局 RAS 电话簿中找到对应连接。");
            return;
        }

        foreach (var entry in entries)
        {
            var card = AddSettingsCard(entry.Name, string.IsNullOrWhiteSpace(entry.Device) ? "未知设备" : entry.Device);
            foreach (var (label, value) in new (string Label, string Value)[]
            {
                ("号码/地址", string.IsNullOrWhiteSpace(entry.PhoneNumber) ? "未配置" : entry.PhoneNumber),
                ("电话簿", entry.Source)
            })
            {
                card.Children.Add(new TextBlock
                {
                    Text = $"{label}: {value}",
                    FontSize = 13,
                    Foreground = _secondaryTextBrush,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 4, 0, 0)
                });
            }

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 12, 0, 0)
            };

            var connectButton = CreateActionButton("连接");
            connectButton.Margin = new Thickness(0, 0, 8, 0);
            connectButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.ConnectRasEntry(entry.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "连接命令已发送。" : output, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(connectButton);

            var disconnectButton = CreateActionButton("断开");
            disconnectButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.DisconnectRasEntry(entry.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "断开命令已发送。" : output, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(disconnectButton);

            card.Children.Add(row);
        }
    }

    private void RenderPenPage()
    {
        var settings = NativeSettings.GetPenSettings();

        AddToggle(
            "显示 Windows Ink Workspace 建议",
            "修改当前用户的笔工作区应用建议开关。",
            settings.WorkspaceSuggestionsEnabled,
            value =>
            {
                var current = NativeSettings.GetPenSettings();
                NativeSettings.SavePenSettings(current with { WorkspaceSuggestionsEnabled = value });
            });

        AddToggle(
            "显示笔工作区按钮",
            "修改任务栏笔工作区按钮可见性偏好。",
            settings.WorkspaceButtonVisible,
            value =>
            {
                var current = NativeSettings.GetPenSettings();
                NativeSettings.SavePenSettings(current with { WorkspaceButtonVisible = value });
            });
    }

    private void RenderCurrentUserPage()
    {
        var account = NativeSettings.GetCurrentUserAccountInfo();
        AddInfoCard("当前用户",
        [
            ("用户名", account.UserName),
            ("域/计算机", account.DomainName),
            ("身份", account.IdentityName),
            ("SID", account.SecurityIdentifier),
            ("用户配置文件", account.ProfilePath)
        ]);
    }

    private void RenderLanguagePage()
    {
        var status = NativeSettings.GetLanguageStatus();
        AddInfoCard("语言状态",
        [
            ("当前区域性", status.CurrentCulture),
            ("当前界面区域性", status.CurrentUiCulture),
            ("已安装界面语言", status.InstalledUiCulture),
            ("用户语言配置", status.UserLanguageProfile)
        ]);
    }

    private void RenderKeyboardAdvancedPage()
    {
        var settings = NativeSettings.GetKeyboardAdvancedSettings();
        var card = AddSettingsCard("语言栏和输入切换", "修改当前用户的传统语言栏显示模式和输入语言切换热键。");

        card.Children.Add(CreateSmallLabel("语言栏"));
        var languageBarBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        languageBarBox.Items.Add(new ComboBoxItem { Content = "0 - 悬浮在桌面", Tag = 0 });
        languageBarBox.Items.Add(new ComboBoxItem { Content = "3 - 停靠在任务栏", Tag = 3 });
        languageBarBox.Items.Add(new ComboBoxItem { Content = "4 - 隐藏", Tag = 4 });
        SelectComboBoxItem(languageBarBox, settings.LanguageBarMode);
        card.Children.Add(languageBarBox);

        card.Children.Add(CreateSmallLabel("输入语言切换热键"));
        var hotkeyBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        hotkeyBox.Items.Add(new ComboBoxItem { Content = "1 - 左 Alt + Shift", Tag = 1 });
        hotkeyBox.Items.Add(new ComboBoxItem { Content = "2 - Ctrl + Shift", Tag = 2 });
        hotkeyBox.Items.Add(new ComboBoxItem { Content = "3 - 未分配", Tag = 3 });
        SelectComboBoxItem(hotkeyBox, settings.InputSwitchHotkey);
        card.Children.Add(hotkeyBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveKeyboardAdvancedSettings(new KeyboardAdvancedSettings(
                GetSelectedInt(languageBarBox),
                GetSelectedInt(hotkeyBox)));
            MessageBox.Show("高级键盘设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderGameBarPage()
    {
        var settings = NativeSettings.GetGameBarSettings();

        AddToggle(
            "使用 Xbox Game Bar 录制游戏剪辑、屏幕截图和广播",
            "修改当前用户 Game DVR/Game Bar 总开关。",
            settings.GameBarEnabled,
            value =>
            {
                var current = NativeSettings.GetGameBarSettings();
                NativeSettings.SaveGameBarSettings(current with { GameBarEnabled = value });
            });

        AddToggle(
            "使用控制器上的按钮打开 Xbox Game Bar",
            "控制手柄 Nexus 按钮是否打开游戏栏。",
            settings.OpenWithControllerButton,
            value =>
            {
                var current = NativeSettings.GetGameBarSettings();
                NativeSettings.SaveGameBarSettings(current with { OpenWithControllerButton = value });
            });

        AddToggle(
            "打开游戏栏时显示提示",
            "控制 Game Bar 首次或启动提示面板。",
            settings.ShowStartupTips,
            value =>
            {
                var current = NativeSettings.GetGameBarSettings();
                NativeSettings.SaveGameBarSettings(current with { ShowStartupTips = value });
            });
    }

    private void RenderGameCapturesPage()
    {
        var settings = NativeSettings.GetGameCapturesSettings();

        AddInfoCard("捕获位置",
        [
            ("保存位置", string.IsNullOrWhiteSpace(settings.CapturesFolder) ? "未知" : settings.CapturesFolder)
        ]);

        AddToggle(
            "录制游戏剪辑和屏幕截图",
            "修改当前用户的应用捕获总开关。",
            settings.CaptureEnabled,
            value =>
            {
                var current = NativeSettings.GetGameCapturesSettings();
                NativeSettings.SaveGameCapturesSettings(current with { CaptureEnabled = value });
            });

        AddToggle(
            "当我玩游戏时在后台录制",
            "控制后台录制开关。",
            settings.BackgroundRecordingEnabled,
            value =>
            {
                var current = NativeSettings.GetGameCapturesSettings();
                NativeSettings.SaveGameCapturesSettings(current with { BackgroundRecordingEnabled = value });
            });

        AddToggle(
            "录制游戏时录制音频",
            "控制捕获时是否录制音频。",
            settings.AudioCaptureEnabled,
            value =>
            {
                var current = NativeSettings.GetGameCapturesSettings();
                NativeSettings.SaveGameCapturesSettings(current with { AudioCaptureEnabled = value });
            });

        AddToggle(
            "在录制中捕获鼠标光标",
            "控制游戏捕获是否包含鼠标指针。",
            settings.CursorCaptureEnabled,
            value =>
            {
                var current = NativeSettings.GetGameCapturesSettings();
                NativeSettings.SaveGameCapturesSettings(current with { CursorCaptureEnabled = value });
            });
    }

    private void RenderGameModePage()
    {
        var settings = NativeSettings.GetGameModeSettings();

        AddToggle(
            "游戏模式",
            "控制 Windows 是否在游戏时优化后台资源使用。",
            settings.GameModeEnabled,
            value => NativeSettings.SaveGameModeSettings(new GameModeSettings(value)));
    }

    private void RenderSearchPermissionsPage()
    {
        var settings = NativeSettings.GetSearchPermissionSettings();

        var card = AddSettingsCard("安全搜索", "选择 Windows 搜索使用的安全搜索过滤级别。");
        var safeSearchBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        safeSearchBox.Items.Add(new ComboBoxItem { Content = "关", Tag = 0 });
        safeSearchBox.Items.Add(new ComboBoxItem { Content = "中等", Tag = 1 });
        safeSearchBox.Items.Add(new ComboBoxItem { Content = "严格", Tag = 2 });
        SelectComboBoxItem(safeSearchBox, settings.SafeSearchMode);
        card.Children.Add(safeSearchBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetSearchPermissionSettings();
            NativeSettings.SaveSearchPermissionSettings(current with { SafeSearchMode = GetSelectedInt(safeSearchBox) });
            MessageBox.Show("安全搜索设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);

        AddToggle(
            "Microsoft 帐户云内容搜索",
            "允许搜索包含 Microsoft 帐户云内容。",
            settings.MicrosoftAccountCloudSearchEnabled,
            value =>
            {
                var current = NativeSettings.GetSearchPermissionSettings();
                NativeSettings.SaveSearchPermissionSettings(current with { MicrosoftAccountCloudSearchEnabled = value });
            });

        AddToggle(
            "工作或学校帐户云内容搜索",
            "允许搜索包含组织帐户云内容。",
            settings.WorkOrSchoolCloudSearchEnabled,
            value =>
            {
                var current = NativeSettings.GetSearchPermissionSettings();
                NativeSettings.SaveSearchPermissionSettings(current with { WorkOrSchoolCloudSearchEnabled = value });
            });

        AddToggle(
            "此设备上的搜索历史记录",
            "允许 Windows 保存本机搜索历史。",
            settings.DeviceHistoryEnabled,
            value =>
            {
                var current = NativeSettings.GetSearchPermissionSettings();
                NativeSettings.SaveSearchPermissionSettings(current with { DeviceHistoryEnabled = value });
            });

        AddToggle(
            "允许搜索使用位置",
            "允许 Windows 搜索使用当前位置。",
            settings.SearchUsesLocation,
            value =>
            {
                var current = NativeSettings.GetSearchPermissionSettings();
                NativeSettings.SaveSearchPermissionSettings(current with { SearchUsesLocation = value });
            });
    }

    private void RenderSearchWindowsPage()
    {
        var settings = NativeSettings.GetSearchWindowsSettings();

        AddInfoCard("索引器状态",
        [
            ("Windows Search 服务启动类型", settings.SearchServiceStartup)
        ]);

        AddToggle(
            "增强模式",
            "启用后，Windows 搜索会尝试索引更多位置。不同版本的 Windows 10 对该开关的响应可能有差异。",
            settings.EnhancedSearchEnabled,
            value =>
            {
                var current = NativeSettings.GetSearchWindowsSettings();
                NativeSettings.SaveSearchWindowsSettings(current with { EnhancedSearchEnabled = value });
            });

        AddToggle(
            "索引时遵循电源设置",
            "使用电池或省电状态时降低搜索索引活动。",
            settings.RespectPowerSettings,
            value =>
            {
                var current = NativeSettings.GetSearchWindowsSettings();
                NativeSettings.SaveSearchWindowsSettings(current with { RespectPowerSettings = value });
            });
    }

    private void RenderStartupAppsPage()
    {
        var apps = NativeSettings.GetStartupApps();
        if (apps.Count == 0)
        {
            AddMessageCard("启动应用", "当前没有在 Run 注册表项中找到启动项。");
            return;
        }

        AddMessageCard("启动应用", "这里直接读取启动注册表项。当前用户启动项可以切换；所有用户启动项通常需要管理员权限，暂时只显示。");

        foreach (var app in apps)
        {
            var card = AddSettingsCard(app.Name, app.Command);
            card.Children.Add(new TextBlock
            {
                Text = app.CanModify ? "当前用户启动项" : "所有用户启动项，只读",
                FontSize = 12,
                Foreground = _secondaryTextBrush,
                Margin = new Thickness(0, 8, 0, 4)
            });

            var toggle = new CheckBox
            {
                Content = app.Enabled ? "开" : "关",
                IsChecked = app.Enabled,
                IsEnabled = app.CanModify,
                FontSize = 13,
                Margin = new Thickness(0, 4, 0, 0)
            };

            toggle.Checked += (_, _) =>
            {
                toggle.Content = "开";
                TryApply(() => NativeSettings.SetCurrentUserStartupAppEnabled(app.Name, true));
            };
            toggle.Unchecked += (_, _) =>
            {
                toggle.Content = "关";
                TryApply(() => NativeSettings.SetCurrentUserStartupAppEnabled(app.Name, false));
            };

            card.Children.Add(toggle);
        }
    }

    private void RenderAppsFeaturesPage()
    {
        var apps = NativeSettings.GetInstalledApps();
        if (apps.Count == 0)
        {
            AddMessageCard("应用和功能", "没有找到可显示的已安装应用。");
            return;
        }

        AddMessageCard("应用和功能", $"找到 {apps.Count} 个已安装应用。卸载按钮会运行应用自己注册的卸载命令。");

        foreach (var app in apps.Take(120))
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(app.Publisher))
            {
                parts.Add(app.Publisher);
            }

            if (!string.IsNullOrWhiteSpace(app.Version))
            {
                parts.Add($"版本 {app.Version}");
            }

            if (!string.IsNullOrWhiteSpace(app.Size))
            {
                parts.Add(app.Size);
            }

            if (!string.IsNullOrWhiteSpace(app.InstallDate))
            {
                parts.Add($"安装日期 {app.InstallDate}");
            }

            parts.Add(app.Source);
            var card = AddSettingsCard(app.Name, string.Join(" · ", parts));
            if (string.IsNullOrWhiteSpace(app.UninstallCommand))
            {
                card.Children.Add(CreateSmallLabel("这个应用没有提供卸载命令。"));
                continue;
            }

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 12, 0, 0)
            };

            var uninstallButton = CreateActionButton("卸载");
            uninstallButton.Margin = new Thickness(0, 0, 8, 0);
            uninstallButton.Click += (_, _) => TryApply(() =>
            {
                if (MessageBox.Show($"确认要运行 {app.Name} 的卸载程序吗？", "应用卸载", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                {
                    return;
                }

                var output = NativeSettings.UninstallApp(app, preferQuiet: false);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "卸载命令已启动。" : output, "应用卸载", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(uninstallButton);

            if (!string.IsNullOrWhiteSpace(app.QuietUninstallCommand))
            {
                var quietButton = CreateActionButton("静默卸载");
                quietButton.Click += (_, _) => TryApply(() =>
                {
                    if (MessageBox.Show($"确认要静默卸载 {app.Name} 吗？", "应用卸载", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    var output = NativeSettings.UninstallApp(app, preferQuiet: true);
                    MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "静默卸载命令已启动。" : output, "应用卸载", MessageBoxButton.OK, MessageBoxImage.Information);
                });
                row.Children.Add(quietButton);
            }

            card.Children.Add(row);
        }

        if (apps.Count > 120)
        {
            AddMessageCard("列表已截断", "为了保持界面流畅，当前只显示前 120 个应用。后面可以再加搜索和分页。");
        }
    }

    private void RenderOptionalFeaturesPage()
    {
        var features = NativeSettings.GetServerFeatures();
        if (features.Count == 0)
        {
            AddMessageCard("可选功能", "没有读取到 Windows 功能列表。请确认 dism.exe 可用。");
            return;
        }

        AddMessageCard("可选功能", $"读取到 {features.Count} 个 Windows 功能。启用或禁用功能需要管理员权限，命令使用 /NoRestart，不会自动重启。");
        foreach (var feature in features.Take(180))
        {
            var card = AddSettingsCard(feature.Name, feature.State);
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };

            var enableButton = CreateActionButton("启用");
            enableButton.Margin = new Thickness(0, 0, 8, 0);
            enableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.EnableWindowsFeature(feature.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "启用功能命令已发送。" : output, "可选功能", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(enableButton);

            var disableButton = CreateActionButton("禁用");
            disableButton.Click += (_, _) => TryApply(() =>
            {
                var output = NativeSettings.DisableWindowsFeature(feature.Name);
                MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "禁用功能命令已发送。" : output, "可选功能", MessageBoxButton.OK, MessageBoxImage.Information);
            });
            row.Children.Add(disableButton);

            card.Children.Add(row);
        }

        if (features.Count > 180)
        {
            AddMessageCard("列表已截断", "为了保持界面流畅，当前只显示前 180 个功能。后续可以加搜索和分页。");
        }
    }

    private void RenderTaskbarPage()
    {
        var settings = NativeSettings.GetTaskbarSettings();
        var card = AddSettingsCard("任务栏", "修改当前用户的 Windows 10 任务栏设置。部分设置可能需要重启 Explorer 或重新登录后完全生效。");

        var smallButtons = new CheckBox
        {
            Content = "使用小任务栏按钮",
            IsChecked = settings.UseSmallTaskbarButtons,
            FontSize = 13,
            Margin = new Thickness(0, 10, 0, 8)
        };
        card.Children.Add(smallButtons);

        var taskView = new CheckBox
        {
            Content = "显示任务视图按钮",
            IsChecked = settings.ShowTaskViewButton,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 12)
        };
        card.Children.Add(taskView);

        card.Children.Add(CreateSmallLabel("任务栏上的搜索"));
        var searchBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        searchBox.Items.Add(new ComboBoxItem { Content = "隐藏", Tag = TaskbarSearchMode.Hidden });
        searchBox.Items.Add(new ComboBoxItem { Content = "显示搜索图标", Tag = TaskbarSearchMode.IconOnly });
        searchBox.Items.Add(new ComboBoxItem { Content = "显示搜索框", Tag = TaskbarSearchMode.SearchBox });
        SelectComboBoxItem(searchBox, settings.SearchMode);
        card.Children.Add(searchBox);

        card.Children.Add(CreateSmallLabel("合并任务栏按钮"));
        var combineBox = new ComboBox
        {
            Width = 260,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        combineBox.Items.Add(new ComboBoxItem { Content = "始终合并，隐藏标签", Tag = TaskbarCombineMode.Always });
        combineBox.Items.Add(new ComboBoxItem { Content = "任务栏已满时", Tag = TaskbarCombineMode.WhenFull });
        combineBox.Items.Add(new ComboBoxItem { Content = "从不", Tag = TaskbarCombineMode.Never });
        SelectComboBoxItem(combineBox, settings.CombineMode);
        card.Children.Add(combineBox);

        var trayIcons = new CheckBox
        {
            Content = "始终在通知区域显示所有图标",
            IsChecked = settings.AlwaysShowNotificationIcons,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 14)
        };
        card.Children.Add(trayIcons);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveTaskbarSettings(new TaskbarSettings(
                smallButtons.IsChecked == true,
                taskView.IsChecked == true,
                GetSelectedTaskbarSearchMode(searchBox),
                GetSelectedTaskbarCombineMode(combineBox),
                trayIcons.IsChecked == true));

            MessageBox.Show("任务栏设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderStartPage()
    {
        var settings = NativeSettings.GetStartSettings();

        AddToggle(
            "显示最近添加的应用",
            "控制开始菜单应用列表顶部的最近添加区域。",
            settings.ShowRecentlyAddedApps,
            value =>
            {
                var current = NativeSettings.GetStartSettings();
                NativeSettings.SaveStartSettings(current with { ShowRecentlyAddedApps = value });
            });

        AddToggle(
            "显示最常用的应用",
            "控制开始菜单是否显示最常用应用列表。",
            settings.ShowMostUsedApps,
            value =>
            {
                var current = NativeSettings.GetStartSettings();
                NativeSettings.SaveStartSettings(current with { ShowMostUsedApps = value });
            });

        AddToggle(
            "在开始菜单或任务栏的跳转列表中显示最近打开的项",
            "控制最近打开的项目是否出现在开始菜单和跳转列表中。",
            settings.ShowRecentlyOpenedItems,
            value =>
            {
                var current = NativeSettings.GetStartSettings();
                NativeSettings.SaveStartSettings(current with { ShowRecentlyOpenedItems = value });
            });

        AddToggle(
            "偶尔在开始菜单中显示建议",
            "关闭后会禁用开始菜单中的建议内容。",
            settings.ShowSuggestions,
            value =>
            {
                var current = NativeSettings.GetStartSettings();
                NativeSettings.SaveStartSettings(current with { ShowSuggestions = value });
            });

        AddMessageCard("提示", "开始菜单的部分项目可能需要重新打开开始菜单，或重启 Explorer 后才会完全刷新。");
    }

    private void RenderPrivacyGeneralPage()
    {
        var settings = NativeSettings.GetPrivacyGeneralSettings();

        AddToggle(
            "允许应用使用广告 ID",
            "关闭后，应用不能使用广告 ID 提供跨应用个性化广告。",
            settings.AdvertisingIdEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyGeneralSettings();
                NativeSettings.SavePrivacyGeneralSettings(current with { AdvertisingIdEnabled = value });
            });

        AddToggle(
            "允许网站通过访问我的语言列表来提供本地相关内容",
            "对应 Windows 隐私常规里的语言列表开关。",
            settings.WebsiteLanguageListEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyGeneralSettings();
                NativeSettings.SavePrivacyGeneralSettings(current with { WebsiteLanguageListEnabled = value });
            });

        AddToggle(
            "允许 Windows 跟踪应用启动，以改进开始菜单和搜索结果",
            "修改当前用户的开始菜单应用启动跟踪设置。",
            settings.TrackAppLaunchesEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyGeneralSettings();
                NativeSettings.SavePrivacyGeneralSettings(current with { TrackAppLaunchesEnabled = value });
            });

        AddToggle(
            "在设置应用中显示建议的内容",
            "关闭后，设置应用不会显示对应的建议内容。",
            settings.SettingsSuggestedContentEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyGeneralSettings();
                NativeSettings.SavePrivacyGeneralSettings(current with { SettingsSuggestedContentEnabled = value });
            });
    }

    private void RenderPrivacySpeechPage()
    {
        var settings = NativeSettings.GetPrivacySpeechSettings();

        AddToggle(
            "联机语音识别",
            "控制当前用户是否允许 Windows 使用联机语音识别服务。",
            settings.OnlineSpeechRecognitionEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacySpeechSettings();
                NativeSettings.SavePrivacySpeechSettings(current with { OnlineSpeechRecognitionEnabled = value });
            });
    }

    private void RenderInkingTypingPrivacyPage()
    {
        var settings = NativeSettings.GetInkingTypingPrivacySettings();

        AddToggle(
            "接受个性化隐私设置",
            "对应 Windows 输入个性化的隐私确认状态。",
            settings.AcceptedPrivacyPolicy,
            value =>
            {
                var current = NativeSettings.GetInkingTypingPrivacySettings();
                NativeSettings.SaveInkingTypingPrivacySettings(current with { AcceptedPrivacyPolicy = value });
            });

        AddToggle(
            "允许隐式手写收集",
            "关闭后，Windows 会限制用于个性化的手写数据收集。",
            settings.InkCollectionEnabled,
            value =>
            {
                var current = NativeSettings.GetInkingTypingPrivacySettings();
                NativeSettings.SaveInkingTypingPrivacySettings(current with { InkCollectionEnabled = value });
            });

        AddToggle(
            "允许隐式键入收集",
            "关闭后，Windows 会限制用于个性化的键入数据收集。",
            settings.TextCollectionEnabled,
            value =>
            {
                var current = NativeSettings.GetInkingTypingPrivacySettings();
                NativeSettings.SaveInkingTypingPrivacySettings(current with { TextCollectionEnabled = value });
            });

        AddToggle(
            "使用联系人改进输入建议",
            "控制输入个性化是否可使用联系人数据。",
            settings.HarvestContactsEnabled,
            value =>
            {
                var current = NativeSettings.GetInkingTypingPrivacySettings();
                NativeSettings.SaveInkingTypingPrivacySettings(current with { HarvestContactsEnabled = value });
            });
    }

    private void RenderFeedbackDiagnosticsPage()
    {
        var settings = NativeSettings.GetFeedbackDiagnosticsSettings();

        AddInfoCard("诊断服务",
        [
            ("Connected User Experiences and Telemetry", settings.DiagnosticsTrackingServiceState),
            ("启动类型", settings.DiagnosticsTrackingServiceStartup)
        ]);

        AddToggle(
            "不要求我提供反馈",
            "写入当前用户的 SIUF 反馈频率设置。",
            settings.FeedbackRequestsDisabled,
            value =>
            {
                var current = NativeSettings.GetFeedbackDiagnosticsSettings();
                NativeSettings.SaveFeedbackDiagnosticsSettings(current with { FeedbackRequestsDisabled = value });
            });

        var card = AddSettingsCard("诊断数据级别", "写入本机 AllowTelemetry 策略。需要管理员权限，某些版本会受组策略限制。");
        var telemetryBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        telemetryBox.Items.Add(new ComboBoxItem { Content = "0 - 安全性（企业/服务器）", Tag = 0 });
        telemetryBox.Items.Add(new ComboBoxItem { Content = "1 - 必需诊断数据", Tag = 1 });
        telemetryBox.Items.Add(new ComboBoxItem { Content = "2 - 增强", Tag = 2 });
        telemetryBox.Items.Add(new ComboBoxItem { Content = "3 - 可选诊断数据", Tag = 3 });
        SelectComboBoxItem(telemetryBox, settings.DiagnosticDataLevel);
        card.Children.Add(telemetryBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetFeedbackDiagnosticsSettings();
            NativeSettings.SaveFeedbackDiagnosticsSettings(current with { DiagnosticDataLevel = GetSelectedInt(telemetryBox) });
            MessageBox.Show("诊断数据设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderActivityHistoryPage()
    {
        var settings = NativeSettings.GetActivityHistorySettings();

        AddToggle(
            "启用活动历史记录",
            "写入本机 EnableActivityFeed 策略。需要管理员权限。",
            settings.ActivityFeedEnabled,
            value =>
            {
                var current = NativeSettings.GetActivityHistorySettings();
                NativeSettings.SaveActivityHistorySettings(current with { ActivityFeedEnabled = value });
            });

        AddToggle(
            "在此设备上存储我的活动历史记录",
            "写入本机 PublishUserActivities 策略。需要管理员权限。",
            settings.PublishUserActivities,
            value =>
            {
                var current = NativeSettings.GetActivityHistorySettings();
                NativeSettings.SaveActivityHistorySettings(current with { PublishUserActivities = value });
            });

        AddToggle(
            "将活动历史记录发送给 Microsoft",
            "写入本机 UploadUserActivities 策略。需要管理员权限。",
            settings.UploadUserActivities,
            value =>
            {
                var current = NativeSettings.GetActivityHistorySettings();
                NativeSettings.SaveActivityHistorySettings(current with { UploadUserActivities = value });
            });
    }

    private void RenderEaseKeyboardPage()
    {
        var settings = NativeSettings.GetEaseKeyboardSettings();

        AddToggle(
            "粘滞键",
            "允许一次按一个键来使用键盘快捷键。",
            settings.StickyKeysEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseKeyboardSettings();
                NativeSettings.SaveEaseKeyboardSettings(current with { StickyKeysEnabled = value });
            });

        AddToggle(
            "切换键",
            "按 Caps Lock、Num Lock 或 Scroll Lock 时播放提示音。",
            settings.ToggleKeysEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseKeyboardSettings();
                NativeSettings.SaveEaseKeyboardSettings(current with { ToggleKeysEnabled = value });
            });

        AddToggle(
            "筛选键",
            "忽略短暂或重复的击键，并更改键盘重复速率。",
            settings.FilterKeysEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseKeyboardSettings();
                NativeSettings.SaveEaseKeyboardSettings(current with { FilterKeysEnabled = value });
            });
    }

    private void RenderPrivacyCapabilityPage(string title, string capability)
    {
        var settings = NativeSettings.GetPrivacyCapabilitySettings(capability);

        AddToggle(
            $"允许应用访问{title}",
            $"控制当前用户的应用是否可以访问{title}功能。",
            settings.AppAccessEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyCapabilitySettings(capability);
                NativeSettings.SavePrivacyCapabilitySettings(capability, current with { AppAccessEnabled = value });
            });

        AddToggle(
            $"允许桌面应用访问{title}",
            $"控制当前用户的传统桌面应用访问{title}的权限记录。",
            settings.DesktopAppAccessEnabled,
            value =>
            {
                var current = NativeSettings.GetPrivacyCapabilitySettings(capability);
                NativeSettings.SavePrivacyCapabilitySettings(capability, current with { DesktopAppAccessEnabled = value });
            });

        if (capability == "location")
        {
            AddMessageCard("说明", "这里不修改系统级定位服务开关，因为那个位置通常需要管理员权限。当前页面只修改当前用户的应用访问权限。");
        }
    }

    private void RenderBackgroundAppsPrivacyPage()
    {
        AddToggle(
            "允许应用在后台运行",
            "控制当前用户的后台应用总开关。",
            NativeSettings.BackgroundAppsEnabled,
            value => NativeSettings.BackgroundAppsEnabled = value);

        AddMessageCard("说明", "这里修改的是后台应用总开关。单个应用的后台权限后面可以继续扩展成列表。");
    }

    private void RenderDateTimePage()
    {
        AddInfoCard("当前日期和时间",
        [
            ("本地时间", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")),
            ("UTC 时间", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")),
            ("当前时区", TimeZoneInfo.Local.DisplayName),
            ("时区 ID", TimeZoneInfo.Local.Id),
            ("时间源", NativeSettings.CurrentTimeSource)
        ]);

        var card = AddSettingsCard("时区", "选择系统时区。此操作使用 Windows 自带 tzutil 工具，不打开 UWP 设置。");
        var timeZoneBox = new ComboBox
        {
            Width = 520,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };

        foreach (var zone in NativeSettings.GetSystemTimeZones())
        {
            timeZoneBox.Items.Add(new ComboBoxItem
            {
                Content = zone.DisplayName,
                Tag = zone.Id
            });
        }

        SelectComboBoxItem(timeZoneBox, NativeSettings.CurrentTimeZoneId);
        card.Children.Add(timeZoneBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            if (timeZoneBox.SelectedItem is not ComboBoxItem { Tag: string timeZoneId })
            {
                return;
            }

            NativeSettings.SetCurrentTimeZone(timeZoneId);
            MessageBox.Show("时区已更新。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);

        var syncCard = AddSettingsCard("网络时间", "配置 Windows Time 服务使用的 NTP 服务器，并触发同步。");
        syncCard.Children.Add(CreateSmallLabel("NTP 服务器"));
        var ntpBox = CreateTextInput("time.windows.com,0x9");
        ntpBox.Width = 360;
        ntpBox.HorizontalAlignment = HorizontalAlignment.Left;
        syncCard.Children.Add(ntpBox);

        var syncRow = new WrapPanel();
        var setServerButton = CreateActionButton("设置服务器");
        setServerButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetNtpServer(ntpBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "NTP 服务器设置命令已发送。" : output, "日期和时间", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        syncRow.Children.Add(setServerButton);

        var resyncButton = CreateActionButton("立即同步");
        resyncButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ResyncTime();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "时间同步命令已发送。" : output, "日期和时间", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        syncRow.Children.Add(resyncButton);

        var rediscoverButton = CreateActionButton("重新发现");
        rediscoverButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.RediscoverTimeSource();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "时间源重新发现命令已发送。" : output, "日期和时间", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        syncRow.Children.Add(rediscoverButton);

        var statusButton = CreateActionButton("同步状态");
        statusButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.QueryTimeSyncStatus();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回同步状态。" : output, "日期和时间", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        syncRow.Children.Add(statusButton);
        syncCard.Children.Add(syncRow);

        foreach (var service in NativeSettings.GetServiceSnapshots("W32Time"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderRegionPage()
    {
        var settings = NativeSettings.GetRegionFormatSettings();
        AddInfoCard("区域格式预览",
        [
            ("短日期", DateTime.Now.ToString(settings.ShortDatePattern)),
            ("长日期", DateTime.Now.ToString(settings.LongDatePattern)),
            ("短时间", DateTime.Now.ToString(settings.ShortTimePattern)),
            ("长时间", DateTime.Now.ToString(settings.LongTimePattern)),
            ("度量衡", settings.UseMetricSystem ? "公制" : "美制")
        ]);

        var card = AddSettingsCard("区域格式", "修改当前用户的日期、时间和度量衡格式。部分应用需要重启后才会重新读取。");

        card.Children.Add(CreateSmallLabel("短日期"));
        var shortDateBox = CreateTextInput(settings.ShortDatePattern);
        card.Children.Add(shortDateBox);

        card.Children.Add(CreateSmallLabel("长日期"));
        var longDateBox = CreateTextInput(settings.LongDatePattern);
        card.Children.Add(longDateBox);

        card.Children.Add(CreateSmallLabel("短时间"));
        var shortTimeBox = CreateTextInput(settings.ShortTimePattern);
        card.Children.Add(shortTimeBox);

        card.Children.Add(CreateSmallLabel("长时间"));
        var longTimeBox = CreateTextInput(settings.LongTimePattern);
        card.Children.Add(longTimeBox);

        card.Children.Add(CreateSmallLabel("一周的第一天"));
        var firstDayBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期一", Tag = 0 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期二", Tag = 1 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期三", Tag = 2 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期四", Tag = 3 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期五", Tag = 4 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期六", Tag = 5 });
        firstDayBox.Items.Add(new ComboBoxItem { Content = "星期日", Tag = 6 });
        SelectComboBoxItem(firstDayBox, settings.FirstDayOfWeek);
        card.Children.Add(firstDayBox);

        var metricBox = new CheckBox
        {
            Content = "使用公制度量衡",
            IsChecked = settings.UseMetricSystem,
            FontSize = 13,
            Margin = new Thickness(0, 0, 0, 14)
        };
        card.Children.Add(metricBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveRegionFormatSettings(new RegionFormatSettings(
                shortDateBox.Text,
                longDateBox.Text,
                shortTimeBox.Text,
                longTimeBox.Text,
                GetSelectedInt(firstDayBox),
                metricBox.IsChecked == true));

            MessageBox.Show("区域格式已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
            ShowSettingsPage(_selectedPage!);
        });
        card.Children.Add(applyButton);
    }

    private void RenderEaseDisplayPage()
    {
        var settings = NativeSettings.GetEaseDisplaySettings();

        AddToggle(
            "在 Windows 中显示动画",
            "控制窗口最小化、最大化等系统动画。",
            settings.ShowAnimations,
            value =>
            {
                var current = NativeSettings.GetEaseDisplaySettings();
                NativeSettings.SaveEaseDisplaySettings(current with { ShowAnimations = value });
            });

        AddToggle(
            "自动隐藏 Windows 中的滚动条",
            "关闭后，滚动条会更稳定地保持可见。",
            settings.AutomaticallyHideScrollBars,
            value =>
            {
                var current = NativeSettings.GetEaseDisplaySettings();
                NativeSettings.SaveEaseDisplaySettings(current with { AutomaticallyHideScrollBars = value });
            });

        AddToggle(
            "在 Windows 中显示透明效果",
            "复用个性化颜色里的透明效果开关。",
            settings.TransparencyEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseDisplaySettings();
                NativeSettings.SaveEaseDisplaySettings(current with { TransparencyEnabled = value });
            });
    }

    private void RenderMagnifierPage()
    {
        var settings = NativeSettings.GetMagnifierSettings();
        var card = AddSettingsCard("缩放级别", "设置放大镜默认缩放级别。");
        var valueLabel = new TextBlock
        {
            Text = $"{settings.MagnificationPercent}%",
            FontSize = 13,
            Foreground = _secondaryTextBrush,
            Margin = new Thickness(0, 6, 0, 0)
        };
        var slider = new Slider
        {
            Minimum = 100,
            Maximum = 1600,
            TickFrequency = 100,
            IsSnapToTickEnabled = true,
            Value = Math.Clamp(settings.MagnificationPercent, 100, 1600),
            Width = 360,
            Margin = new Thickness(0, 8, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        slider.ValueChanged += (_, _) => valueLabel.Text = $"{(int)slider.Value}%";
        card.Children.Add(slider);
        card.Children.Add(valueLabel);

        var applyButton = CreateActionButton("应用");
        applyButton.Margin = new Thickness(0, 12, 0, 0);
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetMagnifierSettings();
            NativeSettings.SaveMagnifierSettings(current with { MagnificationPercent = (int)slider.Value });
        });
        card.Children.Add(applyButton);

        AddToggle(
            "反转颜色",
            "控制放大镜反色。",
            settings.InvertColors,
            value =>
            {
                var current = NativeSettings.GetMagnifierSettings();
                NativeSettings.SaveMagnifierSettings(current with { InvertColors = value });
            });

        AddToggle(
            "跟随鼠标指针",
            "放大镜跟随鼠标移动。",
            settings.FollowMouse,
            value =>
            {
                var current = NativeSettings.GetMagnifierSettings();
                NativeSettings.SaveMagnifierSettings(current with { FollowMouse = value });
            });

        AddToggle(
            "跟随键盘焦点",
            "放大镜跟随键盘焦点。",
            settings.FollowKeyboard,
            value =>
            {
                var current = NativeSettings.GetMagnifierSettings();
                NativeSettings.SaveMagnifierSettings(current with { FollowKeyboard = value });
            });

        AddToggle(
            "跟随文本光标",
            "放大镜跟随文本插入点。",
            settings.FollowTextCursor,
            value =>
            {
                var current = NativeSettings.GetMagnifierSettings();
                NativeSettings.SaveMagnifierSettings(current with { FollowTextCursor = value });
            });
    }

    private void RenderColorFiltersPage()
    {
        var settings = NativeSettings.GetColorFilterSettings();

        AddToggle(
            "启用颜色滤镜",
            "打开 Windows 颜色滤镜。",
            settings.Enabled,
            value =>
            {
                var current = NativeSettings.GetColorFilterSettings();
                NativeSettings.SaveColorFilterSettings(current with { Enabled = value });
            });

        var card = AddSettingsCard("选择颜色滤镜", "设置颜色滤镜类型。");
        var filterBox = new ComboBox
        {
            Width = 260,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        filterBox.Items.Add(new ComboBoxItem { Content = "灰度", Tag = 0 });
        filterBox.Items.Add(new ComboBoxItem { Content = "反转", Tag = 1 });
        filterBox.Items.Add(new ComboBoxItem { Content = "灰度反转", Tag = 2 });
        filterBox.Items.Add(new ComboBoxItem { Content = "绿色弱视", Tag = 3 });
        filterBox.Items.Add(new ComboBoxItem { Content = "红色弱视", Tag = 4 });
        filterBox.Items.Add(new ComboBoxItem { Content = "蓝黄色弱视", Tag = 5 });
        SelectComboBoxItem(filterBox, settings.FilterType);
        card.Children.Add(filterBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            var current = NativeSettings.GetColorFilterSettings();
            NativeSettings.SaveColorFilterSettings(current with { FilterType = GetSelectedInt(filterBox) });
        });
        card.Children.Add(applyButton);
    }

    private void RenderHighContrastPage()
    {
        var settings = NativeSettings.GetHighContrastSettings();

        AddToggle(
            "启用高对比度",
            string.IsNullOrWhiteSpace(settings.DefaultScheme)
                ? "修改 Windows 高对比度开关。"
                : $"当前方案：{settings.DefaultScheme}",
            settings.Enabled,
            value =>
            {
                var current = NativeSettings.GetHighContrastSettings();
                NativeSettings.SaveHighContrastSettings(current with { Enabled = value });
            });
    }

    private void RenderEaseAudioPage()
    {
        var settings = NativeSettings.GetEaseAudioSettings();

        AddToggle(
            "打开单声道音频",
            "将左右声道合并为一个声道。",
            settings.MonoAudioEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseAudioSettings();
                NativeSettings.SaveEaseAudioSettings(current with { MonoAudioEnabled = value });
            });
    }

    private void RenderEaseMousePage()
    {
        var settings = NativeSettings.GetEaseMouseSettings();

        AddToggle(
            "使用数字键盘控制鼠标",
            "启用鼠标键辅助功能。",
            settings.MouseKeysEnabled,
            value =>
            {
                var current = NativeSettings.GetEaseMouseSettings();
                NativeSettings.SaveEaseMouseSettings(current with { MouseKeysEnabled = value });
            });
    }

    private void RenderDefenderPage()
    {
        var status = NativeSettings.GetDefenderStatus();
        AddInfoCard("Windows 安全中心",
        [
            ("Microsoft Defender Antivirus", status.DefenderServiceState),
            ("Defender 启动类型", status.DefenderServiceStartup),
            ("Security Health Service", status.SecurityHealthServiceState),
            ("Security Health 启动类型", status.SecurityHealthServiceStartup),
            ("MpCmdRun.exe", string.IsNullOrWhiteSpace(status.DefenderCommandPath) ? "未找到" : status.DefenderCommandPath),
            ("DisableAntiSpyware 策略", status.DisableAntiSpywarePolicy ? "已启用" : "未启用"),
            ("DisableRealtimeMonitoring 策略", status.DisableRealtimeMonitoringPolicy ? "已启用" : "未启用")
        ]);

        var toolsCard = AddSettingsCard("Defender 操作", "调用系统自带 Microsoft Defender 工具更新病毒库、扫描系统，并修改实时保护首选项。");
        var toolsRow = new WrapPanel();

        var signatureButton = CreateActionButton("更新病毒库");
        signatureButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.UpdateDefenderSignatures();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "病毒库更新命令已完成。" : output, "Windows 安全中心", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(signatureButton);

        var quickScanButton = CreateActionButton("快速扫描");
        quickScanButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.StartDefenderQuickScan();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "快速扫描命令已发送。" : output, "Windows 安全中心", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(quickScanButton);

        var fullScanButton = CreateActionButton("完整扫描");
        fullScanButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.StartDefenderFullScan();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "完整扫描命令已发送。" : output, "Windows 安全中心", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(fullScanButton);

        var enableRealtimeButton = CreateActionButton("启用实时保护");
        enableRealtimeButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.SetDefenderRealtimeMonitoring(true);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "实时保护启用命令已发送。" : output, "Windows 安全中心", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(enableRealtimeButton);

        var disableRealtimeButton = CreateActionButton("关闭实时保护");
        disableRealtimeButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要关闭 Microsoft Defender 实时保护吗？", "Windows 安全中心", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.SetDefenderRealtimeMonitoring(false);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "实时保护关闭命令已发送。" : output, "Windows 安全中心", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(disableRealtimeButton);
        toolsCard.Children.Add(toolsRow);

        foreach (var service in NativeSettings.GetServiceSnapshots("WinDefend", "WdNisSvc", "SecurityHealthService", "wscsvc"))
        {
            AddServiceControlCard(service);
        }

        AddMessageCard("说明", "Server Core 或精简系统上某些安全中心组件可能不存在；不存在的服务会显示为未知。");
    }

    private void RenderBackupPage()
    {
        var status = NativeSettings.GetBackupStatus();
        AddInfoCard("文件历史记录",
        [
            ("File History Service", status.FileHistoryServiceState),
            ("启动类型", status.FileHistoryServiceStartup),
            ("配置目录", status.FileHistoryConfigurationPath),
            ("配置目录状态", status.FileHistoryConfigurationExists)
        ]);

        foreach (var service in NativeSettings.GetServiceSnapshots("fhsvc"))
        {
            AddServiceControlCard(service);
        }

        AddMessageCard("说明", "当前页面先读取 Windows 文件历史记录核心服务和当前用户配置目录。Server Core 上该组件可能不存在或未安装。");
    }

    private void RenderRecoveryPage()
    {
        var status = NativeSettings.GetRecoveryStatus();
        AddInfoCard("Windows 恢复环境",
        [
            ("Windows RE 状态", status.WindowsRecoveryEnvironment),
            ("恢复映像位置", status.RecoveryImageLocation),
            ("BCD 标识符", status.BootConfigurationDataIdentifier)
        ]);

        AddMessageCard("reagentc 输出", status.RawOutput);

        var card = AddSettingsCard("Windows RE 控制", "使用 reagentc 启用或禁用 Windows 恢复环境。需要管理员权限。");
        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal
        };

        var enableButton = CreateActionButton("启用 Windows RE");
        enableButton.Margin = new Thickness(0, 0, 8, 0);
        enableButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.EnableWindowsRecoveryEnvironment();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "Windows RE 启用命令已发送。" : output, "恢复", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(enableButton);

        var disableButton = CreateActionButton("禁用 Windows RE");
        disableButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.DisableWindowsRecoveryEnvironment();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "Windows RE 禁用命令已发送。" : output, "恢复", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        row.Children.Add(disableButton);

        card.Children.Add(row);
    }

    private void RenderActivationPage()
    {
        var status = NativeSettings.GetActivationStatus();
        AddInfoCard("Windows 激活",
        [
            ("版本", status.ProductName),
            ("版本 ID", status.EditionId),
            ("产品 ID", status.ProductId),
            ("安装类型", status.InstallationType),
            ("Software Protection 服务", status.SoftwareProtectionState),
            ("Software Protection 启动类型", status.SoftwareProtectionStartup)
        ]);

        var keyCard = AddSettingsCard("产品密钥", "安装新的 Windows 产品密钥。不会读取或显示完整产品密钥。");
        keyCard.Children.Add(CreateSmallLabel("产品密钥"));
        var productKeyBox = CreateTextInput(string.Empty);
        productKeyBox.Width = 360;
        productKeyBox.HorizontalAlignment = HorizontalAlignment.Left;
        keyCard.Children.Add(productKeyBox);

        var installKeyButton = CreateActionButton("安装产品密钥");
        installKeyButton.Click += (_, _) => TryApply(() =>
        {
            if (MessageBox.Show("确认要安装这个 Windows 产品密钥吗？", "Windows 激活", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            {
                return;
            }

            var output = NativeSettings.InstallProductKey(productKeyBox.Text);
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "产品密钥安装命令已发送。" : output, "Windows 激活", MessageBoxButton.OK, MessageBoxImage.Information);
            productKeyBox.Clear();
        });
        keyCard.Children.Add(installKeyButton);

        var toolsCard = AddSettingsCard("激活操作", "调用 Windows 授权脚本执行激活和授权信息查询。");
        var toolsRow = new WrapPanel();

        var activateButton = CreateActionButton("立即激活");
        activateButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.ActivateWindows();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "激活命令已发送。" : output, "Windows 激活", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(activateButton);

        var basicInfoButton = CreateActionButton("授权信息");
        basicInfoButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.GetBasicActivationInfo();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回授权信息。" : output, "Windows 激活", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(basicInfoButton);

        var detailInfoButton = CreateActionButton("详细授权信息");
        detailInfoButton.Click += (_, _) => TryApply(() =>
        {
            var output = NativeSettings.GetDetailedActivationInfo();
            MessageBox.Show(string.IsNullOrWhiteSpace(output) ? "没有返回详细授权信息。" : output, "Windows 激活", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        toolsRow.Children.Add(detailInfoButton);
        toolsCard.Children.Add(toolsRow);

        foreach (var service in NativeSettings.GetServiceSnapshots("sppsvc"))
        {
            AddServiceControlCard(service);
        }
    }

    private void RenderDeliveryOptimizationPage()
    {
        var settings = NativeSettings.GetDeliveryOptimizationSettings();
        var card = AddSettingsCard("传递优化下载模式", "写入本机 Delivery Optimization 下载模式。需要管理员权限。");
        var modeBox = new ComboBox
        {
            Width = 360,
            Height = 32,
            Margin = new Thickness(0, 8, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };
        modeBox.Items.Add(new ComboBoxItem { Content = "0 - 关闭对等下载", Tag = 0 });
        modeBox.Items.Add(new ComboBoxItem { Content = "1 - 仅局域网", Tag = 1 });
        modeBox.Items.Add(new ComboBoxItem { Content = "2 - 组", Tag = 2 });
        modeBox.Items.Add(new ComboBoxItem { Content = "3 - Internet 和局域网", Tag = 3 });
        modeBox.Items.Add(new ComboBoxItem { Content = "99 - 简单模式", Tag = 99 });
        modeBox.Items.Add(new ComboBoxItem { Content = "100 - 绕过传递优化", Tag = 100 });
        SelectComboBoxItem(modeBox, settings.DownloadMode);
        card.Children.Add(modeBox);

        var applyButton = CreateActionButton("应用");
        applyButton.Click += (_, _) => TryApply(() =>
        {
            NativeSettings.SaveDeliveryOptimizationSettings(new DeliveryOptimizationSettings(GetSelectedInt(modeBox)));
            MessageBox.Show("传递优化设置已应用。", "设置", MessageBoxButton.OK, MessageBoxImage.Information);
        });
        card.Children.Add(applyButton);
    }

    private void RenderDeveloperOptionsPage()
    {
        var settings = NativeSettings.GetDeveloperSettings();

        AddToggle(
            "开发人员模式",
            "允许部署和调试开发中的应用。需要管理员权限。",
            settings.DeveloperModeEnabled,
            value =>
            {
                var current = NativeSettings.GetDeveloperSettings();
                NativeSettings.SaveDeveloperSettings(current with { DeveloperModeEnabled = value });
            });

        AddToggle(
            "允许安装受信任的应用",
            "允许旁加载受信任签名应用。需要管理员权限。",
            settings.TrustedAppsAllowed,
            value =>
            {
                var current = NativeSettings.GetDeveloperSettings();
                NativeSettings.SaveDeveloperSettings(current with { TrustedAppsAllowed = value });
            });
    }

    private void RenderNotImplementedPage(SettingPage page)
    {
        AddMessageCard(
            "本地页面待实现",
            $"这个入口现在不会再打开 UWP 设置。下一步需要为“{page.Title}”补对应的 Win32 API、注册表、服务或 COM 接口实现。原系统入口是：{page.Uri}");
    }

    private StackPanel AddSettingsCard(string title, string description)
    {
        var border = new Border
        {
            Width = 760,
            Background = Brushes.White,
            BorderBrush = new SolidColorBrush(Color.FromRgb(218, 218, 218)),
            BorderThickness = new Thickness(1),
            Margin = new Thickness(0, 0, 0, 9),
            Padding = new Thickness(18, 14, 18, 16)
        };

        var stack = new StackPanel();
        stack.Children.Add(new TextBlock
        {
            Text = title,
            FontSize = 15,
            Foreground = _textBrush,
            Margin = new Thickness(0, 0, 0, 4)
        });
        stack.Children.Add(new TextBlock
        {
            Text = description,
            FontSize = 12,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap
        });

        border.Child = stack;
        PagePanel.Children.Add(border);
        return stack;
    }

    private void AddInfoCard(string title, IReadOnlyList<(string Label, string Value)> rows)
    {
        var card = AddSettingsCard(title, string.Empty);
        var grid = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(190) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        for (var index = 0; index < rows.Count; index++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var label = new TextBlock
            {
                Text = rows[index].Label,
                FontSize = 13,
                Foreground = _secondaryTextBrush,
                Margin = new Thickness(0, 5, 16, 5)
            };
            var value = new TextBlock
            {
                Text = rows[index].Value,
                FontSize = 13,
                Foreground = _textBrush,
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 5, 0, 5)
            };

            Grid.SetRow(label, index);
            Grid.SetColumn(label, 0);
            Grid.SetRow(value, index);
            Grid.SetColumn(value, 1);
            grid.Children.Add(label);
            grid.Children.Add(value);
        }

        card.Children.Add(grid);
    }

    private void AddToggle(string title, string description, bool initialValue, Action<bool> apply)
    {
        var card = AddSettingsCard(title, description);
        var toggle = new CheckBox
        {
            Content = "开",
            IsChecked = initialValue,
            FontSize = 13,
            Margin = new Thickness(0, 10, 0, 0)
        };
        toggle.Checked += (_, _) =>
        {
            toggle.Content = "开";
            TryApply(() => apply(true));
        };
        toggle.Unchecked += (_, _) =>
        {
            toggle.Content = "关";
            TryApply(() => apply(false));
        };
        toggle.Content = initialValue ? "开" : "关";
        card.Children.Add(toggle);
    }

    private void AddMessageCard(string title, string message)
    {
        AddSettingsCard(title, message);
    }

    private Button CreateActionButton(string text)
    {
        return new Button
        {
            Style = (Style)FindResource("ActionButtonStyle"),
            Content = text,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 8, 0)
        };
    }

    private TextBlock CreateSmallLabel(string text)
    {
        return new TextBlock
        {
            Text = text,
            FontSize = 12,
            Foreground = _secondaryTextBrush,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 0)
        };
    }

    private static TextBox CreateTextInput(string text)
    {
        return new TextBox
        {
            Text = text,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            VerticalContentAlignment = VerticalAlignment.Center
        };
    }

    private void TryApply(Action action, bool logSuccess = true)
    {
        var operationName = GetCurrentOperationName();
        try
        {
            action();
            if (logSuccess)
            {
                NativeSettings.WriteOperationLog(operationName, true, "操作完成或已取消。");
            }
        }
        catch (Exception ex)
        {
            NativeSettings.WriteOperationLog(operationName, false, ex.Message);
            MessageBox.Show(ex.Message, "设置失败", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private string GetCurrentOperationName()
    {
        if (_selectedPage is not null)
        {
            return $"{_selectedCategory?.Title ?? "设置"} > {_selectedPage.Title}";
        }

        return _selectedCategory?.Title ?? "设置";
    }

    private static ComboBox CreateMinutesComboBox(int currentMinutes)
    {
        var comboBox = new ComboBox
        {
            Width = 220,
            Height = 32,
            Margin = new Thickness(0, 6, 0, 12),
            HorizontalAlignment = HorizontalAlignment.Left
        };

        var options = new[] { 0, 1, 5, 10, 15, 30, 45, 60, 120, 180 };
        foreach (var minutes in options.Append(currentMinutes).Distinct().OrderBy(value => value))
        {
            comboBox.Items.Add(new ComboBoxItem
            {
                Content = minutes == 0 ? "从不" : $"{minutes} 分钟",
                Tag = minutes
            });
        }

        SelectComboBoxItem(comboBox, currentMinutes);
        return comboBox;
    }

    private static int GetSelectedMinutes(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: int minutes } ? minutes : 0;
    }

    private static int GetSelectedInt(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: int value } ? value : 0;
    }

    private static int ServiceStartupTypeToValue(string startupType)
    {
        return startupType switch
        {
            "自动" => 2,
            "手动" => 3,
            "已禁用" => 4,
            _ => 3
        };
    }

    private static TaskbarSearchMode GetSelectedTaskbarSearchMode(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: TaskbarSearchMode mode }
            ? mode
            : TaskbarSearchMode.SearchBox;
    }

    private static TaskbarCombineMode GetSelectedTaskbarCombineMode(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: TaskbarCombineMode mode }
            ? mode
            : TaskbarCombineMode.Always;
    }

    private static bool SupportsNativePage(SettingPage page)
    {
        return page.Uri is "ms-settings:about"
            or "server:overview"
            or "server:system-properties"
            or "server:firewall"
            or "server:local-security"
            or "server:network-advanced"
            or "server:sharing"
            or "server:remote-management"
            or "server:features"
            or "server:services"
            or "server:windows-update"
            or "server:event-logs"
            or "server:bitlocker"
            or "server:processes"
            or "server:pnp-devices"
            or "server:volumes"
            or "server:scheduled-tasks"
            or "server:environment"
            or "ms-settings:display"
            or "ms-settings:sound"
            or "ms-settings:personalization-background"
            or "ms-settings:personalization-colors"
            or "ms-settings:lockscreen"
            or "ms-settings:themes"
            or "ms-settings:fonts"
            or "ms-settings:notifications"
            or "ms-settings:quiethours"
            or "ms-settings:powersleep"
            or "ms-settings:batterysaver"
            or "ms-settings:tabletmode"
            or "ms-settings:multitasking"
            or "ms-settings:remotedesktop"
            or "ms-settings:project"
            or "ms-settings:storagesense"
            or "ms-settings:mousetouchpad"
            or "ms-settings:printers"
            or "ms-settings:typing"
            or "ms-settings:autoplay"
            or "ms-settings:usb"
            or "ms-settings:clipboard"
            or "ms-settings:crossdevice"
            or "ms-settings:bluetooth"
            or "ms-settings:devices-touchpad"
            or "ms-settings:pen"
            or "ms-settings:network-proxy"
            or "ms-settings:network-status"
            or "ms-settings:network-wifi"
            or "ms-settings:network-ethernet"
            or "ms-settings:network-dialup"
            or "ms-settings:network-vpn"
            or "ms-settings:network-airplanemode"
            or "ms-settings:network-mobilehotspot"
            or "ms-settings:gaming-gamebar"
            or "ms-settings:gaming-gamedvr"
            or "ms-settings:gaming-gamemode"
            or "ms-settings:search-permissions"
            or "ms-settings:search-moredetails"
            or "ms-settings:startupapps"
            or "ms-settings:appsfeatures"
            or "ms-settings:optionalfeatures"
            or "ms-settings:defaultapps"
            or "ms-settings:maps"
            or "ms-settings:appsforwebsites"
            or "ms-settings:videoplayback"
            or "ms-settings:personalization-start"
            or "ms-settings:taskbar"
            or "ms-settings:yourinfo"
            or "ms-settings:emailandaccounts"
            or "ms-settings:signinoptions"
            or "ms-settings:workplace"
            or "ms-settings:otherusers"
            or "ms-settings:sync"
            or "ms-settings:assignedaccess"
            or "ms-settings:privacy-general"
            or "ms-settings:privacy-speech"
            or "ms-settings:privacy-speechtyping"
            or "ms-settings:privacy-feedback"
            or "ms-settings:privacy-activityhistory"
            or "ms-settings:easeofaccess-keyboard"
            or "ms-settings:privacy-location"
            or "ms-settings:privacy-webcam"
            or "ms-settings:privacy-microphone"
            or "ms-settings:privacy-voiceactivation"
            or "ms-settings:privacy-notifications"
            or "ms-settings:privacy-accountinfo"
            or "ms-settings:privacy-contacts"
            or "ms-settings:privacy-calendar"
            or "ms-settings:privacy-phonecalls"
            or "ms-settings:privacy-callhistory"
            or "ms-settings:privacy-email"
            or "ms-settings:privacy-tasks"
            or "ms-settings:privacy-messaging"
            or "ms-settings:privacy-radios"
            or "ms-settings:privacy-customdevices"
            or "ms-settings:privacy-backgroundapps"
            or "ms-settings:privacy-appdiagnostics"
            or "ms-settings:privacy-documents"
            or "ms-settings:privacy-pictures"
            or "ms-settings:privacy-videos"
            or "ms-settings:privacy-broadfilesystemaccess"
            or "ms-settings:privacy-automaticfiledownloads"
            or "ms-settings:dateandtime"
            or "ms-settings:regionformatting"
            or "ms-settings:regionlanguage"
            or "ms-settings:keyboard-advanced"
            or "ms-settings:speech"
            or "ms-settings:easeofaccess-display"
            or "ms-settings:easeofaccess-mousepointer"
            or "ms-settings:easeofaccess-cursor"
            or "ms-settings:easeofaccess-magnifier"
            or "ms-settings:easeofaccess-colorfilter"
            or "ms-settings:easeofaccess-highcontrast"
            or "ms-settings:easeofaccess-audio"
            or "ms-settings:easeofaccess-mouse"
            or "ms-settings:easeofaccess-narrator"
            or "ms-settings:easeofaccess-closedcaptioning"
            or "ms-settings:easeofaccess-speechrecognition"
            or "ms-settings:windowsupdate"
            or "ms-settings:delivery-optimization"
            or "ms-settings:windowsdefender"
            or "ms-settings:backup"
            or "ms-settings:recovery"
            or "ms-settings:troubleshoot"
            or "ms-settings:findmydevice"
            or "ms-settings:activation"
            or "ms-settings:developers";
    }

    private static IEnumerable<(WallpaperLayout Layout, string Label)> GetWallpaperLayoutOptions()
    {
        return
        [
            (WallpaperLayout.Fill, "填充"),
            (WallpaperLayout.Fit, "适应"),
            (WallpaperLayout.Stretch, "拉伸"),
            (WallpaperLayout.Tile, "平铺"),
            (WallpaperLayout.Center, "居中"),
            (WallpaperLayout.Span, "跨区")
        ];
    }

    private static WallpaperLayout GetSelectedWallpaperLayout(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: WallpaperLayout layout }
            ? layout
            : WallpaperLayout.Fill;
    }

    private static bool GetSelectedBoolean(ComboBox comboBox)
    {
        return comboBox.SelectedItem is ComboBoxItem { Tag: bool value } && value;
    }

    private static void SelectComboBoxItem<T>(ComboBox comboBox, T value)
    {
        foreach (var item in comboBox.Items.OfType<ComboBoxItem>())
        {
            if (Equals(item.Tag, value))
            {
                comboBox.SelectedItem = item;
                return;
            }
        }
    }

    private static bool Matches(SettingCategory category, string query)
    {
        return category.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || category.Summary.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || category.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase);
    }

    private static bool Matches(SettingPage page, string query)
    {
        return page.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || page.Description.Contains(query, StringComparison.CurrentCultureIgnoreCase)
            || page.Uri.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private static List<SettingCategory> BuildCategories()
    {
        // Windows 10 Enterprise LTSC 2021 aligns with Windows 10 version 21H2.
        // Phone, Cortana, Store-only consumer entries, and Windows 11-only pages are intentionally omitted.
        return
        [
            new(
                "系统",
                "\uE7F4",
                "显示、声音、通知、电源",
                "管理显示器、声音、通知、电源、远程桌面和设备信息。",
                [
                    new("显示", "亮度、缩放、分辨率、夜间模式和高级显示设置。", "ms-settings:display", "\uE7F4"),
                    new("声音", "输出、输入、音量和应用音量首选项。", "ms-settings:sound", "\uE995"),
                    new("通知和操作", "通知、快速操作和应用通知权限。", "ms-settings:notifications", "\uE7F7"),
                    new("专注助手", "自动规则、优先列表和安静时段。", "ms-settings:quiethours", "\uE708"),
                    new("电源和睡眠", "屏幕关闭、睡眠和相关电源设置。", "ms-settings:powersleep", "\uE945"),
                    new("电池", "节电模式和电池使用情况；仅在带电池设备上显示。", "ms-settings:batterysaver", "\uE850"),
                    new("存储", "本地磁盘、临时文件、存储感知和默认保存位置。", "ms-settings:storagesense", "\uEDA2"),
                    new("平板电脑", "平板模式和登录后的模式切换。", "ms-settings:tabletmode", "\uE70A"),
                    new("多任务处理", "窗口贴靠、时间线和虚拟桌面行为。", "ms-settings:multitasking", "\uE8A7"),
                    new("投影到此电脑", "无线投影和连接权限。", "ms-settings:project", "\uEBC6"),
                    new("共享体验", "附近共享和跨设备体验。", "ms-settings:crossdevice", "\uE72D"),
                    new("剪贴板", "剪贴板历史记录和跨设备同步。", "ms-settings:clipboard", "\uF0E3"),
                    new("远程桌面", "允许远程连接和查看电脑名称。", "ms-settings:remotedesktop", "\uE8AF"),
                    new("关于", "设备规格、Windows 规格和产品 ID。", "ms-settings:about", "\uE946")
                ]),
            new(
                "设备",
                "\uE772",
                "蓝牙、打印机、鼠标",
                "管理蓝牙设备、打印机、鼠标、输入和自动播放。",
                [
                    new("蓝牙和其他设备", "添加、删除和管理蓝牙及外设。", "ms-settings:bluetooth", "\uE702"),
                    new("打印机和扫描仪", "打印队列、默认打印机和扫描设备。", "ms-settings:printers", "\uE749"),
                    new("鼠标", "主按钮、滚轮和指针相关入口。", "ms-settings:mousetouchpad", "\uE962"),
                    new("触摸板", "触摸板点击、手势和灵敏度；仅在带触摸板设备上显示。", "ms-settings:devices-touchpad", "\uEFA5"),
                    new("键入", "硬件键盘、拼写和文本建议。", "ms-settings:typing", "\uE765"),
                    new("笔和 Windows Ink", "笔快捷键、手写和工作区行为。", "ms-settings:pen", "\uED5F"),
                    new("自动播放", "可移动驱动器和内存卡默认操作。", "ms-settings:autoplay", "\uE8B2"),
                    new("USB", "USB 通知和连接问题提示。", "ms-settings:usb", "\uE88E")
                ]),
            new(
                "网络和 Internet",
                "\uE774",
                "WLAN、飞行模式、VPN",
                "查看网络状态并管理 Wi-Fi、以太网、VPN、代理和移动热点。",
                [
                    new("状态", "网络概览、属性和网络疑难解答。", "ms-settings:network-status", "\uE774"),
                    new("WLAN", "可用网络、已知网络和 Wi-Fi 设置；仅在带无线网卡设备上显示。", "ms-settings:network-wifi", "\uE701"),
                    new("以太网", "有线网络连接、IP 分配和网络配置文件。", "ms-settings:network-ethernet", "\uE839"),
                    new("拨号", "拨号连接和相关适配器设置。", "ms-settings:network-dialup", "\uE717"),
                    new("VPN", "添加、连接和管理 VPN 配置。", "ms-settings:network-vpn", "\uE753"),
                    new("飞行模式", "无线通信开关。", "ms-settings:network-airplanemode", "\uE709"),
                    new("移动热点", "共享 Internet 连接。", "ms-settings:network-mobilehotspot", "\uE88A"),
                    new("代理", "自动代理、脚本和手动代理服务器。", "ms-settings:network-proxy", "\uE8D7")
                ]),
            new(
                "个性化",
                "\uE771",
                "背景、锁屏、颜色",
                "设置桌面背景、颜色、锁屏、主题、开始菜单和任务栏。",
                [
                    new("背景", "图片、纯色或幻灯片放映桌面背景。", "ms-settings:personalization-background", "\uE91B"),
                    new("颜色", "强调色、透明效果和深浅模式。", "ms-settings:personalization-colors", "\uE790"),
                    new("锁屏界面", "锁屏背景、状态应用和屏幕保护程序入口。", "ms-settings:lockscreen", "\uE72E"),
                    new("主题", "主题、声音、鼠标光标和桌面图标入口。", "ms-settings:themes", "\uE771"),
                    new("字体", "已安装字体和字体预览。", "ms-settings:fonts", "\uE8D2"),
                    new("开始", "开始菜单磁贴、最近添加和文件夹入口。", "ms-settings:personalization-start", "\uE80F"),
                    new("任务栏", "任务栏位置、图标、通知区域和多显示器行为。", "ms-settings:taskbar", "\uE7C3")
                ]),
            new(
                "应用",
                "\uECAA",
                "卸载、默认值、可选功能",
                "管理安装的应用、默认应用、可选功能、离线地图和启动项。",
                [
                    new("应用和功能", "卸载、移动或重置应用和功能。", "ms-settings:appsfeatures", "\uECAA"),
                    new("默认应用", "浏览器、邮件、地图、音乐、照片和视频默认值。", "ms-settings:defaultapps", "\uE8A5"),
                    new("离线地图", "下载、更新和删除离线地图。", "ms-settings:maps", "\uE707"),
                    new("用于网站的应用", "允许网站打开对应应用。", "ms-settings:appsforwebsites", "\uE774"),
                    new("视频播放", "视频增强和电池优化。", "ms-settings:videoplayback", "\uE714"),
                    new("启动", "登录时自动启动的应用。", "ms-settings:startupapps", "\uE768"),
                    new("可选功能", "添加或删除 Windows 可选功能。", "ms-settings:optionalfeatures", "\uE710")
                ]),
            new(
                "帐户",
                "\uE77B",
                "你的帐户、电子邮件、同步、工作",
                "管理用户信息、登录选项、工作或学校访问以及同步设置。",
                [
                    new("你的信息", "本地帐户或 Microsoft 帐户信息。", "ms-settings:yourinfo", "\uE77B"),
                    new("电子邮件和帐户", "应用使用的电子邮件、日历和联系人帐户。", "ms-settings:emailandaccounts", "\uE715"),
                    new("登录选项", "密码、PIN、Windows Hello 和动态锁。", "ms-settings:signinoptions", "\uE72E"),
                    new("访问工作或学校", "连接组织帐户、MDM 和预配入口。", "ms-settings:workplace", "\uE821"),
                    new("家庭和其他用户", "本机其他用户、家庭成员和账户类型。", "ms-settings:otherusers", "\uE716"),
                    new("同步你的设置", "主题、密码、语言首选项和其他同步项目。", "ms-settings:sync", "\uE895"),
                    new("设置分配的访问权限", "配置自助服务终端和单应用模式。", "ms-settings:assignedaccess", "\uE7E8")
                ]),
            new(
                "时间和语言",
                "\uE823",
                "语音、区域、日期",
                "设置日期时间、区域格式、语言、键盘和语音。",
                [
                    new("日期和时间", "时区、自动设置时间和其他日历。", "ms-settings:dateandtime", "\uE823"),
                    new("区域", "国家或地区和区域格式。", "ms-settings:regionformatting", "\uE909"),
                    new("语言", "Windows 显示语言、首选语言和键盘。", "ms-settings:regionlanguage", "\uE775"),
                    new("键盘", "输入法、语言栏和高级键盘设置。", "ms-settings:keyboard-advanced", "\uE765"),
                    new("语音", "语音语言、麦克风和语音包。", "ms-settings:speech", "\uE720")
                ]),
            new(
                "游戏",
                "\uE7FC",
                "游戏栏、捕获、游戏模式",
                "管理 Windows 10 游戏设置；LTSC 镜像中 Xbox 组件可能被移除。",
                [
                    new("Xbox Game Bar", "游戏栏快捷键和覆盖层入口；取决于系统组件是否存在。", "ms-settings:gaming-gamebar", "\uE7FC"),
                    new("捕获", "录制、屏幕截图和后台录制。", "ms-settings:gaming-gamedvr", "\uE714"),
                    new("游戏模式", "游戏模式开关和图形优化相关入口。", "ms-settings:gaming-gamemode", "\uE7FC")
                ]),
            new(
                "轻松使用",
                "\uE776",
                "讲述人、放大镜、高对比度",
                "辅助功能设置，包括显示、光标、讲述人、键盘、鼠标和音频。",
                [
                    new("显示", "文本大小、动画、透明度和滚动条显示。", "ms-settings:easeofaccess-display", "\uE7F4"),
                    new("鼠标指针", "指针大小和颜色。", "ms-settings:easeofaccess-mousepointer", "\uE962"),
                    new("文本光标", "文本光标指示器、大小和颜色。", "ms-settings:easeofaccess-cursor", "\uE8D2"),
                    new("放大镜", "放大镜视图、缩放级别和快捷键。", "ms-settings:easeofaccess-magnifier", "\uE8A3"),
                    new("颜色滤镜", "色盲滤镜和灰度模式。", "ms-settings:easeofaccess-colorfilter", "\uE790"),
                    new("高对比度", "高对比度主题和颜色。", "ms-settings:easeofaccess-highcontrast", "\uE7A6"),
                    new("讲述人", "屏幕朗读、语音、详细程度和键盘命令。", "ms-settings:easeofaccess-narrator", "\uED4B"),
                    new("音频", "单声道音频和视觉音频提示。", "ms-settings:easeofaccess-audio", "\uE995"),
                    new("隐藏式字幕", "字幕字体、背景和窗口样式。", "ms-settings:easeofaccess-closedcaptioning", "\uE8BA"),
                    new("键盘", "粘滞键、切换键、筛选键和屏幕键盘。", "ms-settings:easeofaccess-keyboard", "\uE765"),
                    new("鼠标", "使用数字键盘控制鼠标。", "ms-settings:easeofaccess-mouse", "\uE962"),
                    new("语音", "Windows 语音识别。", "ms-settings:easeofaccess-speechrecognition", "\uE720")
                ]),
            new(
                "搜索",
                "\uE721",
                "查找我的文件、权限",
                "管理 Windows 搜索权限、云内容和文件索引范围。",
                [
                    new("权限和历史记录", "云搜索、历史记录和安全搜索。", "ms-settings:search-permissions", "\uE72E"),
                    new("搜索 Windows", "经典或增强索引、排除的文件夹和索引器状态。", "ms-settings:search-moredetails", "\uE721")
                ]),
            new(
                "隐私",
                "\uE72E",
                "位置、相机、麦克风",
                "控制应用权限、诊断、活动历史记录和后台应用访问。",
                [
                    new("常规", "广告 ID、本地内容和应用启动跟踪。", "ms-settings:privacy-general", "\uE72E"),
                    new("语音", "联机语音识别。", "ms-settings:privacy-speech", "\uE720"),
                    new("墨迹书写和键入个性化", "个人词典和输入数据。", "ms-settings:privacy-speechtyping", "\uED5F"),
                    new("诊断和反馈", "诊断数据、反馈频率和查看器入口。", "ms-settings:privacy-feedback", "\uE8FD"),
                    new("活动历史记录", "时间线活动和帐户同步。", "ms-settings:privacy-activityhistory", "\uE81C"),
                    new("位置", "设备位置、默认位置和应用权限。", "ms-settings:privacy-location", "\uE81D"),
                    new("相机", "摄像头访问权限和应用列表。", "ms-settings:privacy-webcam", "\uE722"),
                    new("麦克风", "麦克风访问权限和应用列表。", "ms-settings:privacy-microphone", "\uE720"),
                    new("语音激活", "应用语音激活权限。", "ms-settings:privacy-voiceactivation", "\uE720"),
                    new("通知", "应用读取通知的权限。", "ms-settings:privacy-notifications", "\uE7F7"),
                    new("帐户信息", "应用访问名称、图片和其他帐户信息。", "ms-settings:privacy-accountinfo", "\uE77B"),
                    new("联系人", "联系人访问权限。", "ms-settings:privacy-contacts", "\uE77B"),
                    new("日历", "日历访问权限。", "ms-settings:privacy-calendar", "\uE787"),
                    new("电话呼叫", "电话呼叫访问权限。", "ms-settings:privacy-phonecalls", "\uE717"),
                    new("通话记录", "通话历史访问权限。", "ms-settings:privacy-callhistory", "\uE81C"),
                    new("电子邮件", "电子邮件访问权限。", "ms-settings:privacy-email", "\uE715"),
                    new("任务", "任务访问权限。", "ms-settings:privacy-tasks", "\uE7C1"),
                    new("消息", "消息访问权限。", "ms-settings:privacy-messaging", "\uE8BD"),
                    new("无线电收发器", "蓝牙等无线设备控制权限。", "ms-settings:privacy-radios", "\uE702"),
                    new("其他设备", "与未配对设备通信的权限。", "ms-settings:privacy-customdevices", "\uE772"),
                    new("后台应用", "允许应用在后台运行。", "ms-settings:privacy-backgroundapps", "\uE768"),
                    new("应用诊断", "应用诊断信息访问权限。", "ms-settings:privacy-appdiagnostics", "\uE9D9"),
                    new("自动文件下载", "云文件自动下载权限。", "ms-settings:privacy-automaticfiledownloads", "\uE896"),
                    new("文档", "文档库访问权限。", "ms-settings:privacy-documents", "\uE8A5"),
                    new("图片", "图片库访问权限。", "ms-settings:privacy-pictures", "\uEB9F"),
                    new("视频", "视频库访问权限。", "ms-settings:privacy-videos", "\uE714"),
                    new("文件系统", "完整文件系统访问权限。", "ms-settings:privacy-broadfilesystemaccess", "\uE8B7")
                ]),
            new(
                "更新和安全",
                "\uE895",
                "Windows 更新、恢复、备份",
                "管理更新、激活、备份、恢复、Windows 安全中心和开发者选项。",
                [
                    new("Windows 更新", "检查更新、更新状态和重启提示。", "ms-settings:windowsupdate", "\uE895"),
                    new("传递优化", "局域网或 Internet 更新共享和带宽限制。", "ms-settings:delivery-optimization", "\uE969"),
                    new("Windows 安全中心", "病毒防护、防火墙、应用和浏览器控制等入口。", "ms-settings:windowsdefender", "\uE72E"),
                    new("备份", "文件历史记录和备份相关入口。", "ms-settings:backup", "\uE896"),
                    new("疑难解答", "运行内置疑难解答工具。", "ms-settings:troubleshoot", "\uE9CE"),
                    new("恢复", "重置此电脑、高级启动和恢复选项。", "ms-settings:recovery", "\uE777"),
                    new("激活", "Windows 激活状态和产品密钥。", "ms-settings:activation", "\uE785"),
                    new("查找我的设备", "设备定位；取决于帐户和策略。", "ms-settings:findmydevice", "\uE81D"),
                    new("开发者选项", "开发人员模式、设备门户和远程部署。", "ms-settings:developers", "\uEC7A")
                ]),
            new(
                "系统维护",
                "\uE90F",
                "服务、功能、防火墙",
                "管理 Server Core 工作站常用的本机维护项，不依赖控制面板或 UWP 设置。",
                [
                    new("概览", "设备规格、Windows 规格和 Server Core 说明。", "server:overview", "\uE946"),
                    new("运行和日志", "管理员运行状态、以管理员身份重启和应用操作日志。", "server:operation-log", "\uE9D9"),
                    new("系统属性", "计算机名、工作组、域信息和远程协助。", "server:system-properties", "\uE946"),
                    new("重要服务", "Windows Update、时间、打印、搜索、远程桌面等基础服务。", "server:services", "\uE90F"),
                    new("Windows 功能", "使用 DISM 查看、启用和禁用 Windows 功能。", "server:features", "\uE8B7"),
                    new("防火墙", "Windows Defender 防火墙配置文件开关。", "server:firewall", "\uE72E"),
                    new("网络高级", "网络配置文件类别和 IPv4 路由表。", "server:network-advanced", "\uE774"),
                    new("共享和 SMB", "文件共享、网络发现和 SMB 共享管理。", "server:sharing", "\uE8B7"),
                    new("本地安全", "账户密码策略、UAC 和审核策略。", "server:local-security", "\uE785"),
                    new("事件日志", "查看和清空 System、Application、Security 等事件日志。", "server:event-logs", "\uE9D9"),
                    new("BitLocker", "查看卷加密状态并暂停或恢复保护器。", "server:bitlocker", "\uE72E"),
                    new("磁盘和卷", "查看卷健康状态，检查、分析和优化卷。", "server:volumes", "\uEDA2"),
                    new("计划任务", "查看、启动、停止、启用或禁用系统计划任务。", "server:scheduled-tasks", "\uE823"),
                    new("环境变量", "查看、创建、修改或删除用户和系统环境变量。", "server:environment", "\uE8B7"),
                    new("进程", "查看内存占用最高的进程并按 PID 结束进程。", "server:processes", "\uE756"),
                    new("PnP 设备", "查看 PnP 设备、重启/安全移除和第三方驱动包备份。", "server:pnp-devices", "\uE772"),
                    new("远程管理", "WinRM、Remote Registry 和远程桌面核心开关。", "server:remote-management", "\uE8AF"),
                    new("Windows 更新维护", "更新服务、自动更新策略和更新操作。", "server:windows-update", "\uE895")
                ])
        ];
    }

    private sealed record SettingCategory(
        string Title,
        string IconGlyph,
        string Summary,
        string Description,
        IReadOnlyList<SettingPage> Pages);

    private sealed record SettingPage(
        string Title,
        string Description,
        string Uri,
        string IconGlyph);
}
