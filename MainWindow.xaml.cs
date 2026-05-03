using System.Diagnostics;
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
            Padding = new Thickness(18, 14, 16, 14)
        };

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
            Content = "打开",
            Tag = page.Uri,
            VerticalAlignment = VerticalAlignment.Center
        };
        openButton.Click += (_, _) => OpenSettingsUri(page.Uri);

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
        _selectedCategory = null;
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

        RenderCategory(_selectedCategory, pages);
    }

    private void SearchPlaceholder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        SearchBox.Focus();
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

    private static void OpenSettingsUri(string uri)
    {
        if (string.IsNullOrWhiteSpace(uri))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(uri) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"无法打开 {uri}\n\n{ex.Message}",
                "打开设置失败",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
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
