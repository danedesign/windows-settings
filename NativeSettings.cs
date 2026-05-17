using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using Microsoft.Win32;

namespace WindowsSettingsClone;

internal enum WallpaperLayout
{
    Fill,
    Fit,
    Stretch,
    Tile,
    Center,
    Span
}

internal sealed record ProxySettings(
    bool AutomaticallyDetectSettings,
    bool UseSetupScript,
    string SetupScriptAddress,
    bool UseProxyServer,
    string ProxyServer,
    string ProxyBypass,
    bool BypassLocalAddresses);

internal sealed record StartupApp(
    string Name,
    string Command,
    bool Enabled,
    bool CanModify,
    string Source);

internal sealed record RunningProcessInfo(
    int Id,
    string Name,
    string MainWindowTitle,
    string MemoryText,
    string CpuTime,
    string Path,
    long WorkingSetBytes);

internal sealed record PnpDeviceInfo(
    string FriendlyName,
    string Class,
    string Status,
    string InstanceId,
    string Present);

internal sealed record DriverPackageInfo(
    string PublishedName,
    string OriginalFileName,
    string ProviderName,
    string ClassName,
    string Version,
    string Date,
    string BootCritical,
    string Inbox);

internal sealed record ScheduledTaskInfo(
    string TaskName,
    string TaskPath,
    string State,
    string Author,
    string Description,
    string LastRunTime,
    string LastTaskResult,
    string NextRunTime);

internal sealed record LocalSecuritySettings(
    string NetAccountsOutput,
    string AuditPolicyOutput,
    bool UacEnabled,
    bool UacSecureDesktopEnabled,
    int ConsentPromptBehaviorAdmin);

internal sealed record EnvironmentVariableInfo(
    string Name,
    string Value,
    string Target);

internal sealed record OperationLogEntry(
    DateTimeOffset Timestamp,
    string Page,
    bool Succeeded,
    string Message);

internal sealed record PowerSleepSettings(
    int DisplayOffPluggedInMinutes,
    int DisplayOffBatteryMinutes,
    int SleepPluggedInMinutes,
    int SleepBatteryMinutes);

internal enum TaskbarSearchMode
{
    Hidden,
    IconOnly,
    SearchBox
}

internal enum TaskbarCombineMode
{
    Always,
    WhenFull,
    Never
}

internal sealed record TaskbarSettings(
    bool UseSmallTaskbarButtons,
    bool ShowTaskViewButton,
    TaskbarSearchMode SearchMode,
    TaskbarCombineMode CombineMode,
    bool AlwaysShowNotificationIcons);

internal sealed record PrivacyGeneralSettings(
    bool AdvertisingIdEnabled,
    bool WebsiteLanguageListEnabled,
    bool TrackAppLaunchesEnabled,
    bool SettingsSuggestedContentEnabled);

internal sealed record StartSettings(
    bool ShowRecentlyAddedApps,
    bool ShowMostUsedApps,
    bool ShowRecentlyOpenedItems,
    bool ShowSuggestions);

internal sealed record EaseKeyboardSettings(
    bool StickyKeysEnabled,
    bool ToggleKeysEnabled,
    bool FilterKeysEnabled);

internal sealed record PrivacyCapabilitySettings(
    bool AppAccessEnabled,
    bool DesktopAppAccessEnabled);

internal sealed record StorageSettings(
    bool StorageSenseEnabled,
    bool TemporaryFilesCleanupEnabled,
    int CadenceDays);

internal sealed record DriveStorageInfo(
    string Name,
    string Label,
    string DriveFormat,
    string UsedText,
    string FreeText,
    string TotalText,
    double UsedPercent);

internal sealed record StorageMaintenanceTarget(
    string Name,
    string Path,
    string SizeText,
    string Details);

internal sealed record VolumeInfo(
    string DriveLetter,
    string Label,
    string FileSystem,
    string DriveType,
    string HealthStatus,
    string OperationalStatus,
    string FreeText,
    string TotalText);

internal sealed record InstalledAppInfo(
    string Name,
    string Publisher,
    string Version,
    string InstallDate,
    string Size,
    string Source,
    string UninstallCommand,
    string QuietUninstallCommand);

internal sealed record NetworkAdapterInfo(
    string Name,
    string Description,
    string Type,
    string Status,
    string Speed,
    string MacAddress,
    bool DhcpEnabled,
    string IpAddresses,
    string Gateways,
    string DnsServers);

internal sealed record NetworkProfileInfo(
    string Name,
    string InterfaceAlias,
    string InterfaceIndex,
    string NetworkCategory,
    string IPv4Connectivity,
    string IPv6Connectivity);

internal sealed record Ipv4RouteInfo(
    string DestinationPrefix,
    string NextHop,
    string InterfaceAlias,
    string InterfaceIndex,
    string RouteMetric,
    string Protocol,
    string PolicyStore);

internal sealed record RegionFormatSettings(
    string ShortDatePattern,
    string LongDatePattern,
    string ShortTimePattern,
    string LongTimePattern,
    int FirstDayOfWeek,
    bool UseMetricSystem);

internal sealed record EaseDisplaySettings(
    bool ShowAnimations,
    bool AutomaticallyHideScrollBars,
    bool TransparencyEnabled);

internal sealed record GameBarSettings(
    bool GameBarEnabled,
    bool OpenWithControllerButton,
    bool ShowStartupTips);

internal sealed record GameCapturesSettings(
    bool CaptureEnabled,
    bool BackgroundRecordingEnabled,
    bool AudioCaptureEnabled,
    bool CursorCaptureEnabled,
    string CapturesFolder);

internal sealed record GameModeSettings(
    bool GameModeEnabled);

internal sealed record SearchPermissionSettings(
    int SafeSearchMode,
    bool MicrosoftAccountCloudSearchEnabled,
    bool WorkOrSchoolCloudSearchEnabled,
    bool DeviceHistoryEnabled,
    bool SearchUsesLocation);

internal sealed record SearchWindowsSettings(
    bool EnhancedSearchEnabled,
    bool RespectPowerSettings,
    string SearchServiceStartup);

internal sealed record DisplayInfo(
    string DeviceName,
    string FriendlyName,
    string Resolution,
    string RefreshRate,
    string ColorDepth,
    bool Primary);

internal sealed record DisplayModeInfo(
    string DeviceName,
    int Width,
    int Height,
    int RefreshRate,
    int BitsPerPixel,
    bool Current)
{
    public string DisplayText => $"{Width} x {Height} · {RefreshRate} Hz · {BitsPerPixel} 位";
}

internal sealed record MultitaskingSettings(
    bool SnapWindowsEnabled,
    bool SnapFillEnabled,
    bool SnapAssistEnabled,
    bool JointResizeEnabled,
    bool ShowTaskbarWindowsOnAllDesktops,
    bool ShowAltTabWindowsOnAllDesktops);

internal sealed record RemoteDesktopSettings(
    bool RemoteDesktopEnabled,
    bool NetworkLevelAuthenticationEnabled,
    string ComputerName);

internal sealed record PrinterInfo(
    string Name,
    string Details,
    bool IsDefault);

internal sealed record TypingSettings(
    bool AutocorrectMisspelledWords,
    bool HighlightMisspelledWords,
    bool HardwareKeyboardTextSuggestions);

internal sealed record UsbSettings(
    bool NotifyOnUsbErrors);

internal sealed record AudioDeviceInfo(
    string Name,
    string Direction,
    int DeviceId);

internal sealed record AudioEndpointInfo(
    string Id,
    string Name,
    string Direction,
    string State,
    bool DefaultConsole,
    bool DefaultMultimedia,
    bool DefaultCommunications);

internal sealed record ColorFilterSettings(
    bool Enabled,
    int FilterType);

internal sealed record MagnifierSettings(
    bool InvertColors,
    bool FollowMouse,
    bool FollowKeyboard,
    bool FollowTextCursor,
    int MagnificationPercent);

internal sealed record DefenderStatus(
    string DefenderServiceState,
    string DefenderServiceStartup,
    string SecurityHealthServiceState,
    string SecurityHealthServiceStartup,
    string DefenderCommandPath,
    bool DisableAntiSpywarePolicy,
    bool DisableRealtimeMonitoringPolicy);

internal sealed record ActivationStatus(
    string ProductName,
    string EditionId,
    string ProductId,
    string InstallationType,
    string SoftwareProtectionState,
    string SoftwareProtectionStartup);

internal sealed record DeliveryOptimizationSettings(
    int DownloadMode);

internal sealed record DeveloperSettings(
    bool DeveloperModeEnabled,
    bool TrustedAppsAllowed);

internal sealed record BatteryStatusInfo(
    string PowerLineStatus,
    string BatteryStatus,
    string BatteryPercent,
    string BatteryLifeRemaining);

internal sealed record HighContrastSettings(
    bool Enabled,
    string DefaultScheme);

internal sealed record EaseAudioSettings(
    bool MonoAudioEnabled);

internal sealed record EaseMouseSettings(
    bool MouseKeysEnabled);

internal sealed record TabletModeSettings(
    bool TabletModeEnabled,
    int SignInMode,
    int PromptMode);

internal sealed record SharedExperiencesSettings(
    bool NearbySharingEnabled,
    bool ShareAcrossDevicesEnabled);

internal sealed record PrivacySpeechSettings(
    bool OnlineSpeechRecognitionEnabled);

internal sealed record InkingTypingPrivacySettings(
    bool AcceptedPrivacyPolicy,
    bool InkCollectionEnabled,
    bool TextCollectionEnabled,
    bool HarvestContactsEnabled);

internal sealed record FeedbackDiagnosticsSettings(
    bool FeedbackRequestsDisabled,
    int DiagnosticDataLevel,
    string DiagnosticsTrackingServiceState,
    string DiagnosticsTrackingServiceStartup);

internal sealed record ActivityHistorySettings(
    bool ActivityFeedEnabled,
    bool PublishUserActivities,
    bool UploadUserActivities);

internal sealed record BackupStatus(
    string FileHistoryServiceState,
    string FileHistoryServiceStartup,
    string FileHistoryConfigurationPath,
    string FileHistoryConfigurationExists);

internal sealed record RecoveryStatus(
    string WindowsRecoveryEnvironment,
    string RecoveryImageLocation,
    string BootConfigurationDataIdentifier,
    string RawOutput);

internal sealed record PenSettings(
    bool WorkspaceSuggestionsEnabled,
    bool WorkspaceButtonVisible);

internal sealed record KeyboardAdvancedSettings(
    int LanguageBarMode,
    int InputSwitchHotkey);

internal sealed record UserAccountInfo(
    string UserName,
    string DomainName,
    string IdentityName,
    string SecurityIdentifier,
    string ProfilePath);

internal sealed record LanguageStatus(
    string CurrentCulture,
    string CurrentUiCulture,
    string InstalledUiCulture,
    string UserLanguageProfile);

internal sealed record RasPhoneBookEntry(
    string Name,
    string Source,
    string Device,
    string PhoneNumber);

internal sealed record TouchpadSettings(
    bool LeaveOnWithMouse,
    int Sensitivity,
    int CursorSpeed);

internal sealed record LockScreenSettings(
    bool SpotlightEnabled,
    bool OverlayEnabled,
    string LockScreenImage);

internal sealed record ThemeStatus(
    string CurrentTheme,
    string CurrentCursorScheme,
    bool AppsUseLightTheme,
    bool SystemUsesLightTheme,
    bool TransparencyEnabled);

internal sealed record DefaultAppAssociation(
    string Target,
    string ProgId,
    string ApplicationId);

internal sealed record OfflineMapsStatus(
    string MapsBrokerState,
    string MapsBrokerStartup,
    string MapDataPath,
    string MapDataPathState);

internal sealed record AppWebsiteAssociation(
    string Host,
    string ProgId);

internal sealed record VideoPlaybackSettings(
    bool AutoEnhanceEnabled,
    bool HdrPlaybackEnabled,
    int BatteryOptimizationMode);

internal sealed record SignInOptionsStatus(
    string AutoAdminLogon,
    string LastLoggedOnUser,
    string WindowsHelloServiceState,
    string WindowsHelloServiceStartup,
    string BiometricServiceState,
    string BiometricServiceStartup);

internal sealed record LocalUserAccount(
    string Name,
    string Source);

internal sealed record AssignedAccessStatus(
    string ConfigurationState,
    string Configuration);

internal sealed record SyncSettings(
    bool SyncEnabled,
    bool ThemeSyncEnabled,
    bool PasswordSyncEnabled,
    bool LanguageSyncEnabled);

internal sealed record MousePointerSettings(
    int CursorSize,
    int CursorType,
    string CurrentScheme);

internal sealed record TextCursorSettings(
    int CaretWidth,
    int CursorBlinkRate);

internal sealed record NarratorSettings(
    bool ShortcutKeyEnabled,
    bool WinEnterLaunchEnabled);

internal sealed record ClosedCaptioningSettings(
    bool CustomStyleEnabled,
    int CaptionColor,
    int CaptionSize);

internal sealed record AutomaticFileDownloadsStatus(
    string CloudFilesServiceState,
    string CloudFilesServiceStartup,
    int SyncRootCount);

internal sealed record FindMyDeviceStatus(
    bool LocationSyncEnabled,
    string GeolocationServiceState,
    string GeolocationServiceStartup);

internal sealed record FirewallProfileSettings(
    string Name,
    string KeyName,
    bool Enabled);

internal sealed record FirewallRuleInfo(
    string Name,
    string DisplayName,
    string Direction,
    string Action,
    string Enabled,
    string Profile,
    string DisplayGroup,
    string Protocol,
    string LocalPort,
    string RemoteAddress,
    string Program,
    string Description);

internal sealed record ServiceSnapshot(
    string Name,
    string DisplayName,
    string StartupType,
    string State);

internal sealed record ServerFeatureInfo(
    string Name,
    string State);

internal sealed record RemoteManagementSettings(
    bool WinRmEnabled,
    string WinRmState,
    bool RemoteRegistryEnabled,
    string RemoteRegistryState,
    bool RemoteDesktopEnabled,
    bool NetworkLevelAuthenticationEnabled);

internal sealed record SystemPropertiesInfo(
    string ComputerName,
    string DnsHostName,
    string Domain,
    string Workgroup,
    bool PartOfDomain,
    string DomainRole,
    string Manufacturer,
    string Model,
    string SystemType,
    bool RemoteAssistanceEnabled);

internal sealed record SmbShareInfo(
    string Name,
    string Path,
    string Description,
    string CurrentUsers,
    string ShareState,
    string FolderEnumerationMode,
    string CachingMode,
    bool Special);

internal sealed record WindowsUpdateServerSettings(
    bool AutomaticUpdatesEnabled,
    int AutoUpdateMode,
    string WindowsUpdateServiceState,
    string WindowsUpdateServiceStartup,
    string BitsServiceState,
    string BitsServiceStartup,
    bool RebootRequired);

internal static class NativeSettings
{
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string DwmKey = @"Software\Microsoft\Windows\DWM";
    private const string PushNotificationsKey = @"Software\Microsoft\Windows\CurrentVersion\PushNotifications";
    private const string AutoPlayKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\AutoplayHandlers";
    private const string ClipboardKey = @"Software\Microsoft\Clipboard";
    private const string DesktopKey = @"Control Panel\Desktop";
    private const string InternetSettingsKey = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupApprovedRunKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";
    private const string ExplorerAdvancedKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
    private const string ExplorerKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer";
    private const string AdvertisingInfoKey = @"Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo";
    private const string InternationalUserProfileKey = @"Control Panel\International\User Profile";
    private const string ContentDeliveryManagerKey = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
    private const string CapabilityConsentStoreKey = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore";
    private const string StoragePolicyKey = @"Software\Microsoft\Windows\CurrentVersion\StorageSense\Parameters\StoragePolicy";
    private const string BackgroundAccessApplicationsKey = @"Software\Microsoft\Windows\CurrentVersion\BackgroundAccessApplications";
    private const string InternationalKey = @"Control Panel\International";
    private const string AccessibilityKey = @"Control Panel\Accessibility";
    private const string GameBarKey = @"Software\Microsoft\GameBar";
    private const string GameDvrKey = @"Software\Microsoft\Windows\CurrentVersion\GameDVR";
    private const string GameConfigStoreKey = @"System\GameConfigStore";
    private const string SearchSettingsKey = @"Software\Microsoft\Windows\CurrentVersion\SearchSettings";
    private const string SearchKey = @"Software\Microsoft\Windows\CurrentVersion\Search";
    private const string WindowsSearchServiceKey = @"SYSTEM\CurrentControlSet\Services\WSearch";
    private const string UserShellFoldersKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\User Shell Folders";
    private const string TerminalServerKey = @"SYSTEM\CurrentControlSet\Control\Terminal Server";
    private const string RdpTcpKey = @"SYSTEM\CurrentControlSet\Control\Terminal Server\WinStations\RDP-Tcp";
    private const string PrintersDevicesKey = @"Software\Microsoft\Windows NT\CurrentVersion\Devices";
    private const string WindowsCurrentVersionKey = @"Software\Microsoft\Windows NT\CurrentVersion\Windows";
    private const string LocalMachinePrintersKey = @"SYSTEM\CurrentControlSet\Control\Print\Printers";
    private const string InputSettingsKey = @"Software\Microsoft\Input\Settings";
    private const string UsbShellKey = @"Software\Microsoft\Shell\USB";
    private const string ColorFilteringKey = @"Software\Microsoft\ColorFiltering";
    private const string ScreenMagnifierKey = @"Software\Microsoft\ScreenMagnifier";
    private const string MultimediaAudioKey = @"Software\Microsoft\Multimedia\Audio";
    private const string DefenderPolicyKey = @"SOFTWARE\Policies\Microsoft\Windows Defender";
    private const string DefenderRealtimePolicyKey = @"SOFTWARE\Policies\Microsoft\Windows Defender\Real-Time Protection";
    private const string DeliveryOptimizationConfigKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\DeliveryOptimization\Config";
    private const string AppModelUnlockKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock";
    private const string ImmersiveShellKey = @"Software\Microsoft\Windows\CurrentVersion\ImmersiveShell";
    private const string ConnectedDevicesPlatformKey = @"Software\Microsoft\Windows\CurrentVersion\CDP";
    private const string SpeechOnlinePrivacyKey = @"Software\Microsoft\Speech_OneCore\Settings\OnlineSpeechPrivacy";
    private const string PersonalizationSettingsKey = @"Software\Microsoft\Personalization\Settings";
    private const string InputPersonalizationKey = @"Software\Microsoft\InputPersonalization";
    private const string TrainedDataStoreKey = @"Software\Microsoft\InputPersonalization\TrainedDataStore";
    private const string SiufRulesKey = @"Software\Microsoft\Siuf\Rules";
    private const string DataCollectionPolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\DataCollection";
    private const string WindowsSystemPolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\System";
    private const string UacPolicyKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System";
    private const string PenWorkspaceKey = @"Software\Microsoft\Windows\CurrentVersion\PenWorkspace";
    private const string LangBarKey = @"Software\Microsoft\CTF\LangBar";
    private const string KeyboardLayoutToggleKey = @"Keyboard Layout\Toggle";
    private const string UserLanguageProfileKey = @"Control Panel\International\User Profile";
    private const string PrecisionTouchPadKey = @"Software\Microsoft\Windows\CurrentVersion\PrecisionTouchPad";
    private const string LockScreenPolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\Personalization";
    private const string ThemesKey = @"Software\Microsoft\Windows\CurrentVersion\Themes";
    private const string CursorsKey = @"Control Panel\Cursors";
    private const string AppUrlAssociationsKey = @"Software\Microsoft\Windows\Shell\Associations\AppUrlAssociations";
    private const string FileExtsKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts";
    private const string VideoSettingsKey = @"Software\Microsoft\Windows\CurrentVersion\VideoSettings";
    private const string WinlogonKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Winlogon";
    private const string AssignedAccessConfigurationKey = @"SOFTWARE\Microsoft\Windows\AssignedAccessConfiguration";
    private const string SettingSyncKey = @"Software\Microsoft\Windows\CurrentVersion\SettingSync";
    private const string AccessibilityCursorKey = @"Software\Microsoft\Accessibility";
    private const string NarratorNoRoamKey = @"Software\Microsoft\Narrator\NoRoam";
    private const string ClosedCaptioningKey = @"Software\Microsoft\Windows\CurrentVersion\ClosedCaptioning";
    private const string SyncRootManagerKey = @"Software\Microsoft\Windows\CurrentVersion\Explorer\SyncRootManager";
    private const string FindMyDeviceKey = @"SOFTWARE\Microsoft\Settings\FindMyDevice";
    private const string FirewallPolicyKey = @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy";
    private const string RemoteAssistanceKey = @"SYSTEM\CurrentControlSet\Control\Remote Assistance";
    private const string ServicesKey = @"SYSTEM\CurrentControlSet\Services";
    private const string WindowsUpdatePolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate\AU";
    private const string WindowsUpdateRebootRequiredKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\WindowsUpdate\Auto Update\RebootRequired";
    private const string UninstallKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall";
    private const string WowUninstallKey = @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall";

    private const uint SherbNoConfirmation = 0x00000001;
    private const uint SherbNoProgressUi = 0x00000002;
    private const uint SherbNoSound = 0x00000004;

    private const int SpiSetDesktopWallpaper = 0x0014;
    private const int SpiSetMouseButtonSwap = 0x0021;
    private const int SpiGetMouseButtonSwap = 0x0024;
    private const int SpiGetWheelScrollLines = 0x0068;
    private const int SpiSetWheelScrollLines = 0x0069;
    private const int SpiGetToggleKeys = 0x0034;
    private const int SpiSetToggleKeys = 0x0035;
    private const int SpiGetStickyKeys = 0x003A;
    private const int SpiSetStickyKeys = 0x003B;
    private const int SpiGetFilterKeys = 0x0050;
    private const int SpiSetFilterKeys = 0x0051;
    private const int SpiGetAnimation = 0x0048;
    private const int SpiSetAnimation = 0x0049;
    private const int SpiGetMouseKeys = 0x0036;
    private const int SpiSetMouseKeys = 0x0037;
    private const int SpiGetHighContrast = 0x0042;
    private const int SpiSetHighContrast = 0x0043;
    private const int SpifUpdateIniFile = 0x01;
    private const int SpifSendChange = 0x02;
    private const uint SkfStickyKeysOn = 0x00000001;
    private const uint TkfToggleKeysOn = 0x00000001;
    private const uint FkfFilterKeysOn = 0x00000001;
    private const uint MkfMouseKeysOn = 0x00000001;
    private const uint HcfHighContrastOn = 0x00000001;
    private const uint HwndBroadcast = 0xffff;
    private const uint WmSettingChange = 0x001a;
    private const uint SmtoAbortIfHung = 0x0002;
    private const int InternetOptionSettingsChanged = 39;
    private const int InternetOptionRefresh = 37;
    private const int EnumCurrentSettings = -1;
    private const int DisplayDeviceActive = 0x00000001;
    private const int DisplayDevicePrimaryDevice = 0x00000004;
    private const uint CdsUpdateRegistry = 0x00000001;
    private const int DispChangeSuccessful = 0;
    private const int DispChangeRestart = 1;
    private const int DispChangeFailed = -1;
    private const int DispChangeBadMode = -2;
    private const int DispChangeNotUpdated = -3;
    private const int DispChangeBadFlags = -4;
    private const int DispChangeBadParam = -5;
    private const int DispChangeBadDualView = -6;
    private const uint DmBitsPerPel = 0x00040000;
    private const uint DmPelsWidth = 0x00080000;
    private const uint DmPelsHeight = 0x00100000;
    private const uint DmDisplayFrequency = 0x00400000;

    private static readonly Guid VideoSubgroupGuid = new("7516b95f-f776-4464-8c53-06167f40cc99");
    private static readonly Guid VideoPowerDownTimeoutGuid = new("3c0bc021-c8a8-4e07-a973-6b14cbcb2b7e");
    private static readonly Guid SleepSubgroupGuid = new("238c9fa8-0aad-41ed-83f4-97be242c8f20");
    private static readonly Guid StandbyTimeoutGuid = new("29f6c1db-86da-48c5-9fdb-f2b67b1f44da");

    public static string OperationLogPath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WindowsSettingsClone",
            "operations.jsonl");

    public static string DefaultDriverBackupDirectory =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            "WindowsSettingsCloneDriverBackup");

    public static string CurrentWallpaperPath =>
        ReadCurrentUserString(DesktopKey, "WallPaper", string.Empty);

    public static WallpaperLayout CurrentWallpaperLayout
    {
        get
        {
            var style = ReadCurrentUserString(DesktopKey, "WallpaperStyle", "10");
            var tile = ReadCurrentUserString(DesktopKey, "TileWallpaper", "0");

            return (style, tile) switch
            {
                ("6", "0") => WallpaperLayout.Fit,
                ("2", "0") => WallpaperLayout.Stretch,
                ("0", "1") => WallpaperLayout.Tile,
                ("0", "0") => WallpaperLayout.Center,
                ("22", "0") => WallpaperLayout.Span,
                _ => WallpaperLayout.Fill
            };
        }
    }

    public static bool AppsUseLightTheme
    {
        get => ReadCurrentUserDword(PersonalizeKey, "AppsUseLightTheme", 1) != 0;
        set => WriteThemeDword(PersonalizeKey, "AppsUseLightTheme", value);
    }

    public static bool SystemUsesLightTheme
    {
        get => ReadCurrentUserDword(PersonalizeKey, "SystemUsesLightTheme", 1) != 0;
        set => WriteThemeDword(PersonalizeKey, "SystemUsesLightTheme", value);
    }

    public static bool TransparencyEnabled
    {
        get => ReadCurrentUserDword(PersonalizeKey, "EnableTransparency", 1) != 0;
        set => WriteThemeDword(PersonalizeKey, "EnableTransparency", value);
    }

    public static bool StartTaskbarAccentEnabled
    {
        get => ReadCurrentUserDword(PersonalizeKey, "ColorPrevalence", 0) != 0;
        set => WriteThemeDword(PersonalizeKey, "ColorPrevalence", value);
    }

    public static bool TitleBarAccentEnabled
    {
        get => ReadCurrentUserDword(DwmKey, "ColorPrevalence", 0) != 0;
        set => WriteThemeDword(DwmKey, "ColorPrevalence", value);
    }

    public static bool ToastNotificationsEnabled
    {
        get => ReadCurrentUserDword(PushNotificationsKey, "ToastEnabled", 1) != 0;
        set
        {
            WriteCurrentUserDword(PushNotificationsKey, "ToastEnabled", value ? 1 : 0);
            BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\PushNotifications");
        }
    }

    public static bool AutoPlayEnabled
    {
        get => ReadCurrentUserDword(AutoPlayKey, "DisableAutoplay", 0) == 0;
        set
        {
            WriteCurrentUserDword(AutoPlayKey, "DisableAutoplay", value ? 0 : 1);
            BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\AutoplayHandlers");
        }
    }

    public static bool ClipboardHistoryEnabled
    {
        get => ReadCurrentUserDword(ClipboardKey, "EnableClipboardHistory", 0) != 0;
        set
        {
            WriteCurrentUserDword(ClipboardKey, "EnableClipboardHistory", value ? 1 : 0);
            BroadcastSettingChange("Software\\Microsoft\\Clipboard");
        }
    }

    public static bool MouseButtonsSwapped
    {
        get => SystemParametersInfo(SpiGetMouseButtonSwap, 0, null, 0);
        set => ThrowIfFalse(
            SystemParametersInfo(SpiSetMouseButtonSwap, value ? 1 : 0, null, SpifUpdateIniFile | SpifSendChange),
            "无法切换鼠标主按钮。");
    }

    public static int WheelScrollLines
    {
        get
        {
            var lines = 3;
            return SystemParametersInfo(SpiGetWheelScrollLines, 0, ref lines, 0) ? lines : 3;
        }
        set => ThrowIfFalse(
            SystemParametersInfo(SpiSetWheelScrollLines, Math.Clamp(value, 1, 100), null, SpifUpdateIniFile | SpifSendChange),
            "无法修改鼠标滚轮行数。");
    }

    public static bool ScrollInactiveWindows
    {
        get => ReadCurrentUserDword(DesktopKey, "MouseWheelRouting", 2) != 0;
        set
        {
            WriteCurrentUserDword(DesktopKey, "MouseWheelRouting", value ? 2 : 0);
            BroadcastSettingChange("Control Panel\\Desktop");
        }
    }

    public static ProxySettings GetProxySettings()
    {
        var proxyOverride = ReadCurrentUserString(InternetSettingsKey, "ProxyOverride", string.Empty);
        var bypassParts = proxyOverride
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        var bypassLocal = bypassParts.RemoveAll(part => part.Equals("<local>", StringComparison.OrdinalIgnoreCase)) > 0;
        var scriptAddress = ReadCurrentUserString(InternetSettingsKey, "AutoConfigURL", string.Empty);

        return new ProxySettings(
            ReadCurrentUserDword(InternetSettingsKey, "AutoDetect", 1) != 0,
            !string.IsNullOrWhiteSpace(scriptAddress),
            scriptAddress,
            ReadCurrentUserDword(InternetSettingsKey, "ProxyEnable", 0) != 0,
            ReadCurrentUserString(InternetSettingsKey, "ProxyServer", string.Empty),
            string.Join(';', bypassParts),
            bypassLocal);
    }

    public static void SaveProxySettings(ProxySettings settings)
    {
        WriteCurrentUserDword(InternetSettingsKey, "AutoDetect", settings.AutomaticallyDetectSettings ? 1 : 0);

        if (settings.UseSetupScript && !string.IsNullOrWhiteSpace(settings.SetupScriptAddress))
        {
            WriteCurrentUserString(InternetSettingsKey, "AutoConfigURL", settings.SetupScriptAddress.Trim());
        }
        else
        {
            DeleteCurrentUserValue(InternetSettingsKey, "AutoConfigURL");
        }

        WriteCurrentUserDword(InternetSettingsKey, "ProxyEnable", settings.UseProxyServer ? 1 : 0);
        WriteCurrentUserString(InternetSettingsKey, "ProxyServer", settings.ProxyServer.Trim());

        var bypass = settings.ProxyBypass.Trim();
        if (settings.BypassLocalAddresses)
        {
            bypass = string.IsNullOrWhiteSpace(bypass) ? "<local>" : $"{bypass};<local>";
        }

        if (string.IsNullOrWhiteSpace(bypass))
        {
            DeleteCurrentUserValue(InternetSettingsKey, "ProxyOverride");
        }
        else
        {
            WriteCurrentUserString(InternetSettingsKey, "ProxyOverride", bypass);
        }

        RefreshInternetSettings();
    }

    public static IReadOnlyList<StartupApp> GetStartupApps()
    {
        var apps = new List<StartupApp>();
        AddStartupApps(Registry.CurrentUser, RunKey, StartupApprovedRunKey, true, "当前用户", apps);
        AddStartupApps(Registry.LocalMachine, RunKey, StartupApprovedRunKey, false, "所有用户", apps);

        return apps
            .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(app => app.Source, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static void SetCurrentUserStartupAppEnabled(string name, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return;
        }

        using var runKey = Registry.CurrentUser.OpenSubKey(RunKey);
        if (runKey?.GetValue(name) is null)
        {
            throw new InvalidOperationException("只能修改当前用户启动项。");
        }

        using var key = Registry.CurrentUser.CreateSubKey(StartupApprovedRunKey);
        key?.SetValue(name, CreateStartupApprovedValue(enabled), RegistryValueKind.Binary);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run");
    }

    public static IReadOnlyList<RunningProcessInfo> GetRunningProcesses()
    {
        var processes = new List<RunningProcessInfo>();
        foreach (var process in Process.GetProcesses())
        {
            try
            {
                var workingSet = SafeGetWorkingSet(process);
                processes.Add(new RunningProcessInfo(
                    process.Id,
                    SafeGetProcessName(process),
                    SafeGetMainWindowTitle(process),
                    workingSet <= 0 ? "未知" : FormatBytes((ulong)workingSet),
                    SafeGetProcessorTime(process),
                    SafeGetProcessPath(process),
                    workingSet));
            }
            catch
            {
            }
            finally
            {
                process.Dispose();
            }
        }

        return processes
            .OrderByDescending(process => process.WorkingSetBytes)
            .ThenBy(process => process.Name, StringComparer.CurrentCultureIgnoreCase)
            .Take(160)
            .ToList();
    }

    public static string KillProcessById(int processId)
    {
        if (processId <= 0)
        {
            throw new ArgumentException("PID 必须大于 0。", nameof(processId));
        }

        if (processId == Environment.ProcessId)
        {
            throw new InvalidOperationException("不能从当前应用结束自身进程。");
        }

        using var process = Process.GetProcessById(processId);
        var name = SafeGetProcessName(process);
        process.Kill(entireProcessTree: true);
        process.WaitForExit(5000);
        return $"已发送结束进程命令：{name} ({processId})。";
    }

    public static IReadOnlyList<PnpDeviceInfo> GetPnpDevices(string? pnpClass, int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 300);
        var classFilter = NormalizePnpClassFilter(pnpClass);
        var script = string.IsNullOrWhiteSpace(classFilter)
            ? $"$devices = Get-PnpDevice -ErrorAction SilentlyContinue | Sort-Object Class,FriendlyName | Select-Object -First {safeLimit} Status,Class,FriendlyName,InstanceId,Present; ConvertTo-Json -InputObject @($devices) -Depth 3"
            : $"$devices = Get-PnpDevice -Class '{EscapePowerShellSingleQuotedString(classFilter)}' -ErrorAction SilentlyContinue | Sort-Object FriendlyName | Select-Object -First {safeLimit} Status,Class,FriendlyName,InstanceId,Present; ConvertTo-Json -InputObject @($devices) -Depth 3";

        var output = RunPowerShellCapture(script).Trim();
        return ParsePnpDevices(output);
    }

    public static string EnablePnpDevice(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        return RunPowerShellCapture($"Enable-PnpDevice -InstanceId '{EscapePowerShellSingleQuotedString(id)}' -Confirm:$false").Trim();
    }

    public static string DisablePnpDevice(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        return RunPowerShellCapture($"Disable-PnpDevice -InstanceId '{EscapePowerShellSingleQuotedString(id)}' -Confirm:$false").Trim();
    }

    public static string RestartPnpDevice(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        var script = $@"
$id = '{EscapePowerShellSingleQuotedString(id)}'
Disable-PnpDevice -InstanceId $id -Confirm:$false -ErrorAction Stop | Out-Null
Start-Sleep -Milliseconds 700
Enable-PnpDevice -InstanceId $id -Confirm:$false -ErrorAction Stop | Out-Null
'设备重启命令已发送。'";

        return RunPowerShellCapture(script).Trim();
    }

    public static string GetPnpDeviceDetails(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        var script = $@"
$id = '{EscapePowerShellSingleQuotedString(id)}'
$device = Get-PnpDevice -InstanceId $id -ErrorAction SilentlyContinue
if (-not $device) {{
  '没有找到匹配的 PnP 设备。'
  return
}}

'设备'
$device | Select-Object Status,Class,FriendlyName,InstanceId,Present | Format-List | Out-String -Width 220

'关键属性'
$keys = @(
  'DEVPKEY_Device_FriendlyName',
  'DEVPKEY_Device_Manufacturer',
  'DEVPKEY_Device_DriverVersion',
  'DEVPKEY_Device_DriverDate',
  'DEVPKEY_Device_Service',
  'DEVPKEY_Device_Class',
  'DEVPKEY_Device_ProblemCode',
  'DEVPKEY_Device_ProblemStatus'
)
$selected = foreach ($key in $keys) {{
  Get-PnpDeviceProperty -InstanceId $id -KeyName $key -ErrorAction SilentlyContinue
}}
if ($selected) {{
  $selected | Select-Object KeyName,Type,Data | Format-Table -Wrap -AutoSize | Out-String -Width 220
}}

'其他属性'
Get-PnpDeviceProperty -InstanceId $id -ErrorAction SilentlyContinue |
  Where-Object {{ $keys -notcontains $_.KeyName }} |
  Sort-Object KeyName |
  Select-Object -First 50 KeyName,Type,Data |
  Format-Table -Wrap -AutoSize | Out-String -Width 220";

        return RunPowerShellCapture(script).Trim();
    }

    public static string RequestPnpDeviceEject(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        var locateResult = CM_Locate_DevNode(out var devInst, id, 0);
        if (locateResult != 0)
        {
            throw new InvalidOperationException($"无法定位设备节点，系统返回代码 {locateResult}。");
        }

        var vetoName = new StringBuilder(260);
        var result = CM_Request_Device_Eject(devInst, out var vetoType, vetoName, vetoName.Capacity, 0);
        if (result == 0 && vetoType == PnpVetoType.Ok)
        {
            return "系统已接受安全移除请求。";
        }

        var vetoText = vetoName.ToString();
        var suffix = string.IsNullOrWhiteSpace(vetoText) ? string.Empty : $" 拒绝来源：{vetoText}";
        throw new InvalidOperationException($"系统拒绝安全移除。原因：{FormatPnpVetoType(vetoType)}。返回代码：{result}。{suffix}");
    }

    public static string RemovePnpDevice(string instanceId)
    {
        var id = RequireNonEmpty(instanceId, "设备实例 ID");
        return RunProcessCapture("pnputil.exe", "/remove-device", id).Trim();
    }

    public static string ScanForPnpDeviceChanges()
    {
        return RunProcessCapture("pnputil.exe", "/scan-devices").Trim();
    }

    public static IReadOnlyList<DriverPackageInfo> GetThirdPartyDriverPackages(int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 200);
        var script = $@"
$drivers = Get-WindowsDriver -Online -ErrorAction SilentlyContinue |
  Where-Object {{ -not $_.Inbox }} |
  Sort-Object ProviderName,ClassName,Driver |
  Select-Object -First {safeLimit} `
    @{{Name='PublishedName';Expression={{ if ($_.PublishedName) {{ [string]$_.PublishedName }} else {{ [string]$_.Driver }} }}}},
    OriginalFileName,ProviderName,ClassName,Version,Date,BootCritical,Inbox
ConvertTo-Json -InputObject @($drivers) -Depth 3";

        var output = RunPowerShellCapture(script).Trim();
        return ParseDriverPackages(output);
    }

    public static string DeleteDriverPackage(string publishedName, bool uninstallDevices)
    {
        var name = RequirePublishedDriverName(publishedName);
        return uninstallDevices
            ? RunProcessCapture("pnputil.exe", "/delete-driver", name, "/uninstall").Trim()
            : RunProcessCapture("pnputil.exe", "/delete-driver", name).Trim();
    }

    public static string ExportDriverPackage(string publishedName, string targetDirectory)
    {
        var name = RequirePublishedDriverName(publishedName);
        var directory = RequireNonEmpty(targetDirectory, "驱动备份目录");
        Directory.CreateDirectory(directory);
        return RunProcessCapture("pnputil.exe", "/export-driver", name, directory).Trim();
    }

    public static string ExportAllDriverPackages(string targetDirectory)
    {
        var directory = RequireNonEmpty(targetDirectory, "驱动备份目录");
        Directory.CreateDirectory(directory);
        return RunProcessCapture("pnputil.exe", "/export-driver", "*", directory).Trim();
    }

    public static IReadOnlyList<ScheduledTaskInfo> GetScheduledTasks(string? taskPath, int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 300);
        var normalizedPath = NormalizeScheduledTaskPath(taskPath, allowAll: true);
        var taskQuery = string.IsNullOrWhiteSpace(normalizedPath)
            ? $"$tasks = @(Get-ScheduledTask -ErrorAction SilentlyContinue | Sort-Object TaskPath,TaskName | Select-Object -First {safeLimit})"
            : $"$tasks = @(Get-ScheduledTask -TaskPath '{EscapePowerShellSingleQuotedString(normalizedPath)}' -ErrorAction SilentlyContinue | Sort-Object TaskPath,TaskName | Select-Object -First {safeLimit})";

        var script = taskQuery + @"
$items = foreach ($task in $tasks) {
  $info = $null
  try { $info = $task | Get-ScheduledTaskInfo -ErrorAction Stop } catch { }
  $lastRunTime = ''
  $lastTaskResult = ''
  $nextRunTime = ''
  if ($info) {
    $lastRunTime = [string]$info.LastRunTime
    $lastTaskResult = [string]$info.LastTaskResult
    $nextRunTime = [string]$info.NextRunTime
  }
  [pscustomobject]@{
    TaskName = [string]$task.TaskName
    TaskPath = [string]$task.TaskPath
    State = [string]$task.State
    Author = [string]$task.Author
    Description = [string]$task.Description
    LastRunTime = $lastRunTime
    LastTaskResult = $lastTaskResult
    NextRunTime = $nextRunTime
  }
}
ConvertTo-Json -InputObject @($items) -Depth 4";

        var output = RunPowerShellCapture(script).Trim();
        return ParseScheduledTasks(output);
    }

    public static string StartScheduledTask(string taskPath, string taskName)
    {
        return RunScheduledTaskCommand("Start", taskPath, taskName);
    }

    public static string StopScheduledTask(string taskPath, string taskName)
    {
        return RunScheduledTaskCommand("Stop", taskPath, taskName);
    }

    public static string EnableScheduledTask(string taskPath, string taskName)
    {
        return RunScheduledTaskCommand("Enable", taskPath, taskName);
    }

    public static string DisableScheduledTask(string taskPath, string taskName)
    {
        return RunScheduledTaskCommand("Disable", taskPath, taskName);
    }

    public static LocalSecuritySettings GetLocalSecuritySettings()
    {
        var netAccounts = RunProcessCapture("net.exe", "accounts").Trim();
        var auditPolicy = RunProcessCapture("auditpol.exe", "/get", "/category:*").Trim();

        return new LocalSecuritySettings(
            string.IsNullOrWhiteSpace(netAccounts) ? "没有读取到账户策略输出。" : netAccounts,
            string.IsNullOrWhiteSpace(auditPolicy) ? "没有读取到审核策略输出。" : auditPolicy,
            ReadLocalMachineDword(UacPolicyKey, "EnableLUA", 1) != 0,
            ReadLocalMachineDword(UacPolicyKey, "PromptOnSecureDesktop", 1) != 0,
            ReadLocalMachineDword(UacPolicyKey, "ConsentPromptBehaviorAdmin", 5));
    }

    public static string SetPasswordPolicy(string minLength, string minAgeDays, string maxAgeDays, string historyCount)
    {
        var arguments = new List<string> { "accounts" };
        AddNetAccountsIntegerArgument(arguments, minLength, "最小密码长度", "/minpwlen", 0, 14);
        AddNetAccountsIntegerArgument(arguments, minAgeDays, "最短密码使用天数", "/minpwage", 0, 999);
        AddNetAccountsIntegerArgument(arguments, maxAgeDays, "最长密码使用天数", "/maxpwage", 1, 999);
        AddNetAccountsIntegerArgument(arguments, historyCount, "记住的旧密码数量", "/uniquepw", 0, 24);

        if (arguments.Count == 1)
        {
            throw new ArgumentException("至少填写一个账户策略值。");
        }

        return RunProcessCapture("net.exe", arguments.ToArray()).Trim();
    }

    public static void SetUacEnabled(bool enabled)
    {
        WriteLocalMachineDword(UacPolicyKey, "EnableLUA", enabled ? 1 : 0);
        BroadcastSettingChange("System");
    }

    public static void SetUacSecureDesktopEnabled(bool enabled)
    {
        WriteLocalMachineDword(UacPolicyKey, "PromptOnSecureDesktop", enabled ? 1 : 0);
        BroadcastSettingChange("System");
    }

    public static void SetConsentPromptBehaviorAdmin(int value)
    {
        if (value is < 0 or > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "管理员提升提示行为必须是 0 到 5。");
        }

        WriteLocalMachineDword(UacPolicyKey, "ConsentPromptBehaviorAdmin", value);
        BroadcastSettingChange("System");
    }

    public static IReadOnlyList<EnvironmentVariableInfo> GetEnvironmentVariables()
    {
        var variables = new List<EnvironmentVariableInfo>();
        AddEnvironmentVariables(variables, "用户", EnvironmentVariableTarget.User);
        AddEnvironmentVariables(variables, "系统", EnvironmentVariableTarget.Machine);

        return variables
            .OrderBy(variable => variable.Target, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(variable => variable.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static void SetEnvironmentVariableValue(string targetName, string name, string value)
    {
        var target = NormalizeEnvironmentVariableTarget(targetName);
        var safeName = RequireEnvironmentVariableName(name);
        if (string.IsNullOrEmpty(value))
        {
            throw new ArgumentException("环境变量值不能为空；如果要移除变量，请使用删除变量。", nameof(value));
        }

        Environment.SetEnvironmentVariable(safeName, value, target);
        BroadcastSettingChange("Environment");
    }

    public static void DeleteEnvironmentVariableValue(string targetName, string name)
    {
        var target = NormalizeEnvironmentVariableTarget(targetName);
        var safeName = RequireEnvironmentVariableName(name);
        Environment.SetEnvironmentVariable(safeName, null, target);
        BroadcastSettingChange("Environment");
    }

    public static PowerSleepSettings GetPowerSleepSettings()
    {
        var scheme = GetActivePowerScheme();

        return new PowerSleepSettings(
            ReadPowerSettingMinutes(scheme, VideoSubgroupGuid, VideoPowerDownTimeoutGuid, pluggedIn: true),
            ReadPowerSettingMinutes(scheme, VideoSubgroupGuid, VideoPowerDownTimeoutGuid, pluggedIn: false),
            ReadPowerSettingMinutes(scheme, SleepSubgroupGuid, StandbyTimeoutGuid, pluggedIn: true),
            ReadPowerSettingMinutes(scheme, SleepSubgroupGuid, StandbyTimeoutGuid, pluggedIn: false));
    }

    public static void SavePowerSleepSettings(PowerSleepSettings settings)
    {
        var scheme = GetActivePowerScheme();

        WritePowerSettingMinutes(scheme, VideoSubgroupGuid, VideoPowerDownTimeoutGuid, settings.DisplayOffPluggedInMinutes, pluggedIn: true);
        WritePowerSettingMinutes(scheme, VideoSubgroupGuid, VideoPowerDownTimeoutGuid, settings.DisplayOffBatteryMinutes, pluggedIn: false);
        WritePowerSettingMinutes(scheme, SleepSubgroupGuid, StandbyTimeoutGuid, settings.SleepPluggedInMinutes, pluggedIn: true);
        WritePowerSettingMinutes(scheme, SleepSubgroupGuid, StandbyTimeoutGuid, settings.SleepBatteryMinutes, pluggedIn: false);

        var activeScheme = scheme;
        ThrowIfNonZero(PowerSetActiveScheme(IntPtr.Zero, ref activeScheme), "无法应用电源计划设置。");
        BroadcastSettingChange("PowerCfg");
    }

    public static TaskbarSettings GetTaskbarSettings()
    {
        var searchMode = ReadCurrentUserDword(ExplorerAdvancedKey, "SearchboxTaskbarMode", 2) switch
        {
            0 => TaskbarSearchMode.Hidden,
            1 => TaskbarSearchMode.IconOnly,
            _ => TaskbarSearchMode.SearchBox
        };

        var combineMode = ReadCurrentUserDword(ExplorerAdvancedKey, "TaskbarGlomLevel", 0) switch
        {
            1 => TaskbarCombineMode.WhenFull,
            2 => TaskbarCombineMode.Never,
            _ => TaskbarCombineMode.Always
        };

        return new TaskbarSettings(
            ReadCurrentUserDword(ExplorerAdvancedKey, "TaskbarSmallIcons", 0) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "ShowTaskViewButton", 1) != 0,
            searchMode,
            combineMode,
            ReadCurrentUserDword(ExplorerKey, "EnableAutoTray", 1) == 0);
    }

    public static void SaveTaskbarSettings(TaskbarSettings settings)
    {
        WriteCurrentUserDword(ExplorerAdvancedKey, "TaskbarSmallIcons", settings.UseSmallTaskbarButtons ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "ShowTaskViewButton", settings.ShowTaskViewButton ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "SearchboxTaskbarMode", settings.SearchMode switch
        {
            TaskbarSearchMode.Hidden => 0,
            TaskbarSearchMode.IconOnly => 1,
            _ => 2
        });
        WriteCurrentUserDword(ExplorerAdvancedKey, "TaskbarGlomLevel", settings.CombineMode switch
        {
            TaskbarCombineMode.WhenFull => 1,
            TaskbarCombineMode.Never => 2,
            _ => 0
        });
        WriteCurrentUserDword(ExplorerKey, "EnableAutoTray", settings.AlwaysShowNotificationIcons ? 0 : 1);

        BroadcastSettingChange("TraySettings");
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced");
    }

    public static PrivacyGeneralSettings GetPrivacyGeneralSettings()
    {
        return new PrivacyGeneralSettings(
            ReadCurrentUserDword(AdvertisingInfoKey, "Enabled", 1) != 0,
            ReadCurrentUserDword(InternationalUserProfileKey, "HttpAcceptLanguageOptOut", 0) == 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "Start_TrackProgs", 1) != 0,
            ReadCurrentUserDword(ContentDeliveryManagerKey, "SubscribedContent-338393Enabled", 1) != 0);
    }

    public static void SavePrivacyGeneralSettings(PrivacyGeneralSettings settings)
    {
        WriteCurrentUserDword(AdvertisingInfoKey, "Enabled", settings.AdvertisingIdEnabled ? 1 : 0);
        WriteCurrentUserDword(InternationalUserProfileKey, "HttpAcceptLanguageOptOut", settings.WebsiteLanguageListEnabled ? 0 : 1);
        WriteCurrentUserDword(ExplorerAdvancedKey, "Start_TrackProgs", settings.TrackAppLaunchesEnabled ? 1 : 0);
        WriteCurrentUserDword(ContentDeliveryManagerKey, "SubscribedContent-338393Enabled", settings.SettingsSuggestedContentEnabled ? 1 : 0);

        BroadcastSettingChange("Privacy");
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\AdvertisingInfo");
    }

    public static StartSettings GetStartSettings()
    {
        return new StartSettings(
            ReadCurrentUserDword(ExplorerAdvancedKey, "Start_NotifyNewApps", 1) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "Start_TrackProgs", 1) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "Start_TrackDocs", 1) != 0,
            ReadCurrentUserDword(ContentDeliveryManagerKey, "SystemPaneSuggestionsEnabled", 1) != 0);
    }

    public static void SaveStartSettings(StartSettings settings)
    {
        WriteCurrentUserDword(ExplorerAdvancedKey, "Start_NotifyNewApps", settings.ShowRecentlyAddedApps ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "Start_TrackProgs", settings.ShowMostUsedApps ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "Start_TrackDocs", settings.ShowRecentlyOpenedItems ? 1 : 0);
        WriteCurrentUserDword(ContentDeliveryManagerKey, "SystemPaneSuggestionsEnabled", settings.ShowSuggestions ? 1 : 0);
        WriteCurrentUserDword(ContentDeliveryManagerKey, "SubscribedContent-338388Enabled", settings.ShowSuggestions ? 1 : 0);

        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced");
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\ContentDeliveryManager");
    }

    public static EaseKeyboardSettings GetEaseKeyboardSettings()
    {
        return new EaseKeyboardSettings(
            GetStickyKeys().IsEnabled,
            GetToggleKeys().IsEnabled,
            GetFilterKeys().IsEnabled);
    }

    public static void SaveEaseKeyboardSettings(EaseKeyboardSettings settings)
    {
        var stickyKeys = GetStickyKeys();
        stickyKeys.IsEnabled = settings.StickyKeysEnabled;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetStickyKeys, stickyKeys.cbSize, ref stickyKeys, SpifUpdateIniFile | SpifSendChange),
            "无法修改粘滞键设置。");

        var toggleKeys = GetToggleKeys();
        toggleKeys.IsEnabled = settings.ToggleKeysEnabled;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetToggleKeys, toggleKeys.cbSize, ref toggleKeys, SpifUpdateIniFile | SpifSendChange),
            "无法修改切换键设置。");

        var filterKeys = GetFilterKeys();
        filterKeys.IsEnabled = settings.FilterKeysEnabled;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetFilterKeys, filterKeys.cbSize, ref filterKeys, SpifUpdateIniFile | SpifSendChange),
            "无法修改筛选键设置。");
    }

    public static PrivacyCapabilitySettings GetPrivacyCapabilitySettings(string capability)
    {
        var keyPath = $@"{CapabilityConsentStoreKey}\{capability}";
        var desktopKeyPath = $@"{keyPath}\NonPackaged";

        return new PrivacyCapabilitySettings(
            ReadCurrentUserString(keyPath, "Value", "Allow").Equals("Allow", StringComparison.OrdinalIgnoreCase),
            ReadCurrentUserString(desktopKeyPath, "Value", "Allow").Equals("Allow", StringComparison.OrdinalIgnoreCase));
    }

    public static void SavePrivacyCapabilitySettings(string capability, PrivacyCapabilitySettings settings)
    {
        var keyPath = $@"{CapabilityConsentStoreKey}\{capability}";
        var desktopKeyPath = $@"{keyPath}\NonPackaged";

        WriteCurrentUserString(keyPath, "Value", settings.AppAccessEnabled ? "Allow" : "Deny");
        WriteCurrentUserString(desktopKeyPath, "Value", settings.DesktopAppAccessEnabled ? "Allow" : "Deny");

        BroadcastSettingChange(keyPath);
    }

    public static bool BackgroundAppsEnabled
    {
        get => ReadCurrentUserDword(BackgroundAccessApplicationsKey, "GlobalUserDisabled", 0) == 0;
        set
        {
            WriteCurrentUserDword(BackgroundAccessApplicationsKey, "GlobalUserDisabled", value ? 0 : 1);
            BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\BackgroundAccessApplications");
        }
    }

    public static IReadOnlyList<NetworkAdapterInfo> GetNetworkAdapters()
    {
        return NetworkInterface.GetAllNetworkInterfaces()
            .Where(adapter => adapter.NetworkInterfaceType != NetworkInterfaceType.Loopback)
            .Select(adapter =>
            {
                var properties = adapter.GetIPProperties();
                IPv4InterfaceProperties? ipv4Properties = null;
                try
                {
                    ipv4Properties = properties.GetIPv4Properties();
                }
                catch (NetworkInformationException)
                {
                }

                var ipAddresses = properties.UnicastAddresses
                    .Where(address => address.Address.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6)
                    .Select(address => address.Address.ToString());
                var gateways = properties.GatewayAddresses
                    .Where(gateway => gateway.Address.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6)
                    .Select(gateway => gateway.Address.ToString());
                var dnsServers = properties.DnsAddresses
                    .Where(address => address.AddressFamily is AddressFamily.InterNetwork or AddressFamily.InterNetworkV6)
                    .Select(address => address.ToString());

                return new NetworkAdapterInfo(
                    adapter.Name,
                    adapter.Description,
                    adapter.NetworkInterfaceType.ToString(),
                    adapter.OperationalStatus.ToString(),
                    FormatNetworkSpeed(adapter.Speed),
                    FormatMacAddress(adapter.GetPhysicalAddress()),
                    ipv4Properties?.IsDhcpEnabled == true,
                    string.Join(", ", ipAddresses),
                    string.Join(", ", gateways),
                    string.Join(", ", dnsServers));
            })
            .OrderByDescending(adapter => adapter.Status == OperationalStatus.Up.ToString())
            .ThenBy(adapter => adapter.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static string SetNetworkAdapterEnabled(string adapterName, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(adapterName))
        {
            throw new InvalidOperationException("网络适配器名称不能为空。");
        }

        return RunProcessCapture(
            "netsh.exe",
            "interface",
            "set",
            "interface",
            $"name={adapterName}",
            $"admin={(enabled ? "enabled" : "disabled")}").Trim();
    }

    public static string RenewNetworkAdapterAddress(string adapterName)
    {
        if (string.IsNullOrWhiteSpace(adapterName))
        {
            throw new InvalidOperationException("网络适配器名称不能为空。");
        }

        return RunProcessCapture("ipconfig.exe", "/renew", adapterName).Trim();
    }

    public static string SetNetworkAdapterDhcp(string adapterName)
    {
        var name = RequireNetworkAdapterName(adapterName);
        var addressOutput = RunProcessCapture("netsh.exe", "interface", "ip", "set", "address", $"name={name}", "source=dhcp").Trim();
        var dnsOutput = RunProcessCapture("netsh.exe", "interface", "ip", "set", "dnsservers", $"name={name}", "source=dhcp").Trim();
        return JoinCommandOutputs(addressOutput, dnsOutput);
    }

    public static string SetNetworkAdapterStaticIpv4(string adapterName, string address, string subnetMask, string gateway)
    {
        var name = RequireNetworkAdapterName(adapterName);
        var ipAddress = RequireIpv4Address(address, "IPv4 地址");
        var mask = RequireIpv4Address(subnetMask, "子网掩码");
        var gatewayAddress = string.IsNullOrWhiteSpace(gateway)
            ? "none"
            : RequireIpv4Address(gateway, "默认网关");

        return RunProcessCapture(
            "netsh.exe",
            "interface",
            "ip",
            "set",
            "address",
            $"name={name}",
            "static",
            ipAddress,
            mask,
            gatewayAddress).Trim();
    }

    public static string SetNetworkAdapterDnsServers(string adapterName, string primaryDns, string secondaryDns)
    {
        var name = RequireNetworkAdapterName(adapterName);
        var primary = RequireIpv4Address(primaryDns, "首选 DNS");
        var outputs = new List<string>
        {
            RunProcessCapture("netsh.exe", "interface", "ip", "set", "dnsservers", $"name={name}", "static", primary, "primary", "validate=no").Trim()
        };

        if (!string.IsNullOrWhiteSpace(secondaryDns))
        {
            var secondary = RequireIpv4Address(secondaryDns, "备用 DNS");
            outputs.Add(RunProcessCapture("netsh.exe", "interface", "ip", "add", "dnsservers", $"name={name}", secondary, "index=2", "validate=no").Trim());
        }

        return JoinCommandOutputs(outputs.ToArray());
    }

    public static string SetNetworkAdapterDnsDhcp(string adapterName)
    {
        var name = RequireNetworkAdapterName(adapterName);
        return RunProcessCapture("netsh.exe", "interface", "ip", "set", "dnsservers", $"name={name}", "source=dhcp").Trim();
    }

    public static IReadOnlyList<NetworkProfileInfo> GetNetworkProfiles()
    {
        const string script = @"
$profiles = Get-NetConnectionProfile -ErrorAction SilentlyContinue |
  Sort-Object InterfaceAlias |
  Select-Object Name,InterfaceAlias,InterfaceIndex,NetworkCategory,IPv4Connectivity,IPv6Connectivity
ConvertTo-Json -InputObject @($profiles) -Depth 3";
        var output = RunPowerShellCapture(script).Trim();
        return ParseNetworkProfiles(output);
    }

    public static string SetNetworkProfileCategory(string interfaceAlias, string category)
    {
        var alias = RequireNetworkAdapterName(interfaceAlias);
        var safeCategory = NormalizeNetworkCategory(category);
        return RunPowerShellCapture($"Set-NetConnectionProfile -InterfaceAlias '{EscapePowerShellSingleQuotedString(alias)}' -NetworkCategory {safeCategory}").Trim();
    }

    public static IReadOnlyList<Ipv4RouteInfo> GetIpv4Routes()
    {
        const string script = @"
$routes = Get-NetRoute -AddressFamily IPv4 -ErrorAction SilentlyContinue |
  Sort-Object DestinationPrefix,RouteMetric,InterfaceAlias |
  Select-Object -First 180 DestinationPrefix,NextHop,InterfaceAlias,InterfaceIndex,RouteMetric,Protocol,PolicyStore
ConvertTo-Json -InputObject @($routes) -Depth 3";
        var output = RunPowerShellCapture(script).Trim();
        return ParseIpv4Routes(output);
    }

    public static string AddIpv4Route(string destinationPrefix, string nextHop, string interfaceAlias, string routeMetric)
    {
        var prefix = RequireIpv4Prefix(destinationPrefix);
        var gateway = RequireIpv4Address(nextHop, "下一跳");
        var alias = RequireNetworkAdapterName(interfaceAlias);
        var metric = RequireOptionalInteger(routeMetric, "跃点数", 1, 9999);
        var metricPart = metric.HasValue
            ? $" -RouteMetric {metric.Value.ToString(CultureInfo.InvariantCulture)}"
            : string.Empty;

        return RunPowerShellCapture($"New-NetRoute -DestinationPrefix '{prefix}' -NextHop '{gateway}' -InterfaceAlias '{EscapePowerShellSingleQuotedString(alias)}'{metricPart}").Trim();
    }

    public static string DeleteIpv4Route(string destinationPrefix, string nextHop, string interfaceAlias)
    {
        var prefix = RequireIpv4Prefix(destinationPrefix);
        var gateway = RequireIpv4Address(nextHop, "下一跳");
        var alias = RequireNetworkAdapterName(interfaceAlias);
        return RunPowerShellCapture($"Remove-NetRoute -DestinationPrefix '{prefix}' -NextHop '{gateway}' -InterfaceAlias '{EscapePowerShellSingleQuotedString(alias)}' -Confirm:$false").Trim();
    }

    public static string FlushDnsCache()
    {
        return RunProcessCapture("ipconfig.exe", "/flushdns").Trim();
    }

    public static IReadOnlyList<DriveStorageInfo> GetDriveStorageInfo()
    {
        return DriveInfo.GetDrives()
            .Where(drive => drive.IsReady && drive.DriveType is DriveType.Fixed or DriveType.Removable)
            .Select(drive =>
            {
                var used = drive.TotalSize - drive.AvailableFreeSpace;
                var percent = drive.TotalSize <= 0 ? 0 : used * 100d / drive.TotalSize;

                return new DriveStorageInfo(
                    drive.Name,
                    string.IsNullOrWhiteSpace(drive.VolumeLabel) ? "本地磁盘" : drive.VolumeLabel,
                    drive.DriveFormat,
                    FormatBytes((ulong)used),
                    FormatBytes((ulong)drive.AvailableFreeSpace),
                    FormatBytes((ulong)drive.TotalSize),
                    percent);
            })
            .OrderBy(drive => drive.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static StorageSettings GetStorageSettings()
    {
        return new StorageSettings(
            ReadCurrentUserDword(StoragePolicyKey, "01", 0) != 0,
            ReadCurrentUserDword(StoragePolicyKey, "04", 1) != 0,
            ReadCurrentUserDword(StoragePolicyKey, "2048", 0));
    }

    public static void SaveStorageSettings(StorageSettings settings)
    {
        WriteCurrentUserDword(StoragePolicyKey, "01", settings.StorageSenseEnabled ? 1 : 0);
        WriteCurrentUserDword(StoragePolicyKey, "04", settings.TemporaryFilesCleanupEnabled ? 1 : 0);
        WriteCurrentUserDword(StoragePolicyKey, "2048", settings.CadenceDays);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\StorageSense\\Parameters\\StoragePolicy");
    }

    public static IReadOnlyList<StorageMaintenanceTarget> GetStorageMaintenanceTargets()
    {
        var windowsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var targets = new[]
        {
            ("当前用户临时文件", Path.GetTempPath()),
            ("Windows 临时文件", Path.Combine(windowsFolder, "Temp")),
            ("Windows Update 下载缓存", Path.Combine(windowsFolder, "SoftwareDistribution", "Download"))
        };

        return targets
            .Select(target =>
            {
                var result = MeasureDirectory(target.Item2);
                return new StorageMaintenanceTarget(
                    target.Item1,
                    target.Item2,
                    result.Exists ? (result.Bytes == 0 ? "0 GB" : FormatBytes(result.Bytes)) : "不存在",
                    result.Exists
                        ? $"{result.Files} 个文件，{result.Directories} 个文件夹，{result.Errors} 个读取失败"
                        : "目录不存在");
            })
            .ToList();
    }

    public static string CleanUserTempFiles()
    {
        return CleanKnownDirectoryContents(Path.GetTempPath(), olderThanOneDay: true);
    }

    public static string CleanWindowsTempFiles()
    {
        return CleanKnownDirectoryContents(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp"), olderThanOneDay: true);
    }

    public static string CleanWindowsUpdateDownloadCache()
    {
        var output = new List<string>
        {
            StopService("wuauserv"),
            StopService("BITS"),
            CleanKnownDirectoryContents(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SoftwareDistribution", "Download"), olderThanOneDay: false),
            StartService("BITS"),
            StartService("wuauserv")
        };

        return JoinCommandOutputs(output.ToArray());
    }

    public static string EmptyRecycleBin()
    {
        var result = SHEmptyRecycleBin(IntPtr.Zero, null, SherbNoConfirmation | SherbNoProgressUi | SherbNoSound);
        return result == 0 ? "回收站已清空。" : $"清空回收站失败，错误代码：{result}";
    }

    public static string AnalyzeComponentStore()
    {
        return RunProcessCapture("dism.exe", "/Online", "/Cleanup-Image", "/AnalyzeComponentStore").Trim();
    }

    public static string StartComponentCleanup()
    {
        return RunProcessCapture("dism.exe", "/Online", "/Cleanup-Image", "/StartComponentCleanup").Trim();
    }

    public static IReadOnlyList<InstalledAppInfo> GetInstalledApps()
    {
        var apps = new List<InstalledAppInfo>();
        AddInstalledApps(Registry.CurrentUser, UninstallKey, "当前用户", apps);
        AddInstalledApps(Registry.LocalMachine, UninstallKey, "所有用户", apps);
        AddInstalledApps(Registry.LocalMachine, WowUninstallKey, "所有用户 32 位", apps);

        return apps
            .GroupBy(app => $"{app.Name}|{app.Publisher}|{app.Version}", StringComparer.CurrentCultureIgnoreCase)
            .Select(group => group.First())
            .OrderBy(app => app.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static string UninstallApp(InstalledAppInfo app, bool preferQuiet)
    {
        var command = preferQuiet && !string.IsNullOrWhiteSpace(app.QuietUninstallCommand)
            ? app.QuietUninstallCommand
            : app.UninstallCommand;

        if (string.IsNullOrWhiteSpace(command))
        {
            throw new InvalidOperationException("这个应用没有提供卸载命令。");
        }

        return RunCommandCapture(command.Trim());
    }

    public static IReadOnlyList<TimeZoneInfo> GetSystemTimeZones()
    {
        return TimeZoneInfo.GetSystemTimeZones();
    }

    public static string CurrentTimeZoneId => TimeZoneInfo.Local.Id;

    public static string CurrentTimeSource
    {
        get
        {
            var output = RunProcessCapture("w32tm.exe", "/query", "/source").Trim();
            return string.IsNullOrWhiteSpace(output) ? "未知" : output;
        }
    }

    public static void SetCurrentTimeZone(string timeZoneId)
    {
        if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            return;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = "tzutil.exe",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        startInfo.ArgumentList.Add("/s");
        startInfo.ArgumentList.Add(timeZoneId);

        using var process = Process.Start(startInfo);
        if (process is null)
        {
            throw new InvalidOperationException("无法启动时区设置工具。");
        }

        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"设置时区失败，退出代码：{process.ExitCode}");
        }

        BroadcastSettingChange("intl");
    }

    public static string QueryTimeSyncStatus()
    {
        return RunProcessCapture("w32tm.exe", "/query", "/status").Trim();
    }

    public static string ResyncTime()
    {
        return RunProcessCapture("w32tm.exe", "/resync").Trim();
    }

    public static string RediscoverTimeSource()
    {
        return RunProcessCapture("w32tm.exe", "/resync", "/rediscover").Trim();
    }

    public static string SetNtpServer(string server)
    {
        if (string.IsNullOrWhiteSpace(server))
        {
            throw new ArgumentException("请输入 NTP 服务器。", nameof(server));
        }

        return RunProcessCapture("w32tm.exe", "/config", $"/manualpeerlist:{server.Trim()}", "/syncfromflags:manual", "/update").Trim();
    }

    public static RegionFormatSettings GetRegionFormatSettings()
    {
        var culture = CultureInfo.CurrentCulture.DateTimeFormat;

        return new RegionFormatSettings(
            ReadCurrentUserString(InternationalKey, "sShortDate", culture.ShortDatePattern),
            ReadCurrentUserString(InternationalKey, "sLongDate", culture.LongDatePattern),
            ReadCurrentUserString(InternationalKey, "sShortTime", culture.ShortTimePattern),
            ReadCurrentUserString(InternationalKey, "sTimeFormat", culture.LongTimePattern),
            ReadCurrentUserDword(InternationalKey, "iFirstDayOfWeek", (int)culture.FirstDayOfWeek),
            ReadCurrentUserDword(InternationalKey, "iMeasure", RegionInfo.CurrentRegion.IsMetric ? 0 : 1) == 0);
    }

    public static void SaveRegionFormatSettings(RegionFormatSettings settings)
    {
        WriteCurrentUserString(InternationalKey, "sShortDate", settings.ShortDatePattern);
        WriteCurrentUserString(InternationalKey, "sLongDate", settings.LongDatePattern);
        WriteCurrentUserString(InternationalKey, "sShortTime", settings.ShortTimePattern);
        WriteCurrentUserString(InternationalKey, "sTimeFormat", settings.LongTimePattern);
        WriteCurrentUserDword(InternationalKey, "iFirstDayOfWeek", settings.FirstDayOfWeek);
        WriteCurrentUserDword(InternationalKey, "iMeasure", settings.UseMetricSystem ? 0 : 1);

        BroadcastSettingChange("intl");
    }

    public static EaseDisplaySettings GetEaseDisplaySettings()
    {
        return new EaseDisplaySettings(
            GetAnimationInfo().IsEnabled,
            ReadCurrentUserDword($@"{AccessibilityKey}\DynamicScrollbars", "DynamicScrollbars", 1) != 0,
            TransparencyEnabled);
    }

    public static void SaveEaseDisplaySettings(EaseDisplaySettings settings)
    {
        var animationInfo = GetAnimationInfo();
        animationInfo.IsEnabled = settings.ShowAnimations;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetAnimation, animationInfo.cbSize, ref animationInfo, SpifUpdateIniFile | SpifSendChange),
            "无法修改 Windows 动画设置。");

        WriteCurrentUserDword($@"{AccessibilityKey}\DynamicScrollbars", "DynamicScrollbars", settings.AutomaticallyHideScrollBars ? 1 : 0);
        TransparencyEnabled = settings.TransparencyEnabled;

        BroadcastSettingChange("Control Panel\\Accessibility");
    }

    public static GameBarSettings GetGameBarSettings()
    {
        return new GameBarSettings(
            ReadCurrentUserDword(GameDvrKey, "AppCaptureEnabled", 1) != 0
                && ReadCurrentUserDword(GameConfigStoreKey, "GameDVR_Enabled", 1) != 0,
            ReadCurrentUserDword(GameBarKey, "UseNexusForGameBarEnabled", 1) != 0,
            ReadCurrentUserDword(GameBarKey, "ShowStartupPanel", 1) != 0);
    }

    public static void SaveGameBarSettings(GameBarSettings settings)
    {
        WriteCurrentUserDword(GameDvrKey, "AppCaptureEnabled", settings.GameBarEnabled ? 1 : 0);
        WriteCurrentUserDword(GameConfigStoreKey, "GameDVR_Enabled", settings.GameBarEnabled ? 1 : 0);
        WriteCurrentUserDword(GameBarKey, "UseNexusForGameBarEnabled", settings.OpenWithControllerButton ? 1 : 0);
        WriteCurrentUserDword(GameBarKey, "ShowStartupPanel", settings.ShowStartupTips ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\GameBar");
    }

    public static GameCapturesSettings GetGameCapturesSettings()
    {
        return new GameCapturesSettings(
            ReadCurrentUserDword(GameDvrKey, "AppCaptureEnabled", 1) != 0,
            ReadCurrentUserDword(GameDvrKey, "HistoricalCaptureEnabled", 0) != 0,
            ReadCurrentUserDword(GameDvrKey, "AudioCaptureEnabled", 1) != 0,
            ReadCurrentUserDword(GameDvrKey, "CursorCaptureEnabled", 1) != 0,
            GetCapturesFolder());
    }

    public static void SaveGameCapturesSettings(GameCapturesSettings settings)
    {
        WriteCurrentUserDword(GameDvrKey, "AppCaptureEnabled", settings.CaptureEnabled ? 1 : 0);
        WriteCurrentUserDword(GameDvrKey, "HistoricalCaptureEnabled", settings.BackgroundRecordingEnabled ? 1 : 0);
        WriteCurrentUserDword(GameDvrKey, "AudioCaptureEnabled", settings.AudioCaptureEnabled ? 1 : 0);
        WriteCurrentUserDword(GameDvrKey, "CursorCaptureEnabled", settings.CursorCaptureEnabled ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\GameDVR");
    }

    public static GameModeSettings GetGameModeSettings()
    {
        return new GameModeSettings(
            ReadCurrentUserDword(GameBarKey, "AutoGameModeEnabled", 1) != 0);
    }

    public static void SaveGameModeSettings(GameModeSettings settings)
    {
        WriteCurrentUserDword(GameBarKey, "AutoGameModeEnabled", settings.GameModeEnabled ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\GameBar");
    }

    public static SearchPermissionSettings GetSearchPermissionSettings()
    {
        return new SearchPermissionSettings(
            Math.Clamp(ReadCurrentUserDword(SearchSettingsKey, "SafeSearchMode", 1), 0, 2),
            ReadCurrentUserDword(SearchSettingsKey, "IsMSACloudSearchEnabled", 1) != 0,
            ReadCurrentUserDword(SearchSettingsKey, "IsAADCloudSearchEnabled", 1) != 0,
            ReadCurrentUserDword(SearchSettingsKey, "IsDeviceSearchHistoryEnabled", 1) != 0,
            ReadCurrentUserDword(SearchKey, "AllowSearchToUseLocation", 0) != 0);
    }

    public static void SaveSearchPermissionSettings(SearchPermissionSettings settings)
    {
        WriteCurrentUserDword(SearchSettingsKey, "SafeSearchMode", Math.Clamp(settings.SafeSearchMode, 0, 2));
        WriteCurrentUserDword(SearchSettingsKey, "IsMSACloudSearchEnabled", settings.MicrosoftAccountCloudSearchEnabled ? 1 : 0);
        WriteCurrentUserDword(SearchSettingsKey, "IsAADCloudSearchEnabled", settings.WorkOrSchoolCloudSearchEnabled ? 1 : 0);
        WriteCurrentUserDword(SearchSettingsKey, "IsDeviceSearchHistoryEnabled", settings.DeviceHistoryEnabled ? 1 : 0);
        WriteCurrentUserDword(SearchKey, "AllowSearchToUseLocation", settings.SearchUsesLocation ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\SearchSettings");
    }

    public static SearchWindowsSettings GetSearchWindowsSettings()
    {
        return new SearchWindowsSettings(
            ReadCurrentUserDword(SearchSettingsKey, "SearchMode", 0) != 0,
            ReadCurrentUserDword(SearchSettingsKey, "RespectPowerModes", 1) != 0,
            FormatServiceStartup(ReadLocalMachineDword(WindowsSearchServiceKey, "Start", 0)));
    }

    public static void SaveSearchWindowsSettings(SearchWindowsSettings settings)
    {
        WriteCurrentUserDword(SearchSettingsKey, "SearchMode", settings.EnhancedSearchEnabled ? 1 : 0);
        WriteCurrentUserDword(SearchSettingsKey, "RespectPowerModes", settings.RespectPowerSettings ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\SearchSettings");
    }

    public static IReadOnlyList<DisplayInfo> GetDisplayInfo()
    {
        var displays = new List<DisplayInfo>();

        for (uint index = 0; ; index++)
        {
            var device = DisplayDevice.Create();
            if (!EnumDisplayDevices(null, index, ref device, 0))
            {
                break;
            }

            if ((device.StateFlags & DisplayDeviceActive) == 0)
            {
                continue;
            }

            var mode = DevMode.Create();
            var hasMode = EnumDisplaySettings(device.DeviceName, EnumCurrentSettings, ref mode);
            displays.Add(new DisplayInfo(
                device.DeviceName,
                string.IsNullOrWhiteSpace(device.DeviceString) ? device.DeviceName : device.DeviceString,
                hasMode ? $"{mode.dmPelsWidth} x {mode.dmPelsHeight}" : "未知",
                hasMode ? $"{mode.dmDisplayFrequency} Hz" : "未知",
                hasMode ? $"{mode.dmBitsPerPel} 位" : "未知",
                (device.StateFlags & DisplayDevicePrimaryDevice) != 0));
        }

        return displays;
    }

    public static IReadOnlyList<DisplayModeInfo> GetDisplayModes(string deviceName)
    {
        var name = RequireNonEmpty(deviceName, "显示器设备名");
        var current = DevMode.Create();
        var hasCurrent = EnumDisplaySettings(name, EnumCurrentSettings, ref current);
        var modes = new Dictionary<string, DisplayModeInfo>(StringComparer.OrdinalIgnoreCase);

        for (var index = 0; ; index++)
        {
            var mode = DevMode.Create();
            if (!EnumDisplaySettings(name, index, ref mode))
            {
                break;
            }

            AddDisplayMode(name, mode, hasCurrent && SameDisplayMode(mode, current), modes);
        }

        if (hasCurrent)
        {
            AddDisplayMode(name, current, true, modes);
        }

        return modes.Values
            .OrderByDescending(mode => mode.Current)
            .ThenByDescending(mode => mode.Width * mode.Height)
            .ThenByDescending(mode => mode.RefreshRate)
            .ThenByDescending(mode => mode.BitsPerPixel)
            .ToList();
    }

    public static string SetDisplayMode(DisplayModeInfo mode)
    {
        ArgumentNullException.ThrowIfNull(mode);
        return SetDisplayMode(mode.DeviceName, mode.Width, mode.Height, mode.RefreshRate, mode.BitsPerPixel);
    }

    public static string SetDisplayMode(string deviceName, int width, int height, int refreshRate, int bitsPerPixel)
    {
        var name = RequireNonEmpty(deviceName, "显示器设备名");
        if (width <= 0 || height <= 0 || refreshRate <= 0 || bitsPerPixel <= 0)
        {
            throw new InvalidOperationException("显示模式参数无效。");
        }

        if (!TryFindDisplayMode(name, width, height, refreshRate, bitsPerPixel, out var mode))
        {
            throw new InvalidOperationException("没有找到这个显示器支持的匹配显示模式。");
        }

        mode.dmFields = DmPelsWidth | DmPelsHeight | DmDisplayFrequency | DmBitsPerPel;
        var result = ChangeDisplaySettingsEx(name, ref mode, IntPtr.Zero, CdsUpdateRegistry, IntPtr.Zero);
        if (result == DispChangeSuccessful)
        {
            BroadcastSettingChange("Display");
            return "显示模式已应用。";
        }

        if (result == DispChangeRestart)
        {
            BroadcastSettingChange("Display");
            return "显示模式已写入，重启后生效。";
        }

        throw new InvalidOperationException(FormatDisplayChangeResult(result));
    }

    public static MultitaskingSettings GetMultitaskingSettings()
    {
        return new MultitaskingSettings(
            ReadCurrentUserString(DesktopKey, "WindowArrangementActive", "1") != "0",
            ReadCurrentUserDword(ExplorerAdvancedKey, "SnapFill", 1) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "SnapAssist", 1) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "JointResize", 1) != 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "VirtualDesktopTaskbarFilter", 0) == 0,
            ReadCurrentUserDword(ExplorerAdvancedKey, "VirtualDesktopAltTabFilter", 0) == 0);
    }

    public static void SaveMultitaskingSettings(MultitaskingSettings settings)
    {
        WriteCurrentUserString(DesktopKey, "WindowArrangementActive", settings.SnapWindowsEnabled ? "1" : "0");
        WriteCurrentUserDword(ExplorerAdvancedKey, "SnapFill", settings.SnapFillEnabled ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "SnapAssist", settings.SnapAssistEnabled ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "JointResize", settings.JointResizeEnabled ? 1 : 0);
        WriteCurrentUserDword(ExplorerAdvancedKey, "VirtualDesktopTaskbarFilter", settings.ShowTaskbarWindowsOnAllDesktops ? 0 : 1);
        WriteCurrentUserDword(ExplorerAdvancedKey, "VirtualDesktopAltTabFilter", settings.ShowAltTabWindowsOnAllDesktops ? 0 : 1);

        BroadcastSettingChange("Control Panel\\Desktop");
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\Advanced");
    }

    public static RemoteDesktopSettings GetRemoteDesktopSettings()
    {
        return new RemoteDesktopSettings(
            ReadLocalMachineDword(TerminalServerKey, "fDenyTSConnections", 1) == 0,
            ReadLocalMachineDword(RdpTcpKey, "UserAuthentication", 1) != 0,
            Environment.MachineName);
    }

    public static void SaveRemoteDesktopSettings(RemoteDesktopSettings settings)
    {
        WriteLocalMachineDword(TerminalServerKey, "fDenyTSConnections", settings.RemoteDesktopEnabled ? 0 : 1);
        WriteLocalMachineDword(RdpTcpKey, "UserAuthentication", settings.NetworkLevelAuthenticationEnabled ? 1 : 0);
        BroadcastSettingChange("SYSTEM\\CurrentControlSet\\Control\\Terminal Server");
    }

    public static string GetRemoteDesktopFirewallRules()
    {
        const string script = @"
$rules = Get-NetFirewallRule -Name 'RemoteDesktop-UserMode-In-TCP','RemoteDesktop-UserMode-In-UDP','RemoteDesktop-Shadow-In-TCP' -ErrorAction SilentlyContinue
if (-not $rules) {
  '没有找到远程桌面防火墙规则。'
} else {
  $rules | Select-Object Name, DisplayName, Enabled, Profile | Format-Table -AutoSize | Out-String
}";
        return RunPowerShellCapture(script).Trim();
    }

    public static string SetRemoteDesktopFirewallRules(bool enabled)
    {
        var value = enabled ? "True" : "False";
        var script = @$"
$rules = Get-NetFirewallRule -Name 'RemoteDesktop-UserMode-In-TCP','RemoteDesktop-UserMode-In-UDP','RemoteDesktop-Shadow-In-TCP' -ErrorAction SilentlyContinue
if (-not $rules) {{
  '没有找到远程桌面防火墙规则。'
}} else {{
  $rules | Set-NetFirewallRule -Enabled {value}
  $rules | Select-Object Name, Enabled, Profile | Format-Table -AutoSize | Out-String
}}";
        return RunPowerShellCapture(script).Trim();
    }

    public static IReadOnlyList<PrinterInfo> GetPrinters()
    {
        var printers = new List<PrinterInfo>();
        var defaultPrinter = GetDefaultPrinterName();

        using (var devicesKey = Registry.CurrentUser.OpenSubKey(PrintersDevicesKey))
        {
            if (devicesKey is not null)
            {
                foreach (var name in devicesKey.GetValueNames().Where(name => !string.IsNullOrWhiteSpace(name)))
                {
                    printers.Add(new PrinterInfo(
                        name,
                        devicesKey.GetValue(name)?.ToString() ?? string.Empty,
                        name.Equals(defaultPrinter, StringComparison.CurrentCultureIgnoreCase)));
                }
            }
        }

        if (printers.Count == 0)
        {
            using var machinePrinters = Registry.LocalMachine.OpenSubKey(LocalMachinePrintersKey);
            if (machinePrinters is not null)
            {
                foreach (var name in machinePrinters.GetSubKeyNames().Where(name => !string.IsNullOrWhiteSpace(name)))
                {
                    printers.Add(new PrinterInfo(
                        name,
                        "系统打印机",
                        name.Equals(defaultPrinter, StringComparison.CurrentCultureIgnoreCase)));
                }
            }
        }

        return printers
            .OrderByDescending(printer => printer.IsDefault)
            .ThenBy(printer => printer.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static void SetDefaultPrinter(string printerName)
    {
        if (string.IsNullOrWhiteSpace(printerName))
        {
            return;
        }

        ThrowIfFalse(SetDefaultPrinterNative(printerName), "无法设置默认打印机。");
        BroadcastSettingChange("windows");
    }

    public static TypingSettings GetTypingSettings()
    {
        return new TypingSettings(
            ReadCurrentUserDword(InputSettingsKey, "EnableAutocorrection", 1) != 0,
            ReadCurrentUserDword(InputSettingsKey, "EnableSpellchecking", 1) != 0,
            ReadCurrentUserDword(InputSettingsKey, "EnableHwkbTextPrediction", 0) != 0);
    }

    public static void SaveTypingSettings(TypingSettings settings)
    {
        WriteCurrentUserDword(InputSettingsKey, "EnableAutocorrection", settings.AutocorrectMisspelledWords ? 1 : 0);
        WriteCurrentUserDword(InputSettingsKey, "EnableSpellchecking", settings.HighlightMisspelledWords ? 1 : 0);
        WriteCurrentUserDword(InputSettingsKey, "EnableHwkbTextPrediction", settings.HardwareKeyboardTextSuggestions ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Input\\Settings");
    }

    public static UsbSettings GetUsbSettings()
    {
        return new UsbSettings(ReadCurrentUserDword(UsbShellKey, "NotifyOnUsbErrors", 1) != 0);
    }

    public static void SaveUsbSettings(UsbSettings settings)
    {
        WriteCurrentUserDword(UsbShellKey, "NotifyOnUsbErrors", settings.NotifyOnUsbErrors ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Shell\\USB");
    }

    public static IReadOnlyList<AudioDeviceInfo> GetAudioDevices()
    {
        var devices = new List<AudioDeviceInfo>();

        for (var index = 0; index < WaveOutGetNumDevs(); index++)
        {
            var caps = WaveOutCaps.Create();
            if (WaveOutGetDevCaps((IntPtr)index, ref caps, Marshal.SizeOf<WaveOutCaps>()) == 0)
            {
                devices.Add(new AudioDeviceInfo(caps.szPname, "播放", index));
            }
        }

        for (var index = 0; index < WaveInGetNumDevs(); index++)
        {
            var caps = WaveInCaps.Create();
            if (WaveInGetDevCaps((IntPtr)index, ref caps, Marshal.SizeOf<WaveInCaps>()) == 0)
            {
                devices.Add(new AudioDeviceInfo(caps.szPname, "录制", index));
            }
        }

        return devices;
    }

    public static IReadOnlyList<AudioEndpointInfo> GetAudioEndpoints()
    {
        var endpoints = new List<AudioEndpointInfo>();
        IMMDeviceEnumerator? enumerator = null;
        try
        {
            enumerator = (IMMDeviceEnumerator)new MMDeviceEnumeratorComObject();
            AddAudioEndpoints(enumerator, AudioDataFlow.Render, "播放", endpoints);
            AddAudioEndpoints(enumerator, AudioDataFlow.Capture, "录制", endpoints);
        }
        catch
        {
            return [];
        }
        finally
        {
            if (enumerator is not null)
            {
                Marshal.ReleaseComObject(enumerator);
            }
        }

        return endpoints
            .OrderBy(endpoint => endpoint.Direction, StringComparer.CurrentCultureIgnoreCase)
            .ThenByDescending(endpoint => endpoint.DefaultConsole || endpoint.DefaultMultimedia || endpoint.DefaultCommunications)
            .ThenBy(endpoint => endpoint.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static string SetDefaultAudioEndpoint(string endpointId)
    {
        var id = RequireNonEmpty(endpointId, "音频端点 ID");
        IPolicyConfig? policyConfig = null;
        try
        {
            policyConfig = (IPolicyConfig)new PolicyConfigClientComObject();
            foreach (AudioRole role in new[] { AudioRole.Console, AudioRole.Multimedia, AudioRole.Communications })
            {
                var result = policyConfig.SetDefaultEndpoint(id, role);
                if (result != 0)
                {
                    Marshal.ThrowExceptionForHR(result);
                }
            }
        }
        finally
        {
            if (policyConfig is not null)
            {
                Marshal.ReleaseComObject(policyConfig);
            }
        }

        BroadcastSettingChange("Audio");
        return "默认音频设备已更新。部分应用需要重启后才会读取新默认设备。";
    }

    public static int GetWaveOutVolumePercent()
    {
        return WaveOutGetVolume(IntPtr.Zero, out var volume) == 0
            ? (int)Math.Round((((volume & 0xffff) + ((volume >> 16) & 0xffff)) / 2d) * 100d / 0xffff)
            : 0;
    }

    public static void SetWaveOutVolumePercent(int percent)
    {
        var clamped = Math.Clamp(percent, 0, 100);
        var value = (uint)Math.Round(clamped * 0xffff / 100d);
        var volume = value | (value << 16);
        if (WaveOutSetVolume(IntPtr.Zero, volume) != 0)
        {
            throw new InvalidOperationException("无法修改系统音量。");
        }
    }

    public static ColorFilterSettings GetColorFilterSettings()
    {
        return new ColorFilterSettings(
            ReadCurrentUserDword(ColorFilteringKey, "Active", 0) != 0,
            ReadCurrentUserDword(ColorFilteringKey, "FilterType", 0));
    }

    public static void SaveColorFilterSettings(ColorFilterSettings settings)
    {
        WriteCurrentUserDword(ColorFilteringKey, "Active", settings.Enabled ? 1 : 0);
        WriteCurrentUserDword(ColorFilteringKey, "FilterType", Math.Clamp(settings.FilterType, 0, 5));
        BroadcastSettingChange("Software\\Microsoft\\ColorFiltering");
    }

    public static MagnifierSettings GetMagnifierSettings()
    {
        return new MagnifierSettings(
            ReadCurrentUserDword(ScreenMagnifierKey, "Invert", 0) != 0,
            ReadCurrentUserDword(ScreenMagnifierKey, "FollowMouse", 1) != 0,
            ReadCurrentUserDword(ScreenMagnifierKey, "FollowKeyboard", 1) != 0,
            ReadCurrentUserDword(ScreenMagnifierKey, "FollowCaret", 1) != 0,
            ReadCurrentUserDword(ScreenMagnifierKey, "Magnification", 200));
    }

    public static void SaveMagnifierSettings(MagnifierSettings settings)
    {
        WriteCurrentUserDword(ScreenMagnifierKey, "Invert", settings.InvertColors ? 1 : 0);
        WriteCurrentUserDword(ScreenMagnifierKey, "FollowMouse", settings.FollowMouse ? 1 : 0);
        WriteCurrentUserDword(ScreenMagnifierKey, "FollowKeyboard", settings.FollowKeyboard ? 1 : 0);
        WriteCurrentUserDword(ScreenMagnifierKey, "FollowCaret", settings.FollowTextCursor ? 1 : 0);
        WriteCurrentUserDword(ScreenMagnifierKey, "Magnification", Math.Clamp(settings.MagnificationPercent, 100, 1600));
        BroadcastSettingChange("Software\\Microsoft\\ScreenMagnifier");
    }

    public static DefenderStatus GetDefenderStatus()
    {
        return new DefenderStatus(
            GetServiceState("WinDefend"),
            ReadServiceStartupType("WinDefend"),
            GetServiceState("SecurityHealthService"),
            ReadServiceStartupType("SecurityHealthService"),
            FindDefenderCommandPath(),
            ReadLocalMachineDword(DefenderPolicyKey, "DisableAntiSpyware", 0) != 0,
            ReadLocalMachineDword(DefenderRealtimePolicyKey, "DisableRealtimeMonitoring", 0) != 0);
    }

    public static string UpdateDefenderSignatures()
    {
        return RunDefenderCommand("-SignatureUpdate").Trim();
    }

    public static string StartDefenderQuickScan()
    {
        return RunDefenderCommand("-Scan", "-ScanType", "1").Trim();
    }

    public static string StartDefenderFullScan()
    {
        return RunDefenderCommand("-Scan", "-ScanType", "2").Trim();
    }

    public static string SetDefenderRealtimeMonitoring(bool enabled)
    {
        var value = enabled ? "$false" : "$true";
        var script = $"Set-MpPreference -DisableRealtimeMonitoring {value}; Get-MpPreference | Select-Object -ExpandProperty DisableRealtimeMonitoring";
        return RunPowerShellCapture(script).Trim();
    }

    public static ActivationStatus GetActivationStatus()
    {
        const string key = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";

        return new ActivationStatus(
            ReadLocalMachineString(key, "ProductName", "Windows"),
            ReadLocalMachineString(key, "EditionID", "未知"),
            ReadLocalMachineString(key, "ProductId", "未知"),
            ReadLocalMachineString(key, "InstallationType", "未知"),
            GetServiceState("sppsvc"),
            ReadServiceStartupType("sppsvc"));
    }

    public static string InstallProductKey(string productKey)
    {
        if (string.IsNullOrWhiteSpace(productKey))
        {
            throw new ArgumentException("请输入产品密钥。", nameof(productKey));
        }

        return RunSlmgr("/ipk", productKey.Trim()).Trim();
    }

    public static string ActivateWindows()
    {
        return RunSlmgr("/ato").Trim();
    }

    public static string GetBasicActivationInfo()
    {
        return RunSlmgr("/dli").Trim();
    }

    public static string GetDetailedActivationInfo()
    {
        return RunSlmgr("/dlv").Trim();
    }

    public static DeliveryOptimizationSettings GetDeliveryOptimizationSettings()
    {
        return new DeliveryOptimizationSettings(
            ReadLocalMachineDword(DeliveryOptimizationConfigKey, "DODownloadMode", 1));
    }

    public static void SaveDeliveryOptimizationSettings(DeliveryOptimizationSettings settings)
    {
        WriteLocalMachineDword(DeliveryOptimizationConfigKey, "DODownloadMode", settings.DownloadMode);
        BroadcastSettingChange("DeliveryOptimization");
    }

    public static DeveloperSettings GetDeveloperSettings()
    {
        return new DeveloperSettings(
            ReadLocalMachineDword(AppModelUnlockKey, "AllowDevelopmentWithoutDevLicense", 0) != 0,
            ReadLocalMachineDword(AppModelUnlockKey, "AllowAllTrustedApps", 0) != 0);
    }

    public static void SaveDeveloperSettings(DeveloperSettings settings)
    {
        WriteLocalMachineDword(AppModelUnlockKey, "AllowDevelopmentWithoutDevLicense", settings.DeveloperModeEnabled ? 1 : 0);
        WriteLocalMachineDword(AppModelUnlockKey, "AllowAllTrustedApps", settings.TrustedAppsAllowed ? 1 : 0);
        BroadcastSettingChange("AppModelUnlock");
    }

    public static BatteryStatusInfo GetBatteryStatusInfo()
    {
        var status = new SystemPowerStatus();
        if (!GetSystemPowerStatus(ref status))
        {
            return new BatteryStatusInfo("未知", "未知", "未知", "未知");
        }

        return new BatteryStatusInfo(
            status.ACLineStatus switch
            {
                0 => "使用电池",
                1 => "接通电源",
                _ => "未知"
            },
            FormatBatteryFlag(status.BatteryFlag),
            status.BatteryLifePercent == 255 ? "未知" : $"{status.BatteryLifePercent}%",
            status.BatteryLifeTime < 0 ? "未知" : TimeSpan.FromSeconds(status.BatteryLifeTime).ToString(@"h\h\ m\m"));
    }

    public static HighContrastSettings GetHighContrastSettings()
    {
        var highContrast = GetHighContrast();
        return new HighContrastSettings(highContrast.IsEnabled, string.Empty);
    }

    public static void SaveHighContrastSettings(HighContrastSettings settings)
    {
        var highContrast = GetHighContrast();
        highContrast.IsEnabled = settings.Enabled;
        highContrast.lpszDefaultScheme = IntPtr.Zero;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetHighContrast, highContrast.cbSize, ref highContrast, SpifUpdateIniFile | SpifSendChange),
            "无法修改高对比度设置。");
    }

    public static EaseAudioSettings GetEaseAudioSettings()
    {
        return new EaseAudioSettings(
            ReadCurrentUserDword(MultimediaAudioKey, "AccessibilityMonoMixState", 0) != 0);
    }

    public static void SaveEaseAudioSettings(EaseAudioSettings settings)
    {
        WriteCurrentUserDword(MultimediaAudioKey, "AccessibilityMonoMixState", settings.MonoAudioEnabled ? 1 : 0);
        BroadcastSettingChange("Software\\Microsoft\\Multimedia\\Audio");
    }

    public static EaseMouseSettings GetEaseMouseSettings()
    {
        return new EaseMouseSettings(GetMouseKeys().IsEnabled);
    }

    public static void SaveEaseMouseSettings(EaseMouseSettings settings)
    {
        var mouseKeys = GetMouseKeys();
        mouseKeys.IsEnabled = settings.MouseKeysEnabled;
        ThrowIfFalse(
            SystemParametersInfo(SpiSetMouseKeys, mouseKeys.cbSize, ref mouseKeys, SpifUpdateIniFile | SpifSendChange),
            "无法修改鼠标键设置。");
    }

    public static TabletModeSettings GetTabletModeSettings()
    {
        return new TabletModeSettings(
            ReadCurrentUserDword(ImmersiveShellKey, "TabletMode", 0) != 0,
            ReadCurrentUserDword(ImmersiveShellKey, "SignInMode", 1),
            ReadCurrentUserDword(ImmersiveShellKey, "ConvertibleSlateModePromptPreference", 1));
    }

    public static void SaveTabletModeSettings(TabletModeSettings settings)
    {
        WriteCurrentUserDword(ImmersiveShellKey, "TabletMode", settings.TabletModeEnabled ? 1 : 0);
        WriteCurrentUserDword(ImmersiveShellKey, "SignInMode", Math.Clamp(settings.SignInMode, 0, 2));
        WriteCurrentUserDword(ImmersiveShellKey, "ConvertibleSlateModePromptPreference", Math.Clamp(settings.PromptMode, 0, 2));
        BroadcastSettingChange("ImmersiveShell");
    }

    public static SharedExperiencesSettings GetSharedExperiencesSettings()
    {
        return new SharedExperiencesSettings(
            ReadCurrentUserDword(ConnectedDevicesPlatformKey, "NearShareChannelUserAuthzPolicy", 1) != 0,
            ReadCurrentUserDword(ConnectedDevicesPlatformKey, "RomeSdkChannelUserAuthzPolicy", 1) != 0);
    }

    public static void SaveSharedExperiencesSettings(SharedExperiencesSettings settings)
    {
        WriteCurrentUserDword(ConnectedDevicesPlatformKey, "NearShareChannelUserAuthzPolicy", settings.NearbySharingEnabled ? 1 : 0);
        WriteCurrentUserDword(ConnectedDevicesPlatformKey, "RomeSdkChannelUserAuthzPolicy", settings.ShareAcrossDevicesEnabled ? 1 : 0);
        WriteCurrentUserDword(ConnectedDevicesPlatformKey, "CdpSessionUserAuthzPolicy", settings.ShareAcrossDevicesEnabled ? 1 : 0);
        BroadcastSettingChange("CDP");
    }

    public static PrivacySpeechSettings GetPrivacySpeechSettings()
    {
        return new PrivacySpeechSettings(
            ReadCurrentUserDword(SpeechOnlinePrivacyKey, "HasAccepted", 0) != 0);
    }

    public static void SavePrivacySpeechSettings(PrivacySpeechSettings settings)
    {
        WriteCurrentUserDword(SpeechOnlinePrivacyKey, "HasAccepted", settings.OnlineSpeechRecognitionEnabled ? 1 : 0);
        BroadcastSettingChange("Speech_OneCore");
    }

    public static InkingTypingPrivacySettings GetInkingTypingPrivacySettings()
    {
        return new InkingTypingPrivacySettings(
            ReadCurrentUserDword(PersonalizationSettingsKey, "AcceptedPrivacyPolicy", 0) != 0,
            ReadCurrentUserDword(InputPersonalizationKey, "RestrictImplicitInkCollection", 0) == 0,
            ReadCurrentUserDword(InputPersonalizationKey, "RestrictImplicitTextCollection", 0) == 0,
            ReadCurrentUserDword(TrainedDataStoreKey, "HarvestContacts", 1) != 0);
    }

    public static void SaveInkingTypingPrivacySettings(InkingTypingPrivacySettings settings)
    {
        WriteCurrentUserDword(PersonalizationSettingsKey, "AcceptedPrivacyPolicy", settings.AcceptedPrivacyPolicy ? 1 : 0);
        WriteCurrentUserDword(InputPersonalizationKey, "RestrictImplicitInkCollection", settings.InkCollectionEnabled ? 0 : 1);
        WriteCurrentUserDword(InputPersonalizationKey, "RestrictImplicitTextCollection", settings.TextCollectionEnabled ? 0 : 1);
        WriteCurrentUserDword(TrainedDataStoreKey, "HarvestContacts", settings.HarvestContactsEnabled ? 1 : 0);
        BroadcastSettingChange("InputPersonalization");
    }

    public static FeedbackDiagnosticsSettings GetFeedbackDiagnosticsSettings()
    {
        return new FeedbackDiagnosticsSettings(
            ReadCurrentUserDword(SiufRulesKey, "NumberOfSIUFInPeriod", 1) == 0,
            ReadLocalMachineDword(DataCollectionPolicyKey, "AllowTelemetry", 1),
            GetServiceState("DiagTrack"),
            ReadServiceStartupType("DiagTrack"));
    }

    public static void SaveFeedbackDiagnosticsSettings(FeedbackDiagnosticsSettings settings)
    {
        WriteCurrentUserDword(SiufRulesKey, "NumberOfSIUFInPeriod", settings.FeedbackRequestsDisabled ? 0 : 1);
        WriteLocalMachineDword(DataCollectionPolicyKey, "AllowTelemetry", Math.Clamp(settings.DiagnosticDataLevel, 0, 3));
        BroadcastSettingChange("DataCollection");
    }

    public static ActivityHistorySettings GetActivityHistorySettings()
    {
        return new ActivityHistorySettings(
            ReadLocalMachineDword(WindowsSystemPolicyKey, "EnableActivityFeed", 1) != 0,
            ReadLocalMachineDword(WindowsSystemPolicyKey, "PublishUserActivities", 1) != 0,
            ReadLocalMachineDword(WindowsSystemPolicyKey, "UploadUserActivities", 0) != 0);
    }

    public static void SaveActivityHistorySettings(ActivityHistorySettings settings)
    {
        WriteLocalMachineDword(WindowsSystemPolicyKey, "EnableActivityFeed", settings.ActivityFeedEnabled ? 1 : 0);
        WriteLocalMachineDword(WindowsSystemPolicyKey, "PublishUserActivities", settings.PublishUserActivities ? 1 : 0);
        WriteLocalMachineDword(WindowsSystemPolicyKey, "UploadUserActivities", settings.UploadUserActivities ? 1 : 0);
        BroadcastSettingChange("System");
    }

    public static BackupStatus GetBackupStatus()
    {
        var configurationPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Microsoft",
            "Windows",
            "FileHistory",
            "Configuration");

        return new BackupStatus(
            GetServiceState("fhsvc"),
            ReadServiceStartupType("fhsvc"),
            configurationPath,
            Directory.Exists(configurationPath) ? "存在" : "不存在");
    }

    public static RecoveryStatus GetRecoveryStatus()
    {
        var output = RunProcessCapture("reagentc.exe", "/info");
        return new RecoveryStatus(
            ReadReAgentValue(output, "Windows RE status"),
            ReadReAgentValue(output, "Recovery image location"),
            ReadReAgentValue(output, "Boot Configuration Data"),
            string.IsNullOrWhiteSpace(output) ? "无法读取 reagentc 输出。" : output.Trim());
    }

    public static string EnableWindowsRecoveryEnvironment()
    {
        return RunProcessCapture("reagentc.exe", "/enable").Trim();
    }

    public static string DisableWindowsRecoveryEnvironment()
    {
        return RunProcessCapture("reagentc.exe", "/disable").Trim();
    }

    public static PenSettings GetPenSettings()
    {
        return new PenSettings(
            ReadCurrentUserDword(PenWorkspaceKey, "PenWorkspaceAppSuggestionsEnabled", 1) != 0,
            ReadCurrentUserDword(PenWorkspaceKey, "PenWorkspaceButtonDesiredVisibility", 0) != 0);
    }

    public static void SavePenSettings(PenSettings settings)
    {
        WriteCurrentUserDword(PenWorkspaceKey, "PenWorkspaceAppSuggestionsEnabled", settings.WorkspaceSuggestionsEnabled ? 1 : 0);
        WriteCurrentUserDword(PenWorkspaceKey, "PenWorkspaceButtonDesiredVisibility", settings.WorkspaceButtonVisible ? 1 : 0);
        BroadcastSettingChange("PenWorkspace");
    }

    public static KeyboardAdvancedSettings GetKeyboardAdvancedSettings()
    {
        return new KeyboardAdvancedSettings(
            ReadCurrentUserDword(LangBarKey, "ShowStatus", 4),
            ReadCurrentUserIntString(KeyboardLayoutToggleKey, "Language Hotkey", 1));
    }

    public static void SaveKeyboardAdvancedSettings(KeyboardAdvancedSettings settings)
    {
        WriteCurrentUserDword(LangBarKey, "ShowStatus", Math.Clamp(settings.LanguageBarMode, 0, 4));
        WriteCurrentUserString(KeyboardLayoutToggleKey, "Language Hotkey", Math.Clamp(settings.InputSwitchHotkey, 1, 3).ToString(CultureInfo.InvariantCulture));
        BroadcastSettingChange("Keyboard Layout");
    }

    public static bool IsRunningAsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    public static string CurrentProcessPath =>
        Environment.ProcessPath ?? string.Empty;

    public static string RestartCurrentProcessAsAdministrator()
    {
        var path = CurrentProcessPath;
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException("无法读取当前程序路径。");
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = path,
            UseShellExecute = true,
            Verb = "runas",
            WorkingDirectory = AppContext.BaseDirectory
        };

        Process.Start(startInfo);
        return "已请求以管理员身份重新启动。";
    }

    public static void WriteOperationLog(string page, bool succeeded, string message)
    {
        try
        {
            var directory = Path.GetDirectoryName(OperationLogPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var entry = new OperationLogEntry(
                DateTimeOffset.Now,
                string.IsNullOrWhiteSpace(page) ? "未知页面" : page.Trim(),
                succeeded,
                NormalizeLogMessage(message));

            File.AppendAllText(OperationLogPath, JsonSerializer.Serialize(entry) + Environment.NewLine);
        }
        catch
        {
        }
    }

    public static IReadOnlyList<OperationLogEntry> GetOperationLogEntries(int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 300);
        if (!File.Exists(OperationLogPath))
        {
            return [];
        }

        var entries = new List<OperationLogEntry>();
        try
        {
            foreach (var line in File.ReadLines(OperationLogPath).Reverse())
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                try
                {
                    var entry = JsonSerializer.Deserialize<OperationLogEntry>(line);
                    if (entry is not null)
                    {
                        entries.Add(entry);
                    }
                }
                catch
                {
                }

                if (entries.Count >= safeLimit)
                {
                    break;
                }
            }
        }
        catch
        {
            return
            [
                new OperationLogEntry(
                    DateTimeOffset.Now,
                    "操作日志",
                    false,
                    "无法读取操作日志文件。")
            ];
        }

        return entries;
    }

    public static string ClearOperationLog()
    {
        if (File.Exists(OperationLogPath))
        {
            File.Delete(OperationLogPath);
        }

        return "操作日志已清空。";
    }

    public static string ExportOperationLog(string destinationPath)
    {
        var targetPath = RequireNonEmpty(destinationPath, "导出路径");
        var directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        if (File.Exists(OperationLogPath))
        {
            File.Copy(OperationLogPath, targetPath, overwrite: true);
        }
        else
        {
            File.WriteAllText(targetPath, string.Empty);
        }

        return $"操作日志已导出到 {targetPath}。";
    }

    public static UserAccountInfo GetCurrentUserAccountInfo()
    {
        var identity = WindowsIdentity.GetCurrent();
        return new UserAccountInfo(
            Environment.UserName,
            Environment.UserDomainName,
            identity.Name,
            identity.User?.Value ?? "未知",
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile));
    }

    public static LanguageStatus GetLanguageStatus()
    {
        using var userProfileKey = Registry.CurrentUser.OpenSubKey(UserLanguageProfileKey);
        var languages = userProfileKey is null
            ? "未知"
            : string.Join(", ", userProfileKey.GetSubKeyNames().Where(name => !string.IsNullOrWhiteSpace(name)));

        if (string.IsNullOrWhiteSpace(languages))
        {
            languages = "未配置";
        }

        return new LanguageStatus(
            CultureInfo.CurrentCulture.DisplayName,
            CultureInfo.CurrentUICulture.DisplayName,
            CultureInfo.InstalledUICulture.DisplayName,
            languages);
    }

    public static IReadOnlyList<RasPhoneBookEntry> GetRasPhoneBookEntries()
    {
        var entries = new List<RasPhoneBookEntry>();
        var paths = new[]
        {
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Microsoft", "Network", "Connections", "Pbk", "rasphone.pbk"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "Network", "Connections", "Pbk", "rasphone.pbk")
        };

        foreach (var path in paths.Where(File.Exists))
        {
            AddRasPhoneBookEntries(path, entries);
        }

        return entries
            .OrderBy(entry => entry.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static string ConnectRasEntry(string entryName)
    {
        if (string.IsNullOrWhiteSpace(entryName))
        {
            throw new InvalidOperationException("连接名称不能为空。");
        }

        return RunProcessCapture("rasdial.exe", entryName).Trim();
    }

    public static string DisconnectRasEntry(string entryName)
    {
        if (string.IsNullOrWhiteSpace(entryName))
        {
            throw new InvalidOperationException("连接名称不能为空。");
        }

        return RunProcessCapture("rasdial.exe", entryName, "/disconnect").Trim();
    }

    public static TouchpadSettings GetTouchpadSettings()
    {
        return new TouchpadSettings(
            ReadCurrentUserDword(PrecisionTouchPadKey, "LeaveOnWithMouse", 1) != 0,
            ReadCurrentUserDword(PrecisionTouchPadKey, "AAPThreshold", 2),
            ReadCurrentUserDword(PrecisionTouchPadKey, "CursorSpeed", 10));
    }

    public static void SaveTouchpadSettings(TouchpadSettings settings)
    {
        WriteCurrentUserDword(PrecisionTouchPadKey, "LeaveOnWithMouse", settings.LeaveOnWithMouse ? 1 : 0);
        WriteCurrentUserDword(PrecisionTouchPadKey, "AAPThreshold", Math.Clamp(settings.Sensitivity, 0, 3));
        WriteCurrentUserDword(PrecisionTouchPadKey, "CursorSpeed", Math.Clamp(settings.CursorSpeed, 1, 20));
        BroadcastSettingChange("PrecisionTouchPad");
    }

    public static LockScreenSettings GetLockScreenSettings()
    {
        return new LockScreenSettings(
            ReadCurrentUserDword(ContentDeliveryManagerKey, "RotatingLockScreenEnabled", 1) != 0,
            ReadCurrentUserDword(ContentDeliveryManagerKey, "RotatingLockScreenOverlayEnabled", 1) != 0,
            ReadLocalMachineString(LockScreenPolicyKey, "LockScreenImage", "未设置"));
    }

    public static void SaveLockScreenSettings(LockScreenSettings settings)
    {
        WriteCurrentUserDword(ContentDeliveryManagerKey, "RotatingLockScreenEnabled", settings.SpotlightEnabled ? 1 : 0);
        WriteCurrentUserDword(ContentDeliveryManagerKey, "RotatingLockScreenOverlayEnabled", settings.OverlayEnabled ? 1 : 0);
        BroadcastSettingChange("ContentDeliveryManager");
    }

    public static ThemeStatus GetThemeStatus()
    {
        return new ThemeStatus(
            ReadCurrentUserString(ThemesKey, "CurrentTheme", "未设置"),
            ReadCurrentUserString(CursorsKey, string.Empty, "未设置"),
            AppsUseLightTheme,
            SystemUsesLightTheme,
            TransparencyEnabled);
    }

    public static IReadOnlyList<DefaultAppAssociation> GetDefaultAppAssociations()
    {
        var associations = new List<DefaultAppAssociation>
        {
            ReadUrlAssociation("http"),
            ReadUrlAssociation("https"),
            ReadUrlAssociation("mailto"),
            ReadFileAssociation(".txt"),
            ReadFileAssociation(".pdf"),
            ReadFileAssociation(".jpg"),
            ReadFileAssociation(".png"),
            ReadFileAssociation(".mp3"),
            ReadFileAssociation(".mp4")
        };

        return associations;
    }

    public static string ExportDefaultAppAssociations(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new InvalidOperationException("导出路径不能为空。");
        }

        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        return RunProcessCapture("dism.exe", "/Online", $"/Export-DefaultAppAssociations:{path}").Trim();
    }

    public static string ImportDefaultAppAssociations(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            throw new FileNotFoundException("找不到默认应用关联 XML。", path);
        }

        return RunProcessCapture("dism.exe", "/Online", $"/Import-DefaultAppAssociations:{path}").Trim();
    }

    public static OfflineMapsStatus GetOfflineMapsStatus()
    {
        var mapDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Microsoft", "MapData");
        return new OfflineMapsStatus(
            GetServiceState("MapsBroker"),
            ReadServiceStartupType("MapsBroker"),
            mapDataPath,
            Directory.Exists(mapDataPath) ? "存在" : "不存在");
    }

    public static IReadOnlyList<AppWebsiteAssociation> GetAppWebsiteAssociations()
    {
        var associations = new List<AppWebsiteAssociation>();
        using var key = Registry.CurrentUser.OpenSubKey(AppUrlAssociationsKey);
        if (key is null)
        {
            return associations;
        }

        foreach (var host in key.GetSubKeyNames().Where(name => !string.IsNullOrWhiteSpace(name)))
        {
            using var userChoice = key.OpenSubKey($@"{host}\UserChoice");
            associations.Add(new AppWebsiteAssociation(
                host,
                userChoice?.GetValue("ProgId")?.ToString() ?? "未设置"));
        }

        return associations
            .OrderBy(association => association.Host, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public static VideoPlaybackSettings GetVideoPlaybackSettings()
    {
        return new VideoPlaybackSettings(
            ReadCurrentUserDword(VideoSettingsKey, "EnableAutoEnhanceDuringPlayback", 0) != 0,
            ReadCurrentUserDword(VideoSettingsKey, "EnableHDRForPlayback", 0) != 0,
            ReadCurrentUserDword(VideoSettingsKey, "VideoQualityOnBattery", 0));
    }

    public static void SaveVideoPlaybackSettings(VideoPlaybackSettings settings)
    {
        WriteCurrentUserDword(VideoSettingsKey, "EnableAutoEnhanceDuringPlayback", settings.AutoEnhanceEnabled ? 1 : 0);
        WriteCurrentUserDword(VideoSettingsKey, "EnableHDRForPlayback", settings.HdrPlaybackEnabled ? 1 : 0);
        WriteCurrentUserDword(VideoSettingsKey, "VideoQualityOnBattery", Math.Clamp(settings.BatteryOptimizationMode, 0, 1));
        BroadcastSettingChange("VideoSettings");
    }

    public static SignInOptionsStatus GetSignInOptionsStatus()
    {
        return new SignInOptionsStatus(
            ReadLocalMachineString(WinlogonKey, "AutoAdminLogon", "0") == "1" ? "已启用" : "未启用",
            ReadLocalMachineString(WinlogonKey, "LastUsedUsername", ReadLocalMachineString(WinlogonKey, "DefaultUserName", "未知")),
            GetServiceState("NgcSvc"),
            ReadServiceStartupType("NgcSvc"),
            GetServiceState("WbioSrvc"),
            ReadServiceStartupType("WbioSrvc"));
    }

    public static IReadOnlyList<LocalUserAccount> GetLocalUserAccounts()
    {
        var output = RunProcessCapture("net.exe", "user");
        var accounts = ParseNetUserOutput(output)
            .Select(name => new LocalUserAccount(name, "net user"))
            .ToList();

        return accounts.Count == 0
            ? [new LocalUserAccount("无法读取本地用户列表", "net user")]
            : accounts;
    }

    public static string CreateLocalUser(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidOperationException("用户名不能为空。");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("密码不能为空。");
        }

        return RunProcessCapture("net.exe", "user", userName.Trim(), password, "/add").Trim();
    }

    public static string EnableLocalUser(string userName)
    {
        return SetLocalUserActive(userName, true);
    }

    public static string DisableLocalUser(string userName)
    {
        return SetLocalUserActive(userName, false);
    }

    public static string SetLocalUserPassword(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidOperationException("用户名不能为空。");
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException("密码不能为空。");
        }

        return RunProcessCapture("net.exe", "user", userName.Trim(), password).Trim();
    }

    public static string AddLocalUserToAdministrators(string userName)
    {
        return SetLocalUserAdministratorMembership(userName, true);
    }

    public static string RemoveLocalUserFromAdministrators(string userName)
    {
        return SetLocalUserAdministratorMembership(userName, false);
    }

    public static AssignedAccessStatus GetAssignedAccessStatus()
    {
        var configuration = ReadLocalMachineString(AssignedAccessConfigurationKey, "Configuration", string.Empty);
        return new AssignedAccessStatus(
            string.IsNullOrWhiteSpace(configuration) ? "未配置" : "已配置",
            string.IsNullOrWhiteSpace(configuration) ? "未发现 Assigned Access 配置。" : configuration);
    }

    public static SyncSettings GetSyncSettings()
    {
        return new SyncSettings(
            ReadCurrentUserDword(SettingSyncKey, "SyncPolicy", 0) == 0,
            ReadCurrentUserDword($@"{SettingSyncKey}\Groups\Personalization", "Enabled", 1) != 0,
            ReadCurrentUserDword($@"{SettingSyncKey}\Groups\Credentials", "Enabled", 1) != 0,
            ReadCurrentUserDword($@"{SettingSyncKey}\Groups\Language", "Enabled", 1) != 0);
    }

    public static void SaveSyncSettings(SyncSettings settings)
    {
        WriteCurrentUserDword(SettingSyncKey, "SyncPolicy", settings.SyncEnabled ? 0 : 5);
        WriteCurrentUserDword($@"{SettingSyncKey}\Groups\Personalization", "Enabled", settings.ThemeSyncEnabled ? 1 : 0);
        WriteCurrentUserDword($@"{SettingSyncKey}\Groups\Credentials", "Enabled", settings.PasswordSyncEnabled ? 1 : 0);
        WriteCurrentUserDword($@"{SettingSyncKey}\Groups\Language", "Enabled", settings.LanguageSyncEnabled ? 1 : 0);
        BroadcastSettingChange("SettingSync");
    }

    public static MousePointerSettings GetMousePointerSettings()
    {
        return new MousePointerSettings(
            ReadCurrentUserDword(AccessibilityCursorKey, "CursorBaseSize", 32),
            ReadCurrentUserDword(AccessibilityCursorKey, "CursorType", 0),
            ReadCurrentUserString(CursorsKey, string.Empty, "未设置"));
    }

    public static void SaveMousePointerSettings(MousePointerSettings settings)
    {
        WriteCurrentUserDword(AccessibilityCursorKey, "CursorBaseSize", Math.Clamp(settings.CursorSize, 1, 128));
        WriteCurrentUserDword(AccessibilityCursorKey, "CursorType", Math.Clamp(settings.CursorType, 0, 6));
        BroadcastSettingChange("Accessibility");
    }

    public static TextCursorSettings GetTextCursorSettings()
    {
        return new TextCursorSettings(
            ReadCurrentUserIntString(DesktopKey, "CaretWidth", 1),
            ReadCurrentUserIntString(DesktopKey, "CursorBlinkRate", 530));
    }

    public static void SaveTextCursorSettings(TextCursorSettings settings)
    {
        WriteCurrentUserString(DesktopKey, "CaretWidth", Math.Clamp(settings.CaretWidth, 1, 20).ToString(CultureInfo.InvariantCulture));
        WriteCurrentUserString(DesktopKey, "CursorBlinkRate", Math.Clamp(settings.CursorBlinkRate, -1, 5000).ToString(CultureInfo.InvariantCulture));
        BroadcastSettingChange("Control Panel\\Desktop");
    }

    public static NarratorSettings GetNarratorSettings()
    {
        return new NarratorSettings(
            ReadCurrentUserDword(NarratorNoRoamKey, "NarratorShortcutKeyEnabled", 1) != 0,
            ReadCurrentUserDword(NarratorNoRoamKey, "WinEnterLaunchEnabled", 1) != 0);
    }

    public static void SaveNarratorSettings(NarratorSettings settings)
    {
        WriteCurrentUserDword(NarratorNoRoamKey, "NarratorShortcutKeyEnabled", settings.ShortcutKeyEnabled ? 1 : 0);
        WriteCurrentUserDword(NarratorNoRoamKey, "WinEnterLaunchEnabled", settings.WinEnterLaunchEnabled ? 1 : 0);
        BroadcastSettingChange("Narrator");
    }

    public static ClosedCaptioningSettings GetClosedCaptioningSettings()
    {
        return new ClosedCaptioningSettings(
            ReadCurrentUserDword(ClosedCaptioningKey, "CustomStyles", 0) != 0,
            ReadCurrentUserDword(ClosedCaptioningKey, "CaptionColor", 0),
            ReadCurrentUserDword(ClosedCaptioningKey, "CaptionSize", 100));
    }

    public static void SaveClosedCaptioningSettings(ClosedCaptioningSettings settings)
    {
        WriteCurrentUserDword(ClosedCaptioningKey, "CustomStyles", settings.CustomStyleEnabled ? 1 : 0);
        WriteCurrentUserDword(ClosedCaptioningKey, "CaptionColor", Math.Clamp(settings.CaptionColor, 0, 7));
        WriteCurrentUserDword(ClosedCaptioningKey, "CaptionSize", Math.Clamp(settings.CaptionSize, 50, 200));
        BroadcastSettingChange("ClosedCaptioning");
    }

    public static AutomaticFileDownloadsStatus GetAutomaticFileDownloadsStatus()
    {
        return new AutomaticFileDownloadsStatus(
            GetServiceState("CldFlt"),
            ReadServiceStartupType("CldFlt"),
            CountCurrentUserSubKeys(SyncRootManagerKey));
    }

    public static FindMyDeviceStatus GetFindMyDeviceStatus()
    {
        return new FindMyDeviceStatus(
            ReadLocalMachineDword(FindMyDeviceKey, "LocationSyncEnabled", 0) != 0,
            GetServiceState("lfsvc"),
            ReadServiceStartupType("lfsvc"));
    }

    public static void SetFindMyDeviceLocationSync(bool enabled)
    {
        WriteLocalMachineDword(FindMyDeviceKey, "LocationSyncEnabled", enabled ? 1 : 0);
        BroadcastSettingChange("FindMyDevice");
    }

    public static IReadOnlyList<FirewallProfileSettings> GetFirewallProfiles()
    {
        return
        [
            new("域配置文件", "DomainProfile", ReadFirewallProfileEnabled("DomainProfile")),
            new("专用配置文件", "StandardProfile", ReadFirewallProfileEnabled("StandardProfile")),
            new("公用配置文件", "PublicProfile", ReadFirewallProfileEnabled("PublicProfile"))
        ];
    }

    public static void SetFirewallProfileEnabled(string keyName, bool enabled)
    {
        WriteLocalMachineDword($@"{FirewallPolicyKey}\{keyName}", "EnableFirewall", enabled ? 1 : 0);
        BroadcastSettingChange("FirewallPolicy");
    }

    public static string AddFirewallPortRule(string ruleName, string port, string protocol, bool allow)
    {
        return AddFirewallPortRuleAdvanced(ruleName, port, protocol, "Inbound", allow);
    }

    public static string AddFirewallPortRuleAdvanced(string ruleName, string port, string protocol, string direction, bool allow)
    {
        var name = RequireNonEmpty(ruleName, "规则名称");
        var portNumber = RequirePortNumber(port);
        var normalizedProtocol = NormalizeFirewallProtocol(protocol);
        var normalizedDirection = ToNetshFirewallDirection(NormalizeFirewallDirection(direction, allowAny: false));

        return RunProcessCapture(
            "netsh.exe",
            "advfirewall",
            "firewall",
            "add",
            "rule",
            $"name={name}",
            $"dir={normalizedDirection}",
            $"action={(allow ? "allow" : "block")}",
            $"protocol={normalizedProtocol}",
            $"localport={portNumber}",
            "profile=any",
            "enable=yes").Trim();
    }

    public static string AddFirewallProgramRule(string ruleName, string programPath, string direction, bool allow)
    {
        var name = RequireNonEmpty(ruleName, "规则名称");
        var program = RequireExistingFile(programPath, "程序路径");
        var normalizedDirection = ToNetshFirewallDirection(NormalizeFirewallDirection(direction, allowAny: false));

        return RunProcessCapture(
            "netsh.exe",
            "advfirewall",
            "firewall",
            "add",
            "rule",
            $"name={name}",
            $"dir={normalizedDirection}",
            $"action={(allow ? "allow" : "block")}",
            $"program={program}",
            "profile=any",
            "enable=yes").Trim();
    }

    public static string DeleteFirewallRule(string ruleName)
    {
        var name = RequireNonEmpty(ruleName, "规则名称");
        return RunProcessCapture("netsh.exe", "advfirewall", "firewall", "delete", "rule", $"name={name}").Trim();
    }

    public static string ShowFirewallRule(string ruleName)
    {
        var name = RequireNonEmpty(ruleName, "规则名称");
        return RunProcessCapture("netsh.exe", "advfirewall", "firewall", "show", "rule", $"name={name}").Trim();
    }

    public static IReadOnlyList<FirewallRuleInfo> GetFirewallRules(string direction, string searchText, int limit)
    {
        var safeLimit = Math.Clamp(limit, 1, 300);
        var normalizedDirection = NormalizeFirewallDirection(direction, allowAny: true);
        var query = (searchText ?? string.Empty).Trim();
        var script = $@"
$rules = Get-NetFirewallRule -ErrorAction SilentlyContinue
if ('{normalizedDirection}' -ne 'Any') {{
  $rules = $rules | Where-Object {{ [string]$_.Direction -eq '{normalizedDirection}' }}
}}
if ('{EscapePowerShellSingleQuotedString(query)}' -ne '') {{
  $q = '{EscapePowerShellSingleQuotedString(query)}'
  $rules = $rules | Where-Object {{
    ([string]$_.Name).IndexOf($q, [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
    ([string]$_.DisplayName).IndexOf($q, [System.StringComparison]::OrdinalIgnoreCase) -ge 0 -or
    ([string]$_.DisplayGroup).IndexOf($q, [System.StringComparison]::OrdinalIgnoreCase) -ge 0
  }}
}}
$items = foreach ($rule in ($rules | Sort-Object Direction,DisplayGroup,DisplayName | Select-Object -First {safeLimit})) {{
  $port = $null
  $address = $null
  $application = $null
  try {{ $port = $rule | Get-NetFirewallPortFilter -ErrorAction Stop }} catch {{ }}
  try {{ $address = $rule | Get-NetFirewallAddressFilter -ErrorAction Stop }} catch {{ }}
  try {{ $application = $rule | Get-NetFirewallApplicationFilter -ErrorAction Stop }} catch {{ }}
  $protocol = ''
  $localPort = ''
  $remoteAddress = ''
  $program = ''
  if ($port) {{
    $protocol = [string]$port.Protocol
    $localPort = [string]$port.LocalPort
  }}
  if ($address) {{
    $remoteAddress = [string]$address.RemoteAddress
  }}
  if ($application) {{
    $program = [string]$application.Program
  }}
  [pscustomobject]@{{
    Name = [string]$rule.Name
    DisplayName = [string]$rule.DisplayName
    Direction = [string]$rule.Direction
    Action = [string]$rule.Action
    Enabled = [string]$rule.Enabled
    Profile = [string]$rule.Profile
    DisplayGroup = [string]$rule.DisplayGroup
    Protocol = $protocol
    LocalPort = $localPort
    RemoteAddress = $remoteAddress
    Program = $program
    Description = [string]$rule.Description
  }}
}}
ConvertTo-Json -InputObject @($items) -Depth 4";
        var output = RunPowerShellCapture(script).Trim();
        return ParseFirewallRules(output);
    }

    public static string SetFirewallRuleEnabled(string ruleName, bool enabled)
    {
        var name = RequireNonEmpty(ruleName, "规则名称");
        var value = enabled ? "True" : "False";
        var script = $@"
$rules = Get-NetFirewallRule -Name '{EscapePowerShellSingleQuotedString(name)}' -ErrorAction SilentlyContinue
if (-not $rules) {{
  $rules = Get-NetFirewallRule -DisplayName '{EscapePowerShellSingleQuotedString(name)}' -ErrorAction SilentlyContinue
}}
if ($rules) {{
  $rules | Set-NetFirewallRule -Enabled {value}
  'Firewall rule enabled state set to {value}.'
}} else {{
  'No matching firewall rule found.'
}}";
        return RunPowerShellCapture(script).Trim();
    }

    public static string GetEventLogInfo(string logName)
    {
        var name = NormalizeEventLogName(logName);
        return RunProcessCapture("wevtutil.exe", "gli", name).Trim();
    }

    public static string GetRecentEventLogEntries(string logName, int count)
    {
        var name = NormalizeEventLogName(logName);
        var safeCount = Math.Clamp(count, 1, 100);
        return RunProcessCapture("wevtutil.exe", "qe", name, $"/c:{safeCount}", "/f:text", "/rd:true").Trim();
    }

    public static string ClearEventLog(string logName)
    {
        var name = NormalizeEventLogName(logName);
        return RunProcessCapture("wevtutil.exe", "cl", name).Trim();
    }

    public static string GetBitLockerStatus(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("manage-bde.exe", "-status", normalizedVolume).Trim();
    }

    public static string SuspendBitLockerProtection(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("manage-bde.exe", "-protectors", "-disable", normalizedVolume, "-RebootCount", "1").Trim();
    }

    public static string ResumeBitLockerProtection(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("manage-bde.exe", "-protectors", "-enable", normalizedVolume).Trim();
    }

    public static IReadOnlyList<VolumeInfo> GetVolumes()
    {
        const string script = @"
$volumes = Get-Volume -ErrorAction SilentlyContinue |
  Where-Object { $_.DriveLetter } |
  Sort-Object DriveLetter |
  Select-Object DriveLetter, FileSystemLabel, FileSystem, DriveType, HealthStatus, OperationalStatus, SizeRemaining, Size
ConvertTo-Json -InputObject @($volumes) -Depth 3";
        var output = RunPowerShellCapture(script).Trim();
        return ParseVolumes(output);
    }

    public static string SetVolumeLabel(string volume, string label)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        var driveLetter = normalizedVolume[0].ToString();
        var safeLabel = (label ?? string.Empty).Trim();
        return RunPowerShellCapture($"Set-Volume -DriveLetter '{driveLetter}' -NewFileSystemLabel '{EscapePowerShellSingleQuotedString(safeLabel)}'").Trim();
    }

    public static string CheckVolume(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("chkdsk.exe", normalizedVolume, "/scan").Trim();
    }

    public static string AnalyzeVolume(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("defrag.exe", normalizedVolume, "/A", "/U", "/V").Trim();
    }

    public static string OptimizeVolume(string volume)
    {
        var normalizedVolume = NormalizeVolumeName(volume);
        return RunProcessCapture("defrag.exe", normalizedVolume, "/O", "/U", "/V").Trim();
    }

    public static IReadOnlyList<ServiceSnapshot> GetImportantServerServices()
    {
        var serviceNames = new[]
        {
            "WinRM",
            "RemoteRegistry",
            "TermService",
            "wuauserv",
            "BITS",
            "W32Time",
            "MpsSvc",
            "EventLog",
            "LanmanServer",
            "LanmanWorkstation",
            "Spooler"
        };

        return serviceNames
            .Select(GetServiceSnapshot)
            .Where(service => !string.IsNullOrWhiteSpace(service.DisplayName))
            .ToList();
    }

    public static IReadOnlyList<ServiceSnapshot> GetServiceSnapshots(params string[] serviceNames)
    {
        return serviceNames
            .Select(GetServiceSnapshot)
            .ToList();
    }

    public static void SetServiceStartupType(string serviceName, int startValue)
    {
        if (!ServiceExists(serviceName))
        {
            throw new InvalidOperationException($"服务 {serviceName} 不存在。");
        }

        WriteLocalMachineDword($@"{ServicesKey}\{serviceName}", "Start", Math.Clamp(startValue, 2, 4));
        BroadcastSettingChange($@"System\CurrentControlSet\Services\{serviceName}");
    }

    public static string StartService(string serviceName)
    {
        return RunServiceCommand("start", serviceName);
    }

    public static string StopService(string serviceName)
    {
        return RunServiceCommand("stop", serviceName);
    }

    public static IReadOnlyList<ServerFeatureInfo> GetServerFeatures()
    {
        var output = RunProcessCapture("dism.exe", "/Online", "/Get-Features", "/Format:Table");
        var features = new List<ServerFeatureInfo>();

        foreach (var rawLine in output.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries))
        {
            var line = rawLine.Trim();
            if (!line.Contains('|') || line.StartsWith("---", StringComparison.Ordinal) || line.StartsWith("Feature", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var parts = line.Split('|', 2, StringSplitOptions.TrimEntries);
            if (parts.Length == 2 && !string.IsNullOrWhiteSpace(parts[0]))
            {
                features.Add(new ServerFeatureInfo(parts[0], parts[1]));
            }
        }

        return features
            .OrderBy(feature => feature.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string EnableWindowsFeature(string featureName)
    {
        if (string.IsNullOrWhiteSpace(featureName))
        {
            throw new InvalidOperationException("功能名称不能为空。");
        }

        return RunProcessCapture("dism.exe", "/Online", "/Enable-Feature", $"/FeatureName:{featureName}", "/NoRestart").Trim();
    }

    public static string DisableWindowsFeature(string featureName)
    {
        if (string.IsNullOrWhiteSpace(featureName))
        {
            throw new InvalidOperationException("功能名称不能为空。");
        }

        return RunProcessCapture("dism.exe", "/Online", "/Disable-Feature", $"/FeatureName:{featureName}", "/NoRestart").Trim();
    }

    public static RemoteManagementSettings GetRemoteManagementSettings()
    {
        var remoteDesktop = GetRemoteDesktopSettings();

        return new RemoteManagementSettings(
            ReadServiceStartupValue("WinRM") != 4,
            GetServiceState("WinRM"),
            ReadServiceStartupValue("RemoteRegistry") != 4,
            GetServiceState("RemoteRegistry"),
            remoteDesktop.RemoteDesktopEnabled,
            remoteDesktop.NetworkLevelAuthenticationEnabled);
    }

    public static void SaveRemoteManagementSettings(RemoteManagementSettings settings)
    {
        WriteLocalMachineDword($@"{ServicesKey}\WinRM", "Start", settings.WinRmEnabled ? 2 : 4);
        WriteLocalMachineDword($@"{ServicesKey}\RemoteRegistry", "Start", settings.RemoteRegistryEnabled ? 3 : 4);
        SaveRemoteDesktopSettings(new RemoteDesktopSettings(
            settings.RemoteDesktopEnabled,
            settings.NetworkLevelAuthenticationEnabled,
            Environment.MachineName));
    }

    public static SystemPropertiesInfo GetSystemProperties()
    {
        const string script = @"
$computer = Get-CimInstance Win32_ComputerSystem -ErrorAction SilentlyContinue |
  Select-Object -First 1 Name,DNSHostName,Domain,Workgroup,PartOfDomain,DomainRole,Manufacturer,Model,SystemType
ConvertTo-Json -InputObject $computer -Depth 3";
        var output = RunPowerShellCapture(script).Trim();
        var properties = ParseSystemProperties(output);
        return properties with
        {
            RemoteAssistanceEnabled = ReadLocalMachineDword(RemoteAssistanceKey, "fAllowToGetHelp", 0) != 0
        };
    }

    public static string RenameComputer(string newName)
    {
        var safeName = RequireNetBiosName(newName, "计算机名");
        return RunPowerShellCapture($"Rename-Computer -NewName '{EscapePowerShellSingleQuotedString(safeName)}' -Force").Trim();
    }

    public static string SetComputerWorkgroup(string workgroupName)
    {
        var safeName = RequireNetBiosName(workgroupName, "工作组名");
        return RunPowerShellCapture($"Add-Computer -WorkGroupName '{EscapePowerShellSingleQuotedString(safeName)}' -Force").Trim();
    }

    public static void SetRemoteAssistanceEnabled(bool enabled)
    {
        WriteLocalMachineDword(RemoteAssistanceKey, "fAllowToGetHelp", enabled ? 1 : 0);
        BroadcastSettingChange("Remote Assistance");
    }

    public static IReadOnlyList<SmbShareInfo> GetSmbShares()
    {
        const string script = @"
$shares = Get-SmbShare -ErrorAction SilentlyContinue |
  Sort-Object Special,Name |
  Select-Object Name,Path,Description,CurrentUsers,ShareState,FolderEnumerationMode,CachingMode,Special
ConvertTo-Json -InputObject @($shares) -Depth 3";
        var output = RunPowerShellCapture(script).Trim();
        return ParseSmbShares(output);
    }

    public static string CreateSmbShare(string name, string path, string description, string accessType, string accountName)
    {
        var safeName = RequireSmbShareName(name);
        var safePath = RequireExistingDirectory(path);
        var safeDescription = description?.Trim() ?? string.Empty;
        var safeAccessType = NormalizeSmbAccessType(accessType);
        var safeAccount = string.IsNullOrWhiteSpace(accountName) ? "Everyone" : accountName.Trim();

        var accessParameter = safeAccessType switch
        {
            "Read" => "ReadAccess",
            "Change" => "ChangeAccess",
            "Full" => "FullAccess",
            _ => "ChangeAccess"
        };

        var script = $"New-SmbShare -Name '{EscapePowerShellSingleQuotedString(safeName)}' -Path '{EscapePowerShellSingleQuotedString(safePath)}' -Description '{EscapePowerShellSingleQuotedString(safeDescription)}' -{accessParameter} '{EscapePowerShellSingleQuotedString(safeAccount)}'";
        return RunPowerShellCapture(script).Trim();
    }

    public static string RemoveSmbShare(string name)
    {
        var safeName = RequireSmbShareName(name);
        return RunPowerShellCapture($"Remove-SmbShare -Name '{EscapePowerShellSingleQuotedString(safeName)}' -Force").Trim();
    }

    public static string GetSharingFirewallStatus()
    {
        const string script = @"
$groups = '@FirewallAPI.dll,-28502','@FirewallAPI.dll,-32752'
$rules = Get-NetFirewallRule -ErrorAction SilentlyContinue | Where-Object { $groups -contains $_.Group -or $_.DisplayGroup -in 'File and Printer Sharing','Network Discovery' }
$rules |
  Group-Object DisplayGroup,Enabled |
  Sort-Object Name |
  ForEach-Object { '{0}: {1}' -f $_.Name,$_.Count }";
        var output = RunPowerShellCapture(script).Trim();
        return string.IsNullOrWhiteSpace(output) ? "没有读取到文件共享或网络发现防火墙规则。" : output;
    }

    public static string SetFileAndPrinterSharingFirewallRules(bool enabled)
    {
        return SetFirewallRuleGroup("@FirewallAPI.dll,-28502", "File and Printer Sharing", enabled);
    }

    public static string SetNetworkDiscoveryFirewallRules(bool enabled)
    {
        return SetFirewallRuleGroup("@FirewallAPI.dll,-32752", "Network Discovery", enabled);
    }

    public static WindowsUpdateServerSettings GetWindowsUpdateServerSettings()
    {
        var noAutoUpdate = ReadLocalMachineDword(WindowsUpdatePolicyKey, "NoAutoUpdate", 0) != 0;
        var mode = ReadLocalMachineDword(WindowsUpdatePolicyKey, "AUOptions", 3);

        return new WindowsUpdateServerSettings(
            !noAutoUpdate,
            mode,
            GetServiceState("wuauserv"),
            ReadServiceStartupType("wuauserv"),
            GetServiceState("BITS"),
            ReadServiceStartupType("BITS"),
            LocalMachineKeyExists(WindowsUpdateRebootRequiredKey));
    }

    public static void SaveWindowsUpdateServerSettings(WindowsUpdateServerSettings settings)
    {
        WriteLocalMachineDword(WindowsUpdatePolicyKey, "NoAutoUpdate", settings.AutomaticUpdatesEnabled ? 0 : 1);
        WriteLocalMachineDword(WindowsUpdatePolicyKey, "AUOptions", Math.Clamp(settings.AutoUpdateMode, 2, 5));
        BroadcastSettingChange("WindowsUpdate");
    }

    public static string ScanWindowsUpdates()
    {
        const string script = @"
$session = New-Object -ComObject Microsoft.Update.Session
$searcher = $session.CreateUpdateSearcher()
$result = $searcher.Search('IsInstalled=0 and IsHidden=0')
if ($result.Updates.Count -eq 0) {
  '没有找到可安装更新。'
} else {
  for ($i = 0; $i -lt $result.Updates.Count; $i++) {
    $update = $result.Updates.Item($i)
    $severity = if ([string]::IsNullOrWhiteSpace($update.MsrcSeverity)) { '普通' } else { $update.MsrcSeverity }
    '{0}. {1} [{2}]' -f ($i + 1), $update.Title, $severity
  }
}";
        return RunPowerShellCapture(script).Trim();
    }

    public static string DownloadWindowsUpdates()
    {
        const string script = @"
$session = New-Object -ComObject Microsoft.Update.Session
$searcher = $session.CreateUpdateSearcher()
$search = $searcher.Search('IsInstalled=0 and IsHidden=0')
$updates = New-Object -ComObject Microsoft.Update.UpdateColl
foreach ($update in $search.Updates) {
  if (-not $update.EulaAccepted) { $update.AcceptEula() }
  [void]$updates.Add($update)
}
if ($updates.Count -eq 0) {
  '没有需要下载的更新。'
} else {
  $downloader = $session.CreateUpdateDownloader()
  $downloader.Updates = $updates
  $result = $downloader.Download()
  '下载结果代码：{0}' -f $result.ResultCode
}";
        return RunPowerShellCapture(script).Trim();
    }

    public static string InstallDownloadedWindowsUpdates()
    {
        const string script = @"
$session = New-Object -ComObject Microsoft.Update.Session
$searcher = $session.CreateUpdateSearcher()
$search = $searcher.Search('IsInstalled=0 and IsHidden=0')
$updates = New-Object -ComObject Microsoft.Update.UpdateColl
foreach ($update in $search.Updates) {
  if ($update.IsDownloaded) { [void]$updates.Add($update) }
}
if ($updates.Count -eq 0) {
  '没有已下载且等待安装的更新。请先下载更新。'
} else {
  $installer = $session.CreateUpdateInstaller()
  $installer.Updates = $updates
  $result = $installer.Install()
  '安装结果代码：{0}; 需要重启：{1}' -f $result.ResultCode, $result.RebootRequired
}";
        return RunPowerShellCapture(script).Trim();
    }

    public static string RefreshWindowsUpdateSettings()
    {
        var output = RunProcessCapture("UsoClient.exe", "RefreshSettings").Trim();
        return string.IsNullOrWhiteSpace(output) ? "Windows Update 设置刷新命令已发送。" : output;
    }

    public static void SetWallpaper(string path, WallpaperLayout layout)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            throw new FileNotFoundException("找不到要设置为桌面背景的图片。", path);
        }

        SetWallpaperLayout(layout);
        ThrowIfFalse(
            SystemParametersInfo(SpiSetDesktopWallpaper, 0, path, SpifUpdateIniFile | SpifSendChange),
            "无法设置桌面背景。");
    }

    public static void SetWallpaperLayout(WallpaperLayout layout)
    {
        var (style, tile) = layout switch
        {
            WallpaperLayout.Fit => ("6", "0"),
            WallpaperLayout.Stretch => ("2", "0"),
            WallpaperLayout.Tile => ("0", "1"),
            WallpaperLayout.Center => ("0", "0"),
            WallpaperLayout.Span => ("22", "0"),
            _ => ("10", "0")
        };

        WriteCurrentUserString(DesktopKey, "WallpaperStyle", style);
        WriteCurrentUserString(DesktopKey, "TileWallpaper", tile);
        BroadcastSettingChange("Control Panel\\Desktop");
    }

    public static IReadOnlyList<(string Label, string Value)> GetDeviceInfo()
    {
        return
        [
            ("设备名称", Environment.MachineName),
            ("处理器", ReadLocalMachineString(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", "未知")),
            ("已安装 RAM", FormatBytes(GetTotalPhysicalMemory())),
            ("系统类型", Environment.Is64BitOperatingSystem ? "64 位操作系统" : "32 位操作系统"),
            ("逻辑处理器", Environment.ProcessorCount.ToString())
        ];
    }

    public static IReadOnlyList<(string Label, string Value)> GetWindowsInfo()
    {
        const string key = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
        var build = ReadLocalMachineString(key, "CurrentBuildNumber", string.Empty);
        var ubr = ReadLocalMachineDword(key, "UBR", -1);
        var displayVersion = ReadLocalMachineString(key, "DisplayVersion", ReadLocalMachineString(key, "ReleaseId", "未知"));

        return
        [
            ("版本", ReadLocalMachineString(key, "ProductName", "Windows")),
            ("版本号", displayVersion),
            ("安装类型", ReadLocalMachineString(key, "InstallationType", "未知")),
            ("OS 内部版本", ubr >= 0 ? $"{build}.{ubr}" : build),
            ("版本 ID", ReadLocalMachineString(key, "EditionID", "未知")),
            ("产品 ID", ReadLocalMachineString(key, "ProductId", "未知"))
        ];
    }

    private static void WriteThemeDword(string key, string valueName, bool value)
    {
        WriteCurrentUserDword(key, valueName, value ? 1 : 0);
        BroadcastSettingChange("ImmersiveColorSet");
    }

    private static int ReadCurrentUserDword(string subKey, string valueName, int defaultValue)
    {
        using var key = Registry.CurrentUser.OpenSubKey(subKey);
        return ReadDword(key, valueName, defaultValue);
    }

    private static int ReadLocalMachineDword(string subKey, string valueName, int defaultValue)
    {
        using var key = Registry.LocalMachine.OpenSubKey(subKey);
        return ReadDword(key, valueName, defaultValue);
    }

    private static int ReadDword(RegistryKey? key, string valueName, int defaultValue)
    {
        var value = key?.GetValue(valueName);
        return value is null ? defaultValue : Convert.ToInt32(value);
    }

    private static string ReadCurrentUserString(string subKey, string valueName, string defaultValue)
    {
        using var key = Registry.CurrentUser.OpenSubKey(subKey);
        return key?.GetValue(valueName)?.ToString() ?? defaultValue;
    }

    private static int ReadCurrentUserIntString(string subKey, string valueName, int defaultValue)
    {
        var value = ReadCurrentUserString(subKey, valueName, defaultValue.ToString(CultureInfo.InvariantCulture));
        return int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : defaultValue;
    }

    private static int CountCurrentUserSubKeys(string subKey)
    {
        using var key = Registry.CurrentUser.OpenSubKey(subKey);
        return key?.SubKeyCount ?? 0;
    }

    private static bool LocalMachineKeyExists(string subKey)
    {
        using var key = Registry.LocalMachine.OpenSubKey(subKey);
        return key is not null;
    }

    private static string ReadLocalMachineString(string subKey, string valueName, string defaultValue)
    {
        using var key = Registry.LocalMachine.OpenSubKey(subKey);
        return key?.GetValue(valueName)?.ToString() ?? defaultValue;
    }

    private static void WriteCurrentUserDword(string subKey, string valueName, int value)
    {
        using var key = Registry.CurrentUser.CreateSubKey(subKey);
        key?.SetValue(valueName, value, RegistryValueKind.DWord);
    }

    private static void WriteCurrentUserString(string subKey, string valueName, string value)
    {
        using var key = Registry.CurrentUser.CreateSubKey(subKey);
        key?.SetValue(valueName, value, RegistryValueKind.String);
    }

    private static void WriteLocalMachineDword(string subKey, string valueName, int value)
    {
        using var key = Registry.LocalMachine.CreateSubKey(subKey);
        key?.SetValue(valueName, value, RegistryValueKind.DWord);
    }

    private static void DeleteCurrentUserValue(string subKey, string valueName)
    {
        using var key = Registry.CurrentUser.OpenSubKey(subKey, writable: true);
        key?.DeleteValue(valueName, throwOnMissingValue: false);
    }

    private static void AddStartupApps(
        RegistryKey root,
        string runSubKey,
        string approvalSubKey,
        bool canModify,
        string source,
        ICollection<StartupApp> apps)
    {
        using var runKey = root.OpenSubKey(runSubKey);
        if (runKey is null)
        {
            return;
        }

        foreach (var name in runKey.GetValueNames().Where(name => !string.IsNullOrWhiteSpace(name)))
        {
            var command = runKey.GetValue(name)?.ToString();
            if (string.IsNullOrWhiteSpace(command))
            {
                continue;
            }

            apps.Add(new StartupApp(
                name,
                command,
                ReadStartupApprovedState(root, approvalSubKey, name, true),
                canModify,
                source));
        }
    }

    private static void AddInstalledApps(
        RegistryKey root,
        string uninstallSubKey,
        string source,
        ICollection<InstalledAppInfo> apps)
    {
        using var uninstallKey = root.OpenSubKey(uninstallSubKey);
        if (uninstallKey is null)
        {
            return;
        }

        foreach (var subKeyName in uninstallKey.GetSubKeyNames())
        {
            using var appKey = uninstallKey.OpenSubKey(subKeyName);
            var name = appKey?.GetValue("DisplayName")?.ToString();
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            var systemComponent = ReadDword(appKey, "SystemComponent", 0) != 0;
            var parentKeyName = appKey?.GetValue("ParentKeyName")?.ToString();
            if (systemComponent || !string.IsNullOrWhiteSpace(parentKeyName))
            {
                continue;
            }

            apps.Add(new InstalledAppInfo(
                name,
                appKey?.GetValue("Publisher")?.ToString() ?? string.Empty,
                appKey?.GetValue("DisplayVersion")?.ToString() ?? string.Empty,
                FormatInstallDate(appKey?.GetValue("InstallDate")?.ToString()),
                FormatEstimatedSize(appKey?.GetValue("EstimatedSize")),
                source,
                appKey?.GetValue("UninstallString")?.ToString() ?? string.Empty,
                appKey?.GetValue("QuietUninstallString")?.ToString() ?? string.Empty));
        }
    }

    private static void AddRasPhoneBookEntries(string path, ICollection<RasPhoneBookEntry> entries)
    {
        string? currentName = null;
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        void Flush()
        {
            if (string.IsNullOrWhiteSpace(currentName))
            {
                return;
            }

            entries.Add(new RasPhoneBookEntry(
                currentName,
                path,
                values.TryGetValue("Device", out var device) ? device : string.Empty,
                values.TryGetValue("PhoneNumber", out var phoneNumber) ? phoneNumber : string.Empty));
        }

        foreach (var rawLine in File.ReadLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith(";", StringComparison.Ordinal))
            {
                continue;
            }

            if (line.StartsWith("[", StringComparison.Ordinal) && line.EndsWith("]", StringComparison.Ordinal))
            {
                Flush();
                currentName = line[1..^1];
                values.Clear();
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            values[line[..separatorIndex].Trim()] = line[(separatorIndex + 1)..].Trim();
        }

        Flush();
    }

    private static DefaultAppAssociation ReadUrlAssociation(string scheme)
    {
        using var userChoice = Registry.CurrentUser.OpenSubKey($@"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\{scheme}\UserChoice");
        return new DefaultAppAssociation(
            scheme,
            userChoice?.GetValue("ProgId")?.ToString() ?? "未设置",
            userChoice?.GetValue("Hash") is null ? "未受 UserChoice 保护或未设置" : "UserChoice 受哈希保护");
    }

    private static DefaultAppAssociation ReadFileAssociation(string extension)
    {
        using var userChoice = Registry.CurrentUser.OpenSubKey($@"{FileExtsKey}\{extension}\UserChoice");
        return new DefaultAppAssociation(
            extension,
            userChoice?.GetValue("ProgId")?.ToString() ?? "未设置",
            userChoice?.GetValue("Application")?.ToString() ?? (userChoice?.GetValue("Hash") is null ? "未设置" : "UserChoice 受哈希保护"));
    }

    private static IReadOnlyList<string> ParseNetUserOutput(string output)
    {
        var names = new List<string>();
        var inTable = false;

        foreach (var rawLine in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.Contains("---", StringComparison.Ordinal))
            {
                inTable = true;
                continue;
            }

            if (!inTable)
            {
                continue;
            }

            if (line.Contains("command", StringComparison.OrdinalIgnoreCase)
                || line.Contains("命令", StringComparison.CurrentCultureIgnoreCase))
            {
                break;
            }

            names.AddRange(line
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(name => !string.IsNullOrWhiteSpace(name)));
        }

        return names;
    }

    private static string SetLocalUserActive(string userName, bool active)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidOperationException("用户名不能为空。");
        }

        return RunProcessCapture("net.exe", "user", userName.Trim(), active ? "/active:yes" : "/active:no").Trim();
    }

    private static string SetLocalUserAdministratorMembership(string userName, bool add)
    {
        if (string.IsNullOrWhiteSpace(userName))
        {
            throw new InvalidOperationException("用户名不能为空。");
        }

        var escapedName = userName.Trim().Replace("'", "''", StringComparison.Ordinal);
        var command = add
            ? $"$group = Get-LocalGroup -SID 'S-1-5-32-544'; Add-LocalGroupMember -Group $group -Member '{escapedName}'"
            : $"$group = Get-LocalGroup -SID 'S-1-5-32-544'; Remove-LocalGroupMember -Group $group -Member '{escapedName}' -Confirm:$false";

        return RunProcessCapture("powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", command).Trim();
    }

    private static string FormatInstallDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 8)
        {
            return string.Empty;
        }

        return DateTime.TryParseExact(
            value,
            "yyyyMMdd",
            null,
            System.Globalization.DateTimeStyles.None,
            out var date)
            ? date.ToString("yyyy-MM-dd")
            : string.Empty;
    }

    private static string FormatEstimatedSize(object? value)
    {
        if (value is null)
        {
            return string.Empty;
        }

        var kilobytes = Convert.ToInt64(value);
        return kilobytes <= 0 ? string.Empty : FormatBytes((ulong)kilobytes * 1024);
    }

    private static (bool Exists, ulong Bytes, int Files, int Directories, int Errors) MeasureDirectory(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
        {
            return (false, 0, 0, 0, 0);
        }

        ulong bytes = 0;
        var files = 0;
        var directories = 0;
        var errors = 0;
        var pending = new Stack<string>();
        pending.Push(path);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            IEnumerable<string> childFiles;
            IEnumerable<string> childDirectories;

            try
            {
                childFiles = Directory.EnumerateFiles(current).ToList();
                childDirectories = Directory.EnumerateDirectories(current).ToList();
            }
            catch
            {
                errors++;
                continue;
            }

            foreach (var file in childFiles)
            {
                try
                {
                    bytes += (ulong)new FileInfo(file).Length;
                    files++;
                }
                catch
                {
                    errors++;
                }
            }

            foreach (var directory in childDirectories)
            {
                if (IsReparsePoint(directory))
                {
                    continue;
                }

                directories++;
                pending.Push(directory);
            }
        }

        return (true, bytes, files, directories, errors);
    }

    private static string CleanKnownDirectoryContents(string path, bool olderThanOneDay)
    {
        var fullPath = Path.GetFullPath(path);
        var root = Path.GetPathRoot(fullPath);
        if (string.IsNullOrWhiteSpace(root) || string.Equals(fullPath.TrimEnd('\\'), root.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("拒绝清理磁盘根目录。");
        }

        if (!Directory.Exists(fullPath))
        {
            return "清理目标不存在。";
        }

        var cutoff = olderThanOneDay ? DateTime.Now.AddDays(-1) : DateTime.Now.AddMinutes(1);
        var deletedFiles = 0;
        var deletedDirectories = 0;
        var errors = 0;

        IReadOnlyList<string> files;
        IReadOnlyList<string> directories;
        try
        {
            files = Directory.EnumerateFiles(fullPath).ToList();
            directories = Directory.EnumerateDirectories(fullPath).ToList();
        }
        catch
        {
            return "无法枚举清理目标，可能需要管理员权限。";
        }

        foreach (var file in files)
        {
            try
            {
                if (File.GetLastWriteTime(file) > cutoff)
                {
                    continue;
                }

                File.SetAttributes(file, FileAttributes.Normal);
                File.Delete(file);
                deletedFiles++;
            }
            catch
            {
                errors++;
            }
        }

        foreach (var directory in directories)
        {
            try
            {
                if (IsReparsePoint(directory) || Directory.GetLastWriteTime(directory) > cutoff)
                {
                    continue;
                }

                Directory.Delete(directory, recursive: true);
                deletedDirectories++;
            }
            catch
            {
                errors++;
            }
        }

        return $"已删除 {deletedFiles} 个文件、{deletedDirectories} 个文件夹；失败 {errors} 项。";
    }

    private static bool IsReparsePoint(string path)
    {
        try
        {
            return (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0;
        }
        catch
        {
            return true;
        }
    }

    private static string FormatNetworkSpeed(long bitsPerSecond)
    {
        if (bitsPerSecond <= 0)
        {
            return string.Empty;
        }

        var megabits = bitsPerSecond / 1_000_000d;
        return $"{megabits:0.##} Mbps";
    }

    private static string FormatMacAddress(PhysicalAddress address)
    {
        var bytes = address.GetAddressBytes();
        return bytes.Length == 0 ? string.Empty : string.Join("-", bytes.Select(value => value.ToString("X2")));
    }

    private static string FormatBatteryFlag(byte flag)
    {
        if (flag == 255)
        {
            return "未知";
        }

        var parts = new List<string>();
        if ((flag & 1) != 0)
        {
            parts.Add("高电量");
        }

        if ((flag & 2) != 0)
        {
            parts.Add("低电量");
        }

        if ((flag & 4) != 0)
        {
            parts.Add("严重低电量");
        }

        if ((flag & 8) != 0)
        {
            parts.Add("正在充电");
        }

        if ((flag & 128) != 0)
        {
            parts.Add("无系统电池");
        }

        return parts.Count == 0 ? "正常" : string.Join("，", parts);
    }

    private static string GetCapturesFolder()
    {
        const string capturesFolderId = "{EDC0FE71-98D8-4F4A-B920-C8DC133CB165}";
        var configured = ReadCurrentUserString(UserShellFoldersKey, capturesFolderId, string.Empty);
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return Environment.ExpandEnvironmentVariables(configured);
        }

        var videos = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
        return string.IsNullOrWhiteSpace(videos) ? string.Empty : Path.Combine(videos, "Captures");
    }

    private static string FormatServiceStartup(int startValue)
    {
        return startValue switch
        {
            2 => "自动",
            3 => "手动",
            4 => "已禁用",
            _ => "未知"
        };
    }

    private static string GetDefaultPrinterName()
    {
        var device = ReadCurrentUserString(WindowsCurrentVersionKey, "Device", string.Empty);
        if (string.IsNullOrWhiteSpace(device))
        {
            return string.Empty;
        }

        var comma = device.IndexOf(',');
        return comma >= 0 ? device[..comma] : device;
    }

    private static bool ReadFirewallProfileEnabled(string keyName)
    {
        return ReadLocalMachineDword($@"{FirewallPolicyKey}\{keyName}", "EnableFirewall", 1) != 0;
    }

    private static ServiceSnapshot GetServiceSnapshot(string serviceName)
    {
        var displayName = ReadLocalMachineString($@"{ServicesKey}\{serviceName}", "DisplayName", string.Empty);
        if (displayName.StartsWith("@", StringComparison.Ordinal))
        {
            displayName = serviceName;
        }

        return new ServiceSnapshot(
            serviceName,
            string.IsNullOrWhiteSpace(displayName) ? serviceName : displayName,
            ReadServiceStartupType(serviceName),
            GetServiceState(serviceName));
    }

    private static bool ServiceExists(string serviceName)
    {
        using var key = Registry.LocalMachine.OpenSubKey($@"{ServicesKey}\{serviceName}");
        return key is not null;
    }

    private static int ReadServiceStartupValue(string serviceName)
    {
        return ReadLocalMachineDword($@"{ServicesKey}\{serviceName}", "Start", 0);
    }

    private static string ReadServiceStartupType(string serviceName)
    {
        return FormatServiceStartup(ReadServiceStartupValue(serviceName));
    }

    private static string GetServiceState(string serviceName)
    {
        var output = RunProcessCapture("sc.exe", "query", serviceName);

        if (output.Contains("RUNNING", StringComparison.OrdinalIgnoreCase))
        {
            return "正在运行";
        }

        if (output.Contains("STOPPED", StringComparison.OrdinalIgnoreCase))
        {
            return "已停止";
        }

        if (output.Contains("PAUSED", StringComparison.OrdinalIgnoreCase))
        {
            return "已暂停";
        }

        return "未知";
    }

    private static string RunServiceCommand(string command, string serviceName)
    {
        if (!ServiceExists(serviceName))
        {
            throw new InvalidOperationException($"服务 {serviceName} 不存在。");
        }

        var output = RunProcessCapture("sc.exe", command, serviceName).Trim();
        if (string.IsNullOrWhiteSpace(output))
        {
            return "命令已发送，但没有返回输出。";
        }

        return output;
    }

    private static string RunCommandCapture(string command)
    {
        if (string.IsNullOrWhiteSpace(command))
        {
            return string.Empty;
        }

        return RunProcessCapture("cmd.exe", "/c", command);
    }

    private static string RunScheduledTaskCommand(string action, string taskPath, string taskName)
    {
        var safeName = RequireNonEmpty(taskName, "计划任务名称");
        var safePath = NormalizeScheduledTaskPath(taskPath, allowAll: false);
        var output = RunPowerShellCapture($"{action}-ScheduledTask -TaskPath '{EscapePowerShellSingleQuotedString(safePath)}' -TaskName '{EscapePowerShellSingleQuotedString(safeName)}'").Trim();
        return string.IsNullOrWhiteSpace(output)
            ? $"计划任务命令已发送：{action} {safePath}{safeName}。"
            : output;
    }

    private static string SetFirewallRuleGroup(string groupResource, string displayGroup, bool enabled)
    {
        var value = enabled ? "True" : "False";
        var script = $@"
$rules = Get-NetFirewallRule -ErrorAction SilentlyContinue | Where-Object {{ $_.Group -eq '{EscapePowerShellSingleQuotedString(groupResource)}' -or $_.DisplayGroup -eq '{EscapePowerShellSingleQuotedString(displayGroup)}' }}
if ($rules) {{
  $rules | Set-NetFirewallRule -Enabled {value}
  '{displayGroup} rules set to {value}.'
}} else {{
  'No matching firewall rules found for {displayGroup}.'
}}";
        return RunPowerShellCapture(script).Trim();
    }

    private static string RequireNonEmpty(string value, string label)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{label}不能为空。", nameof(value));
        }

        return value.Trim();
    }

    private static string NormalizeLogMessage(string message)
    {
        var normalized = string.IsNullOrWhiteSpace(message)
            ? "操作完成。"
            : message.ReplaceLineEndings(" ").Trim();

        return normalized.Length > 600 ? $"{normalized[..600]}..." : normalized;
    }

    private static string RequirePublishedDriverName(string value)
    {
        var name = RequireNonEmpty(value, "驱动包发布名称");
        var numberPart = name.StartsWith("oem", StringComparison.OrdinalIgnoreCase) && name.EndsWith(".inf", StringComparison.OrdinalIgnoreCase)
            ? name[3..^4]
            : string.Empty;
        if (!name.StartsWith("oem", StringComparison.OrdinalIgnoreCase)
            || !name.EndsWith(".inf", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(numberPart)
            || numberPart.Any(character => !char.IsDigit(character))
            || name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
        {
            throw new ArgumentException("这里只允许输入第三方驱动包发布名称，例如 oem42.inf。", nameof(value));
        }

        return name;
    }

    private static string FormatPnpVetoType(PnpVetoType vetoType)
    {
        return vetoType switch
        {
            PnpVetoType.Ok => "没有拒绝原因",
            PnpVetoType.LegacyDevice => "旧式设备不支持移除",
            PnpVetoType.PendingClose => "设备仍有待关闭句柄",
            PnpVetoType.WindowsApp => "Windows 应用正在使用设备",
            PnpVetoType.WindowsService => "Windows 服务正在使用设备",
            PnpVetoType.OutstandingOpen => "仍有程序打开该设备",
            PnpVetoType.Device => "设备本身拒绝移除",
            PnpVetoType.Driver => "驱动拒绝移除",
            PnpVetoType.IllegalDeviceRequest => "设备请求无效",
            PnpVetoType.InsufficientPower => "电源状态不足",
            PnpVetoType.NonDisableable => "设备不可禁用或不可移除",
            PnpVetoType.LegacyDriver => "旧式驱动拒绝移除",
            PnpVetoType.InsufficientRights => "权限不足",
            _ => vetoType.ToString()
        };
    }

    private static void AddNetAccountsIntegerArgument(ICollection<string> arguments, string value, string label, string option, int minimum, int maximum)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) || parsed < minimum || parsed > maximum)
        {
            throw new ArgumentException($"{label}必须是 {minimum} 到 {maximum} 之间的数字。", nameof(value));
        }

        arguments.Add($"{option}:{parsed}");
    }

    private static void AddEnvironmentVariables(ICollection<EnvironmentVariableInfo> output, string targetName, EnvironmentVariableTarget target)
    {
        try
        {
            var variables = Environment.GetEnvironmentVariables(target);
            foreach (System.Collections.DictionaryEntry entry in variables)
            {
                var name = entry.Key?.ToString() ?? string.Empty;
                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                output.Add(new EnvironmentVariableInfo(name, entry.Value?.ToString() ?? string.Empty, targetName));
            }
        }
        catch (Exception ex)
        {
            output.Add(new EnvironmentVariableInfo("无法读取环境变量", ex.Message, targetName));
        }
    }

    private static EnvironmentVariableTarget NormalizeEnvironmentVariableTarget(string targetName)
    {
        var normalized = string.IsNullOrWhiteSpace(targetName) ? "User" : targetName.Trim();
        return normalized switch
        {
            "User" or "用户" => EnvironmentVariableTarget.User,
            "Machine" or "系统" => EnvironmentVariableTarget.Machine,
            _ => throw new ArgumentException("环境变量目标只能是用户或系统。", nameof(targetName))
        };
    }

    private static string RequireEnvironmentVariableName(string name)
    {
        var safeName = RequireNonEmpty(name, "环境变量名称");
        if (safeName.Contains('='))
        {
            throw new ArgumentException("环境变量名称不能包含等号。", nameof(name));
        }

        return safeName;
    }

    private static string RequireNetBiosName(string value, string label)
    {
        var safeName = RequireNonEmpty(value, label).ToUpperInvariant();
        if (safeName.Length > 15)
        {
            throw new ArgumentException($"{label}不能超过 15 个字符。", nameof(value));
        }

        if (safeName.StartsWith("-", StringComparison.Ordinal) || safeName.EndsWith("-", StringComparison.Ordinal))
        {
            throw new ArgumentException($"{label}不能以连字符开头或结尾。", nameof(value));
        }

        if (safeName.All(char.IsDigit))
        {
            throw new ArgumentException($"{label}不能全部由数字组成。", nameof(value));
        }

        foreach (var character in safeName)
        {
            var valid = character >= 'A' && character <= 'Z'
                || character >= '0' && character <= '9'
                || character == '-';
            if (!valid)
            {
                throw new ArgumentException($"{label}只能包含英文字母、数字和连字符。", nameof(value));
            }
        }

        return safeName;
    }

    private static string RequireSmbShareName(string value)
    {
        var safeName = RequireNonEmpty(value, "共享名称");
        if (safeName.Length > 80)
        {
            throw new ArgumentException("共享名称不能超过 80 个字符。", nameof(value));
        }

        if (safeName.IndexOfAny(['\\', '/', ':', '*', '?', '"', '<', '>', '|']) >= 0)
        {
            throw new ArgumentException("共享名称不能包含 \\ / : * ? \" < > |。", nameof(value));
        }

        return safeName;
    }

    private static string RequireExistingDirectory(string value)
    {
        var path = RequireNonEmpty(value, "共享路径");
        if (!Directory.Exists(path))
        {
            throw new DirectoryNotFoundException($"共享路径不存在：{path}");
        }

        return path;
    }

    private static string RequireExistingFile(string value, string label)
    {
        var path = Environment.ExpandEnvironmentVariables(RequireNonEmpty(value, label));
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"{label}不存在：{path}", path);
        }

        return path;
    }

    private static string NormalizeSmbAccessType(string accessType)
    {
        var normalized = string.IsNullOrWhiteSpace(accessType) ? "Change" : accessType.Trim();
        return normalized switch
        {
            "Read" or "Change" or "Full" => normalized,
            _ => throw new ArgumentException("共享权限只能是 Read、Change 或 Full。", nameof(accessType))
        };
    }

    private static int RequirePortNumber(string value)
    {
        if (!int.TryParse(value?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var port) || port is < 1 or > 65535)
        {
            throw new ArgumentException("端口必须是 1 到 65535 之间的数字。", nameof(value));
        }

        return port;
    }

    private static string NormalizeFirewallProtocol(string protocol)
    {
        var normalized = string.IsNullOrWhiteSpace(protocol) ? "TCP" : protocol.Trim().ToUpperInvariant();
        if (normalized is not "TCP" and not "UDP")
        {
            throw new ArgumentException("协议只能是 TCP 或 UDP。", nameof(protocol));
        }

        return normalized;
    }

    private static string NormalizeFirewallDirection(string direction, bool allowAny)
    {
        var normalized = string.IsNullOrWhiteSpace(direction) ? (allowAny ? "Any" : "Inbound") : direction.Trim();
        return normalized switch
        {
            "Any" or "全部" when allowAny => "Any",
            "Inbound" or "In" or "in" or "入站" => "Inbound",
            "Outbound" or "Out" or "out" or "出站" => "Outbound",
            _ => throw new ArgumentException(allowAny ? "方向只能是全部、入站或出站。" : "方向只能是入站或出站。", nameof(direction))
        };
    }

    private static string ToNetshFirewallDirection(string direction)
    {
        return direction == "Outbound" ? "out" : "in";
    }

    private static string NormalizeEventLogName(string logName)
    {
        var normalized = string.IsNullOrWhiteSpace(logName) ? "System" : logName.Trim();
        return normalized switch
        {
            "System" or "Application" or "Security" or "Setup" or "ForwardedEvents" => normalized,
            _ => throw new ArgumentException("日志名称只能是 System、Application、Security、Setup 或 ForwardedEvents。", nameof(logName))
        };
    }

    private static string NormalizeVolumeName(string volume)
    {
        var normalized = string.IsNullOrWhiteSpace(volume) ? "C:" : volume.Trim();
        if (normalized.Length == 1 && char.IsLetter(normalized[0]))
        {
            normalized += ":";
        }

        if (normalized.Length != 2 || !char.IsLetter(normalized[0]) || normalized[1] != ':')
        {
            throw new ArgumentException("卷标必须类似 C:。", nameof(volume));
        }

        return normalized.ToUpperInvariant();
    }

    private static string RequireNetworkAdapterName(string adapterName)
    {
        if (string.IsNullOrWhiteSpace(adapterName))
        {
            throw new InvalidOperationException("网络适配器名称不能为空。");
        }

        return adapterName.Trim();
    }

    private static string RequireIpv4Address(string value, string label)
    {
        if (!IPAddress.TryParse(value?.Trim(), out var address) || address.AddressFamily != AddressFamily.InterNetwork)
        {
            throw new ArgumentException($"{label} 必须是有效的 IPv4 地址。", nameof(value));
        }

        return address.ToString();
    }

    private static string RequireIpv4Prefix(string value)
    {
        var parts = (value ?? string.Empty).Trim().Split('/', StringSplitOptions.TrimEntries);
        if (parts.Length != 2 ||
            !IPAddress.TryParse(parts[0], out var address) ||
            address.AddressFamily != AddressFamily.InterNetwork ||
            !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var prefixLength) ||
            prefixLength is < 0 or > 32)
        {
            throw new ArgumentException("目标前缀必须类似 192.168.1.0/24。", nameof(value));
        }

        return $"{address}/{prefixLength.ToString(CultureInfo.InvariantCulture)}";
    }

    private static int? RequireOptionalInteger(string value, string label, int minimum, int maximum)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (!int.TryParse(value.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) || parsed < minimum || parsed > maximum)
        {
            throw new ArgumentException($"{label}必须是 {minimum} 到 {maximum} 之间的数字。", nameof(value));
        }

        return parsed;
    }

    private static string NormalizeNetworkCategory(string category)
    {
        var normalized = string.IsNullOrWhiteSpace(category) ? "Private" : category.Trim();
        return normalized switch
        {
            "Public" or "Private" => normalized,
            _ => throw new ArgumentException("网络类别只能是 Public 或 Private。", nameof(category))
        };
    }

    private static string JoinCommandOutputs(params string[] outputs)
    {
        var joined = string.Join(Environment.NewLine, outputs.Where(output => !string.IsNullOrWhiteSpace(output)));
        return string.IsNullOrWhiteSpace(joined) ? "命令已发送，但没有返回输出。" : joined;
    }

    private static string SafeGetProcessName(Process process)
    {
        try
        {
            return process.ProcessName;
        }
        catch
        {
            return "未知进程";
        }
    }

    private static string SafeGetMainWindowTitle(Process process)
    {
        try
        {
            return process.MainWindowTitle;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static long SafeGetWorkingSet(Process process)
    {
        try
        {
            return process.WorkingSet64;
        }
        catch
        {
            return 0;
        }
    }

    private static string SafeGetProcessorTime(Process process)
    {
        try
        {
            return process.TotalProcessorTime.ToString(@"d\.hh\:mm\:ss", CultureInfo.InvariantCulture);
        }
        catch
        {
            return "未知";
        }
    }

    private static string SafeGetProcessPath(Process process)
    {
        try
        {
            return process.MainModule?.FileName ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static string NormalizePnpClassFilter(string? pnpClass)
    {
        if (string.IsNullOrWhiteSpace(pnpClass) || pnpClass.Equals("全部", StringComparison.OrdinalIgnoreCase))
        {
            return string.Empty;
        }

        return pnpClass.Trim();
    }

    private static string NormalizeScheduledTaskPath(string? taskPath, bool allowAll)
    {
        if (string.IsNullOrWhiteSpace(taskPath) || taskPath.Equals("全部", StringComparison.OrdinalIgnoreCase))
        {
            return allowAll ? string.Empty : "\\";
        }

        var path = taskPath.Trim().Replace('/', '\\');
        if (!path.StartsWith("\\", StringComparison.Ordinal))
        {
            path = "\\" + path;
        }

        if (!path.EndsWith("\\", StringComparison.Ordinal))
        {
            path += "\\";
        }

        return path;
    }

    private static IReadOnlyList<PnpDeviceInfo> ParsePnpDevices(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var devices = new List<PnpDeviceInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    devices.Add(ParsePnpDevice(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                devices.Add(ParsePnpDevice(document.RootElement));
            }

            return devices;
        }
        catch
        {
            return
            [
                new PnpDeviceInfo(
                    "无法读取 PnP 设备",
                    string.Empty,
                    "错误",
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    "未知")
            ];
        }
    }

    private static PnpDeviceInfo ParsePnpDevice(JsonElement element)
    {
        var instanceId = ReadJsonString(element, "InstanceId");
        var friendlyName = ReadJsonString(element, "FriendlyName");
        return new PnpDeviceInfo(
            string.IsNullOrWhiteSpace(friendlyName) ? instanceId : friendlyName,
            ReadJsonString(element, "Class"),
            ReadJsonString(element, "Status"),
            instanceId,
            ReadJsonString(element, "Present"));
    }

    private static IReadOnlyList<DriverPackageInfo> ParseDriverPackages(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var packages = new List<DriverPackageInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    packages.Add(ParseDriverPackage(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                packages.Add(ParseDriverPackage(document.RootElement));
            }

            return packages;
        }
        catch
        {
            return
            [
                new DriverPackageInfo(
                    "无法读取驱动包",
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty)
            ];
        }
    }

    private static DriverPackageInfo ParseDriverPackage(JsonElement element)
    {
        return new DriverPackageInfo(
            ReadJsonString(element, "PublishedName"),
            ReadJsonString(element, "OriginalFileName"),
            ReadJsonString(element, "ProviderName"),
            ReadJsonString(element, "ClassName"),
            ReadJsonString(element, "Version"),
            ReadJsonString(element, "Date"),
            ReadJsonString(element, "BootCritical"),
            ReadJsonString(element, "Inbox"));
    }

    private static IReadOnlyList<NetworkProfileInfo> ParseNetworkProfiles(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var profiles = new List<NetworkProfileInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    profiles.Add(ParseNetworkProfile(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                profiles.Add(ParseNetworkProfile(document.RootElement));
            }

            return profiles;
        }
        catch
        {
            return
            [
                new NetworkProfileInfo(
                    "无法读取网络配置文件",
                    string.Empty,
                    string.Empty,
                    "错误",
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    string.Empty)
            ];
        }
    }

    private static NetworkProfileInfo ParseNetworkProfile(JsonElement element)
    {
        return new NetworkProfileInfo(
            ReadJsonString(element, "Name"),
            ReadJsonString(element, "InterfaceAlias"),
            ReadJsonString(element, "InterfaceIndex"),
            ReadJsonString(element, "NetworkCategory"),
            ReadJsonString(element, "IPv4Connectivity"),
            ReadJsonString(element, "IPv6Connectivity"));
    }

    private static IReadOnlyList<Ipv4RouteInfo> ParseIpv4Routes(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var routes = new List<Ipv4RouteInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    routes.Add(ParseIpv4Route(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                routes.Add(ParseIpv4Route(document.RootElement));
            }

            return routes;
        }
        catch
        {
            return
            [
                new Ipv4RouteInfo(
                    "无法读取 IPv4 路由",
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    "错误",
                    output.Length > 600 ? $"{output[..600]}..." : output)
            ];
        }
    }

    private static Ipv4RouteInfo ParseIpv4Route(JsonElement element)
    {
        return new Ipv4RouteInfo(
            ReadJsonString(element, "DestinationPrefix"),
            ReadJsonString(element, "NextHop"),
            ReadJsonString(element, "InterfaceAlias"),
            ReadJsonString(element, "InterfaceIndex"),
            ReadJsonString(element, "RouteMetric"),
            ReadJsonString(element, "Protocol"),
            ReadJsonString(element, "PolicyStore"));
    }

    private static IReadOnlyList<FirewallRuleInfo> ParseFirewallRules(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var rules = new List<FirewallRuleInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    rules.Add(ParseFirewallRule(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                rules.Add(ParseFirewallRule(document.RootElement));
            }

            return rules;
        }
        catch
        {
            return
            [
                new FirewallRuleInfo(
                    "无法读取防火墙规则",
                    "无法读取防火墙规则",
                    string.Empty,
                    string.Empty,
                    "错误",
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    string.Empty,
                    output.Length > 600 ? $"{output[..600]}..." : output)
            ];
        }
    }

    private static FirewallRuleInfo ParseFirewallRule(JsonElement element)
    {
        return new FirewallRuleInfo(
            ReadJsonString(element, "Name"),
            ReadJsonString(element, "DisplayName"),
            ReadJsonString(element, "Direction"),
            ReadJsonString(element, "Action"),
            ReadJsonString(element, "Enabled"),
            ReadJsonString(element, "Profile"),
            ReadJsonString(element, "DisplayGroup"),
            ReadJsonString(element, "Protocol"),
            ReadJsonString(element, "LocalPort"),
            ReadJsonString(element, "RemoteAddress"),
            ReadJsonString(element, "Program"),
            ReadJsonString(element, "Description"));
    }

    private static SystemPropertiesInfo ParseSystemProperties(string output)
    {
        var fallbackName = Environment.MachineName;
        if (string.IsNullOrWhiteSpace(output))
        {
            return CreateFallbackSystemProperties(fallbackName);
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return CreateFallbackSystemProperties(fallbackName);
            }

            var name = ReadJsonString(document.RootElement, "Name");
            return new SystemPropertiesInfo(
                string.IsNullOrWhiteSpace(name) ? fallbackName : name,
                ReadJsonString(document.RootElement, "DNSHostName"),
                ReadJsonString(document.RootElement, "Domain"),
                ReadJsonString(document.RootElement, "Workgroup"),
                ReadJsonBool(document.RootElement, "PartOfDomain"),
                FormatDomainRole(ReadJsonString(document.RootElement, "DomainRole")),
                ReadJsonString(document.RootElement, "Manufacturer"),
                ReadJsonString(document.RootElement, "Model"),
                ReadJsonString(document.RootElement, "SystemType"),
                false);
        }
        catch
        {
            return CreateFallbackSystemProperties(fallbackName);
        }
    }

    private static SystemPropertiesInfo CreateFallbackSystemProperties(string computerName)
    {
        return new SystemPropertiesInfo(
            computerName,
            computerName,
            IPGlobalProperties.GetIPGlobalProperties().DomainName,
            string.Empty,
            false,
            "未知",
            string.Empty,
            string.Empty,
            string.Empty,
            false);
    }

    private static IReadOnlyList<SmbShareInfo> ParseSmbShares(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var shares = new List<SmbShareInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    shares.Add(ParseSmbShare(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                shares.Add(ParseSmbShare(document.RootElement));
            }

            return shares;
        }
        catch
        {
            return
            [
                new SmbShareInfo(
                    "无法读取 SMB 共享",
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    string.Empty,
                    string.Empty,
                    "错误",
                    string.Empty,
                    string.Empty,
                    false)
            ];
        }
    }

    private static SmbShareInfo ParseSmbShare(JsonElement element)
    {
        return new SmbShareInfo(
            ReadJsonString(element, "Name"),
            ReadJsonString(element, "Path"),
            ReadJsonString(element, "Description"),
            ReadJsonString(element, "CurrentUsers"),
            ReadJsonString(element, "ShareState"),
            ReadJsonString(element, "FolderEnumerationMode"),
            ReadJsonString(element, "CachingMode"),
            ReadJsonBool(element, "Special"));
    }

    private static string FormatDomainRole(string value)
    {
        if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var role))
        {
            return string.IsNullOrWhiteSpace(value) ? "未知" : value;
        }

        return role switch
        {
            0 => "独立工作站",
            1 => "成员工作站",
            2 => "独立服务器",
            3 => "成员服务器",
            4 => "备份域控制器",
            5 => "主域控制器",
            _ => role.ToString(CultureInfo.InvariantCulture)
        };
    }

    private static IReadOnlyList<ScheduledTaskInfo> ParseScheduledTasks(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var tasks = new List<ScheduledTaskInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    tasks.Add(ParseScheduledTask(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                tasks.Add(ParseScheduledTask(document.RootElement));
            }

            return tasks;
        }
        catch
        {
            return
            [
                new ScheduledTaskInfo(
                    "无法读取计划任务",
                    "\\",
                    "错误",
                    string.Empty,
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    string.Empty,
                    string.Empty,
                    string.Empty)
            ];
        }
    }

    private static ScheduledTaskInfo ParseScheduledTask(JsonElement element)
    {
        return new ScheduledTaskInfo(
            ReadJsonString(element, "TaskName"),
            ReadJsonString(element, "TaskPath"),
            ReadJsonString(element, "State"),
            ReadJsonString(element, "Author"),
            ReadJsonString(element, "Description"),
            ReadJsonString(element, "LastRunTime"),
            ReadJsonString(element, "LastTaskResult"),
            ReadJsonString(element, "NextRunTime"));
    }

    private static IReadOnlyList<VolumeInfo> ParseVolumes(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(output);
            var volumes = new List<VolumeInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var element in document.RootElement.EnumerateArray())
                {
                    volumes.Add(ParseVolume(element));
                }
            }
            else if (document.RootElement.ValueKind == JsonValueKind.Object)
            {
                volumes.Add(ParseVolume(document.RootElement));
            }

            return volumes;
        }
        catch
        {
            return
            [
                new VolumeInfo(
                    "?",
                    "无法读取卷",
                    string.Empty,
                    string.Empty,
                    "错误",
                    output.Length > 600 ? $"{output[..600]}..." : output,
                    string.Empty,
                    string.Empty)
            ];
        }
    }

    private static VolumeInfo ParseVolume(JsonElement element)
    {
        var driveLetter = ReadJsonString(element, "DriveLetter");
        var freeBytes = ReadJsonUInt64(element, "SizeRemaining");
        var totalBytes = ReadJsonUInt64(element, "Size");
        return new VolumeInfo(
            string.IsNullOrWhiteSpace(driveLetter) ? "?" : $"{driveLetter}:",
            ReadJsonString(element, "FileSystemLabel"),
            ReadJsonString(element, "FileSystem"),
            ReadJsonString(element, "DriveType"),
            ReadJsonString(element, "HealthStatus"),
            ReadJsonString(element, "OperationalStatus"),
            freeBytes == 0 ? "未知" : FormatBytes(freeBytes),
            totalBytes == 0 ? "未知" : FormatBytes(totalBytes));
    }

    private static string ReadJsonString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return string.Empty;
        }

        return property.ValueKind switch
        {
            JsonValueKind.String => property.GetString() ?? string.Empty,
            JsonValueKind.True => "True",
            JsonValueKind.False => "False",
            JsonValueKind.Number => property.ToString(),
            _ => string.Empty
        };
    }

    private static bool ReadJsonBool(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        return property.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.String => bool.TryParse(property.GetString(), out var parsed) && parsed,
            JsonValueKind.Number => property.TryGetInt32(out var value) && value != 0,
            _ => false
        };
    }

    private static ulong ReadJsonUInt64(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return 0;
        }

        return property.ValueKind switch
        {
            JsonValueKind.Number when property.TryGetUInt64(out var numberValue) => numberValue,
            JsonValueKind.String when ulong.TryParse(property.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedValue) => parsedValue,
            _ => 0
        };
    }

    private static string EscapePowerShellSingleQuotedString(string value)
    {
        return value.Replace("'", "''", StringComparison.Ordinal);
    }

    private static string RunPowerShellCapture(string command)
    {
        return RunProcessCapture("powershell.exe", "-NoProfile", "-ExecutionPolicy", "Bypass", "-Command", command);
    }

    private static string RunDefenderCommand(params string[] arguments)
    {
        var defenderCommand = FindDefenderCommandPath();
        if (string.IsNullOrWhiteSpace(defenderCommand))
        {
            throw new FileNotFoundException("找不到 MpCmdRun.exe。这个系统可能没有安装 Microsoft Defender Antivirus。");
        }

        return RunProcessCapture(defenderCommand, arguments);
    }

    private static string RunSlmgr(params string[] arguments)
    {
        var windowsFolder = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
        var scriptPath = Path.Combine(windowsFolder, "System32", "slmgr.vbs");
        if (!File.Exists(scriptPath))
        {
            scriptPath = "slmgr.vbs";
        }

        var commandArguments = new List<string> { "//NoLogo", scriptPath };
        commandArguments.AddRange(arguments);
        return RunProcessCapture("cscript.exe", commandArguments.ToArray());
    }

    private static string FindDefenderCommandPath()
    {
        var programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        var directPath = Path.Combine(programFiles, "Windows Defender", "MpCmdRun.exe");
        if (File.Exists(directPath))
        {
            return directPath;
        }

        var platformRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Microsoft",
            "Windows Defender",
            "Platform");

        if (!Directory.Exists(platformRoot))
        {
            return string.Empty;
        }

        return Directory.EnumerateFiles(platformRoot, "MpCmdRun.exe", SearchOption.AllDirectories)
            .OrderByDescending(path => path, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault() ?? string.Empty;
    }

    private static string RunProcessCapture(string fileName, params string[] arguments)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            foreach (var argument in arguments)
            {
                startInfo.ArgumentList.Add(argument);
            }

            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return string.Empty;
            }

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();
            return string.IsNullOrWhiteSpace(error) ? output : $"{output}{Environment.NewLine}{error}";
        }
        catch
        {
            return string.Empty;
        }
    }

    private static string ReadReAgentValue(string output, string label)
    {
        foreach (var line in output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
        {
            var separatorIndex = line.IndexOf(':');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var name = line[..separatorIndex].Trim();
            if (name.Equals(label, StringComparison.OrdinalIgnoreCase))
            {
                return line[(separatorIndex + 1)..].Trim();
            }
        }

        return "未知";
    }

    private static bool ReadStartupApprovedState(RegistryKey root, string subKey, string name, bool defaultValue)
    {
        using var key = root.OpenSubKey(subKey);
        var value = key?.GetValue(name) as byte[];
        if (value is not { Length: > 0 })
        {
            return defaultValue;
        }

        return value[0] is not 3 and not 4;
    }

    private static byte[] CreateStartupApprovedValue(bool enabled)
    {
        var bytes = new byte[12];
        bytes[0] = enabled ? (byte)2 : (byte)3;
        BitConverter.GetBytes(DateTime.Now.ToFileTimeUtc()).CopyTo(bytes, 4);
        return bytes;
    }

    private static Guid GetActivePowerScheme()
    {
        ThrowIfNonZero(PowerGetActiveScheme(IntPtr.Zero, out var schemePointer), "无法读取当前电源计划。");

        try
        {
            return Marshal.PtrToStructure<Guid>(schemePointer);
        }
        finally
        {
            if (schemePointer != IntPtr.Zero)
            {
                LocalFree(schemePointer);
            }
        }
    }

    private static int ReadPowerSettingMinutes(Guid scheme, Guid subgroup, Guid setting, bool pluggedIn)
    {
        var activeScheme = scheme;
        var activeSubgroup = subgroup;
        var activeSetting = setting;
        uint seconds;

        var result = pluggedIn
            ? PowerReadACValueIndex(IntPtr.Zero, ref activeScheme, ref activeSubgroup, ref activeSetting, out seconds)
            : PowerReadDCValueIndex(IntPtr.Zero, ref activeScheme, ref activeSubgroup, ref activeSetting, out seconds);

        ThrowIfNonZero(result, "无法读取电源设置。");
        return (int)(seconds / 60);
    }

    private static void WritePowerSettingMinutes(Guid scheme, Guid subgroup, Guid setting, int minutes, bool pluggedIn)
    {
        var activeScheme = scheme;
        var activeSubgroup = subgroup;
        var activeSetting = setting;
        var seconds = (uint)(Math.Max(0, minutes) * 60);

        var result = pluggedIn
            ? PowerWriteACValueIndex(IntPtr.Zero, ref activeScheme, ref activeSubgroup, ref activeSetting, seconds)
            : PowerWriteDCValueIndex(IntPtr.Zero, ref activeScheme, ref activeSubgroup, ref activeSetting, seconds);

        ThrowIfNonZero(result, "无法写入电源设置。");
    }

    private static StickyKeys GetStickyKeys()
    {
        var stickyKeys = new StickyKeys { cbSize = (uint)Marshal.SizeOf<StickyKeys>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetStickyKeys, stickyKeys.cbSize, ref stickyKeys, 0), "无法读取粘滞键设置。");
        return stickyKeys;
    }

    private static ToggleKeys GetToggleKeys()
    {
        var toggleKeys = new ToggleKeys { cbSize = (uint)Marshal.SizeOf<ToggleKeys>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetToggleKeys, toggleKeys.cbSize, ref toggleKeys, 0), "无法读取切换键设置。");
        return toggleKeys;
    }

    private static FilterKeys GetFilterKeys()
    {
        var filterKeys = new FilterKeys { cbSize = (uint)Marshal.SizeOf<FilterKeys>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetFilterKeys, filterKeys.cbSize, ref filterKeys, 0), "无法读取筛选键设置。");
        return filterKeys;
    }

    private static AnimationInfo GetAnimationInfo()
    {
        var animationInfo = new AnimationInfo { cbSize = (uint)Marshal.SizeOf<AnimationInfo>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetAnimation, animationInfo.cbSize, ref animationInfo, 0), "无法读取 Windows 动画设置。");
        return animationInfo;
    }

    private static MouseKeys GetMouseKeys()
    {
        var mouseKeys = new MouseKeys { cbSize = (uint)Marshal.SizeOf<MouseKeys>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetMouseKeys, mouseKeys.cbSize, ref mouseKeys, 0), "无法读取鼠标键设置。");
        return mouseKeys;
    }

    private static HighContrast GetHighContrast()
    {
        var highContrast = new HighContrast { cbSize = (uint)Marshal.SizeOf<HighContrast>() };
        ThrowIfFalse(SystemParametersInfo(SpiGetHighContrast, highContrast.cbSize, ref highContrast, 0), "无法读取高对比度设置。");
        return highContrast;
    }

    private static void AddDisplayMode(string deviceName, DevMode mode, bool current, IDictionary<string, DisplayModeInfo> modes)
    {
        if (mode.dmPelsWidth == 0 || mode.dmPelsHeight == 0 || mode.dmDisplayFrequency == 0 || mode.dmBitsPerPel == 0)
        {
            return;
        }

        var key = $"{mode.dmPelsWidth}x{mode.dmPelsHeight}@{mode.dmDisplayFrequency}:{mode.dmBitsPerPel}";
        if (modes.TryGetValue(key, out var existing))
        {
            if (current && !existing.Current)
            {
                modes[key] = existing with { Current = true };
            }

            return;
        }

        modes[key] = new DisplayModeInfo(
            deviceName,
            checked((int)mode.dmPelsWidth),
            checked((int)mode.dmPelsHeight),
            checked((int)mode.dmDisplayFrequency),
            checked((int)mode.dmBitsPerPel),
            current);
    }

    private static bool TryFindDisplayMode(string deviceName, int width, int height, int refreshRate, int bitsPerPixel, out DevMode displayMode)
    {
        for (var index = 0; ; index++)
        {
            var mode = DevMode.Create();
            if (!EnumDisplaySettings(deviceName, index, ref mode))
            {
                break;
            }

            if ((int)mode.dmPelsWidth == width
                && (int)mode.dmPelsHeight == height
                && (int)mode.dmDisplayFrequency == refreshRate
                && (int)mode.dmBitsPerPel == bitsPerPixel)
            {
                displayMode = mode;
                return true;
            }
        }

        displayMode = DevMode.Create();
        return false;
    }

    private static bool SameDisplayMode(DevMode left, DevMode right)
    {
        return left.dmPelsWidth == right.dmPelsWidth
            && left.dmPelsHeight == right.dmPelsHeight
            && left.dmDisplayFrequency == right.dmDisplayFrequency
            && left.dmBitsPerPel == right.dmBitsPerPel;
    }

    private static string FormatDisplayChangeResult(int result)
    {
        return result switch
        {
            DispChangeFailed => "显示驱动拒绝了这个显示模式。",
            DispChangeBadMode => "显示器或显卡不支持这个显示模式。",
            DispChangeNotUpdated => "系统无法把显示模式写入配置。",
            DispChangeBadFlags => "显示模式切换参数无效。",
            DispChangeBadParam => "显示模式参数无效。",
            DispChangeBadDualView => "当前多显示器配置不允许这个显示模式。",
            _ => $"无法应用显示模式，系统返回代码 {result}。"
        };
    }

    private static void AddAudioEndpoints(IMMDeviceEnumerator enumerator, AudioDataFlow flow, string direction, ICollection<AudioEndpointInfo> endpoints)
    {
        IMMDeviceCollection? collection = null;
        try
        {
            if (enumerator.EnumAudioEndpoints(flow, AudioDeviceState.All, out collection) != 0 || collection is null)
            {
                return;
            }

            var defaults = GetDefaultAudioEndpointIds(enumerator, flow);
            if (collection.GetCount(out var count) != 0)
            {
                return;
            }

            for (uint index = 0; index < count; index++)
            {
                IMMDevice? device = null;
                try
                {
                    if (collection.Item(index, out device) != 0 || device is null)
                    {
                        continue;
                    }

                    if (device.GetId(out var id) != 0 || string.IsNullOrWhiteSpace(id))
                    {
                        continue;
                    }

                    device.GetState(out var state);
                    endpoints.Add(new AudioEndpointInfo(
                        id,
                        ReadAudioEndpointName(device, id),
                        direction,
                        FormatAudioDeviceState(state),
                        defaults.Console.Equals(id, StringComparison.OrdinalIgnoreCase),
                        defaults.Multimedia.Equals(id, StringComparison.OrdinalIgnoreCase),
                        defaults.Communications.Equals(id, StringComparison.OrdinalIgnoreCase)));
                }
                finally
                {
                    if (device is not null)
                    {
                        Marshal.ReleaseComObject(device);
                    }
                }
            }
        }
        finally
        {
            if (collection is not null)
            {
                Marshal.ReleaseComObject(collection);
            }
        }
    }

    private static (string Console, string Multimedia, string Communications) GetDefaultAudioEndpointIds(IMMDeviceEnumerator enumerator, AudioDataFlow flow)
    {
        return (
            GetDefaultAudioEndpointId(enumerator, flow, AudioRole.Console),
            GetDefaultAudioEndpointId(enumerator, flow, AudioRole.Multimedia),
            GetDefaultAudioEndpointId(enumerator, flow, AudioRole.Communications));
    }

    private static string GetDefaultAudioEndpointId(IMMDeviceEnumerator enumerator, AudioDataFlow flow, AudioRole role)
    {
        IMMDevice? device = null;
        try
        {
            if (enumerator.GetDefaultAudioEndpoint(flow, role, out device) != 0 || device is null)
            {
                return string.Empty;
            }

            return device.GetId(out var id) == 0 ? id : string.Empty;
        }
        finally
        {
            if (device is not null)
            {
                Marshal.ReleaseComObject(device);
            }
        }
    }

    private static string ReadAudioEndpointName(IMMDevice device, string fallback)
    {
        IPropertyStore? propertyStore = null;
        try
        {
            if (device.OpenPropertyStore(0, out propertyStore) != 0 || propertyStore is null)
            {
                return fallback;
            }

            var key = new PropertyKey
            {
                fmtid = new Guid("a45c254e-df1c-4efd-8020-67d146a850e0"),
                pid = 14
            };

            if (propertyStore.GetValue(ref key, out var value) != 0)
            {
                return fallback;
            }

            try
            {
                return value.vt == 31 && value.pointerValue != IntPtr.Zero
                    ? Marshal.PtrToStringUni(value.pointerValue) ?? fallback
                    : fallback;
            }
            finally
            {
                PropVariantClear(ref value);
            }
        }
        finally
        {
            if (propertyStore is not null)
            {
                Marshal.ReleaseComObject(propertyStore);
            }
        }
    }

    private static string FormatAudioDeviceState(AudioDeviceState state)
    {
        if ((state & AudioDeviceState.Active) != 0)
        {
            return "活动";
        }

        if ((state & AudioDeviceState.Disabled) != 0)
        {
            return "已禁用";
        }

        if ((state & AudioDeviceState.NotPresent) != 0)
        {
            return "不存在";
        }

        if ((state & AudioDeviceState.Unplugged) != 0)
        {
            return "未插入";
        }

        return state.ToString();
    }

    private static void BroadcastSettingChange(string area)
    {
        SendMessageTimeout(
            new IntPtr(HwndBroadcast),
            WmSettingChange,
            UIntPtr.Zero,
            area,
            SmtoAbortIfHung,
            200,
            out _);
    }

    private static void RefreshInternetSettings()
    {
        InternetSetOption(IntPtr.Zero, InternetOptionSettingsChanged, IntPtr.Zero, 0);
        InternetSetOption(IntPtr.Zero, InternetOptionRefresh, IntPtr.Zero, 0);
        BroadcastSettingChange("Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings");
    }

    private static string FormatBytes(ulong bytes)
    {
        if (bytes == 0)
        {
            return "未知";
        }

        var gb = bytes / 1024d / 1024d / 1024d;
        return $"{gb:0.##} GB";
    }

    private static ulong GetTotalPhysicalMemory()
    {
        var status = new MemoryStatusEx();
        status.dwLength = (uint)Marshal.SizeOf<MemoryStatusEx>();
        return GlobalMemoryStatusEx(ref status) ? status.ullTotalPhys : 0;
    }

    private static void ThrowIfFalse(bool result, string message)
    {
        if (!result)
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), message);
        }
    }

    private static void ThrowIfNonZero(uint result, string message)
    {
        if (result != 0)
        {
            throw new Win32Exception((int)result, message);
        }
    }

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool SystemParametersInfo(int uiAction, int uiParam, string? pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, int uiParam, ref int pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref StickyKeys pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref ToggleKeys pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref FilterKeys pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref AnimationInfo pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref MouseKeys pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool SystemParametersInfo(int uiAction, uint uiParam, ref HighContrast pvParam, int fWinIni);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr SendMessageTimeout(
        IntPtr hWnd,
        uint msg,
        UIntPtr wParam,
        string lParam,
        uint fuFlags,
        uint uTimeout,
        out UIntPtr lpdwResult);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx lpBuffer);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemPowerStatus(ref SystemPowerStatus lpSystemPowerStatus);

    [DllImport("wininet.dll", SetLastError = true)]
    private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);

    [DllImport("winspool.drv", SetLastError = true, CharSet = CharSet.Unicode)]
    private static extern bool SetDefaultPrinterNative(string pszPrinter);

    [DllImport("winmm.dll")]
    private static extern int WaveOutGetNumDevs();

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int WaveOutGetDevCaps(IntPtr uDeviceId, ref WaveOutCaps pwoc, int cbwoc);

    [DllImport("winmm.dll")]
    private static extern int WaveOutGetVolume(IntPtr hwo, out uint dwVolume);

    [DllImport("winmm.dll")]
    private static extern int WaveOutSetVolume(IntPtr hwo, uint dwVolume);

    [DllImport("winmm.dll")]
    private static extern int WaveInGetNumDevs();

    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int WaveInGetDevCaps(IntPtr uDeviceId, ref WaveInCaps pwic, int cbwic);

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

    [DllImport("ole32.dll")]
    private static extern int PropVariantClear(ref PropVariant pvar);

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
    private static extern int CM_Locate_DevNode(out uint pdnDevInst, string pDeviceID, uint ulFlags);

    [DllImport("cfgmgr32.dll", CharSet = CharSet.Unicode)]
    private static extern int CM_Request_Device_Eject(uint dnDevInst, out PnpVetoType pVetoType, StringBuilder pszVetoName, int ulNameLength, uint ulFlags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplayDevices(string? lpDevice, uint iDevNum, ref DisplayDevice lpDisplayDevice, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool EnumDisplaySettings(string lpszDeviceName, int iModeNum, ref DevMode lpDevMode);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int ChangeDisplaySettingsEx(string lpszDeviceName, ref DevMode lpDevMode, IntPtr hwnd, uint dwflags, IntPtr lParam);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerGetActiveScheme(IntPtr userRootPowerKey, out IntPtr activePolicyGuid);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerReadACValueIndex(
        IntPtr rootPowerKey,
        ref Guid schemeGuid,
        ref Guid subgroupOfPowerSettingsGuid,
        ref Guid powerSettingGuid,
        out uint acValueIndex);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerReadDCValueIndex(
        IntPtr rootPowerKey,
        ref Guid schemeGuid,
        ref Guid subgroupOfPowerSettingsGuid,
        ref Guid powerSettingGuid,
        out uint dcValueIndex);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerWriteACValueIndex(
        IntPtr rootPowerKey,
        ref Guid schemeGuid,
        ref Guid subgroupOfPowerSettingsGuid,
        ref Guid powerSettingGuid,
        uint acValueIndex);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerWriteDCValueIndex(
        IntPtr rootPowerKey,
        ref Guid schemeGuid,
        ref Guid subgroupOfPowerSettingsGuid,
        ref Guid powerSettingGuid,
        uint dcValueIndex);

    [DllImport("powrprof.dll", SetLastError = true)]
    private static extern uint PowerSetActiveScheme(IntPtr userRootPowerKey, ref Guid schemeGuid);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr LocalFree(IntPtr hMem);

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint dwLength;
        public uint dwMemoryLoad;
        public ulong ullTotalPhys;
        public ulong ullAvailPhys;
        public ulong ullTotalPageFile;
        public ulong ullAvailPageFile;
        public ulong ullTotalVirtual;
        public ulong ullAvailVirtual;
        public ulong ullAvailExtendedVirtual;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct StickyKeys
    {
        public uint cbSize;
        public uint dwFlags;

        public bool IsEnabled
        {
            get => (dwFlags & SkfStickyKeysOn) != 0;
            set => dwFlags = value ? dwFlags | SkfStickyKeysOn : dwFlags & ~SkfStickyKeysOn;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ToggleKeys
    {
        public uint cbSize;
        public uint dwFlags;

        public bool IsEnabled
        {
            get => (dwFlags & TkfToggleKeysOn) != 0;
            set => dwFlags = value ? dwFlags | TkfToggleKeysOn : dwFlags & ~TkfToggleKeysOn;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FilterKeys
    {
        public uint cbSize;
        public uint dwFlags;
        public uint iWaitMSec;
        public uint iDelayMSec;
        public uint iRepeatMSec;
        public uint iBounceMSec;

        public bool IsEnabled
        {
            get => (dwFlags & FkfFilterKeysOn) != 0;
            set => dwFlags = value ? dwFlags | FkfFilterKeysOn : dwFlags & ~FkfFilterKeysOn;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct AnimationInfo
    {
        public uint cbSize;
        public int iMinAnimate;

        public bool IsEnabled
        {
            get => iMinAnimate != 0;
            set => iMinAnimate = value ? 1 : 0;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MouseKeys
    {
        public uint cbSize;
        public uint dwFlags;
        public uint iMaxSpeed;
        public uint iTimeToMaxSpeed;
        public uint iCtrlSpeed;
        public uint dwReserved1;
        public uint dwReserved2;

        public bool IsEnabled
        {
            get => (dwFlags & MkfMouseKeysOn) != 0;
            set => dwFlags = value ? dwFlags | MkfMouseKeysOn : dwFlags & ~MkfMouseKeysOn;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct HighContrast
    {
        public uint cbSize;
        public uint dwFlags;
        public IntPtr lpszDefaultScheme;

        public bool IsEnabled
        {
            get => (dwFlags & HcfHighContrastOn) != 0;
            set => dwFlags = value ? dwFlags | HcfHighContrastOn : dwFlags & ~HcfHighContrastOn;
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public int BatteryLifeTime;
        public int BatteryFullLifeTime;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DisplayDevice
    {
        public int cb;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string DeviceName;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string DeviceString;

        public int StateFlags;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string DeviceId;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string DeviceKey;

        public static DisplayDevice Create()
        {
            return new DisplayDevice
            {
                cb = Marshal.SizeOf<DisplayDevice>(),
                DeviceName = string.Empty,
                DeviceString = string.Empty,
                DeviceId = string.Empty,
                DeviceKey = string.Empty
            };
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DevMode
    {
        private const int CchDevName = 32;
        private const int CchFormName = 32;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CchDevName)]
        public string dmDeviceName;

        public ushort dmSpecVersion;
        public ushort dmDriverVersion;
        public ushort dmSize;
        public ushort dmDriverExtra;
        public uint dmFields;
        public int dmPositionX;
        public int dmPositionY;
        public uint dmDisplayOrientation;
        public uint dmDisplayFixedOutput;
        public short dmColor;
        public short dmDuplex;
        public short dmYResolution;
        public short dmTTOption;
        public short dmCollate;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = CchFormName)]
        public string dmFormName;

        public ushort dmLogPixels;
        public uint dmBitsPerPel;
        public uint dmPelsWidth;
        public uint dmPelsHeight;
        public uint dmDisplayFlags;
        public uint dmDisplayFrequency;
        public uint dmICMMethod;
        public uint dmICMIntent;
        public uint dmMediaType;
        public uint dmDitherType;
        public uint dmReserved1;
        public uint dmReserved2;
        public uint dmPanningWidth;
        public uint dmPanningHeight;

        public static DevMode Create()
        {
            return new DevMode
            {
                dmDeviceName = string.Empty,
                dmFormName = string.Empty,
                dmSize = (ushort)Marshal.SizeOf<DevMode>()
            };
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WaveOutCaps
    {
        public ushort wMid;
        public ushort wPid;
        public uint vDriverVersion;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string szPname;

        public uint dwFormats;
        public ushort wChannels;
        public ushort wReserved1;
        public uint dwSupport;

        public static WaveOutCaps Create()
        {
            return new WaveOutCaps { szPname = string.Empty };
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WaveInCaps
    {
        public ushort wMid;
        public ushort wPid;
        public uint vDriverVersion;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string szPname;

        public uint dwFormats;
        public ushort wChannels;
        public ushort wReserved1;

        public static WaveInCaps Create()
        {
            return new WaveInCaps { szPname = string.Empty };
        }
    }

    private enum PnpVetoType
    {
        Ok = 0,
        TypeUnknown = 1,
        LegacyDevice = 2,
        PendingClose = 3,
        WindowsApp = 4,
        WindowsService = 5,
        OutstandingOpen = 6,
        Device = 7,
        Driver = 8,
        IllegalDeviceRequest = 9,
        InsufficientPower = 10,
        NonDisableable = 11,
        LegacyDriver = 12,
        InsufficientRights = 13
    }

    private enum AudioDataFlow
    {
        Render = 0,
        Capture = 1,
        All = 2
    }

    private enum AudioRole
    {
        Console = 0,
        Multimedia = 1,
        Communications = 2
    }

    [Flags]
    private enum AudioDeviceState
    {
        Active = 0x00000001,
        Disabled = 0x00000002,
        NotPresent = 0x00000004,
        Unplugged = 0x00000008,
        All = 0x0000000F
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PropertyKey
    {
        public Guid fmtid;
        public int pid;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PropVariant
    {
        public ushort vt;
        public ushort reserved1;
        public ushort reserved2;
        public ushort reserved3;
        public IntPtr pointerValue;
        public int value2;
    }

    [ComImport]
    [Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]
    private sealed class MMDeviceEnumeratorComObject
    {
    }

    [ComImport]
    [Guid("870af99c-171d-4f9e-af0d-e63df40c2bc9")]
    private sealed class PolicyConfigClientComObject
    {
    }

    [ComImport]
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceEnumerator
    {
        [PreserveSig]
        int EnumAudioEndpoints(AudioDataFlow dataFlow, AudioDeviceState stateMask, out IMMDeviceCollection devices);

        [PreserveSig]
        int GetDefaultAudioEndpoint(AudioDataFlow dataFlow, AudioRole role, out IMMDevice endpoint);

        [PreserveSig]
        int GetDevice([MarshalAs(UnmanagedType.LPWStr)] string id, out IMMDevice device);

        [PreserveSig]
        int RegisterEndpointNotificationCallback(IntPtr client);

        [PreserveSig]
        int UnregisterEndpointNotificationCallback(IntPtr client);
    }

    [ComImport]
    [Guid("0BD7A1BE-7A1A-44DB-8397-C0B4E042105A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDeviceCollection
    {
        [PreserveSig]
        int GetCount(out uint count);

        [PreserveSig]
        int Item(uint index, out IMMDevice device);
    }

    [ComImport]
    [Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IMMDevice
    {
        [PreserveSig]
        int Activate(ref Guid interfaceId, int classContext, IntPtr activationParams, out IntPtr interfacePointer);

        [PreserveSig]
        int OpenPropertyStore(int storageAccessMode, out IPropertyStore properties);

        [PreserveSig]
        int GetId([MarshalAs(UnmanagedType.LPWStr)] out string id);

        [PreserveSig]
        int GetState(out AudioDeviceState state);
    }

    [ComImport]
    [Guid("886d8eeb-8cf2-4446-8d02-cdba1dbdcf99")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPropertyStore
    {
        [PreserveSig]
        int GetCount(out uint propertyCount);

        [PreserveSig]
        int GetAt(uint propertyIndex, out PropertyKey key);

        [PreserveSig]
        int GetValue(ref PropertyKey key, out PropVariant value);

        [PreserveSig]
        int SetValue(ref PropertyKey key, ref PropVariant value);

        [PreserveSig]
        int Commit();
    }

    [ComImport]
    [Guid("f8679f50-850a-41cf-9c72-430f290290c8")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IPolicyConfig
    {
        [PreserveSig]
        int GetMixFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceName, out IntPtr format);

        [PreserveSig]
        int GetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceName, int defaultFormat, out IntPtr format);

        [PreserveSig]
        int ResetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceName);

        [PreserveSig]
        int SetDeviceFormat([MarshalAs(UnmanagedType.LPWStr)] string deviceName, IntPtr endpointFormat, IntPtr mixFormat);

        [PreserveSig]
        int GetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string deviceName, int defaultPeriod, out long defaultPeriodValue, out long minimumPeriodValue);

        [PreserveSig]
        int SetProcessingPeriod([MarshalAs(UnmanagedType.LPWStr)] string deviceName, ref long period);

        [PreserveSig]
        int GetShareMode([MarshalAs(UnmanagedType.LPWStr)] string deviceName, IntPtr mode);

        [PreserveSig]
        int SetShareMode([MarshalAs(UnmanagedType.LPWStr)] string deviceName, IntPtr mode);

        [PreserveSig]
        int GetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string deviceName, ref PropertyKey key, out PropVariant value);

        [PreserveSig]
        int SetPropertyValue([MarshalAs(UnmanagedType.LPWStr)] string deviceName, ref PropertyKey key, ref PropVariant value);

        [PreserveSig]
        int SetDefaultEndpoint([MarshalAs(UnmanagedType.LPWStr)] string deviceName, AudioRole role);

        [PreserveSig]
        int SetEndpointVisibility([MarshalAs(UnmanagedType.LPWStr)] string deviceName, int visible);
    }
}
