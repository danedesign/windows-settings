# Checkpoints

Last updated: 2026-05-17

## Current Progress Estimate

Overall completion for the Windows Server Core workstation settings goal: **about 90%**.

- Windows 10 LTSC Settings entry coverage: **95%+**
- Directly editable settings: **about 79%**
- Server Core workstation maintenance coverage: **about 90%**
- Control Panel/MMC replacement depth: **about 74%**
- Packaging, elevation, logging, and reliability: **about 74%**

## Completed Checkpoints

- [x] Native WPF shell with Windows 10 LTSC-style setting categories.
- [x] All retained Windows 10 LTSC setting entries route to local pages instead of launching UWP Settings.
- [x] System pages for about, display, sound, notifications, power, battery, storage, remote desktop, multitasking, clipboard, sharing, and projection status.
- [x] Device pages for mouse, printers, typing, Bluetooth service status, touchpad, pen, AutoPlay, and USB notifications.
- [x] Network pages for adapter status, enable/disable, DHCP/static IPv4, DNS, DNS flush, IP renewal, proxy, dial-up, VPN, airplane mode status, and mobile hotspot service status.
- [x] Personalization pages for background, colors, lock screen, themes, fonts, Start, and taskbar.
- [x] Apps pages for installed apps, startup apps, optional features, default app association import/export, maps service status, website associations, and video playback.
- [x] Account pages for current user, local users, password reset, admin group membership, sign-in service status, work/school service status, sync settings, and assigned access status.
- [x] Time/language pages for date/time, timezone, NTP, region formats, language status, keyboard switching, and speech service status.
- [x] Gaming, search, privacy, ease-of-access, update/security, Defender, recovery, activation, delivery optimization, and developer settings pages.
- [x] Server Core maintenance category.
- [x] Important service control cards with startup type and start/stop actions.
- [x] Windows features via DISM.
- [x] Firewall profile toggles, inbound/outbound port rules, program rules, rule listing/filtering, and enable/disable existing rules.
- [x] Event log status, recent events, and log clearing.
- [x] BitLocker status, suspend, and resume.
- [x] Disk/volume status, volume label change, scan, analyze, and optimize.
- [x] Process list and process termination by PID.
- [x] PnP device list, detailed property/driver view, hardware rescan, device restart, safe eject request, device-node removal, critical-device warnings, and enable/disable actions.
- [x] Remote management for WinRM, Remote Registry, Remote Desktop, and NLA.
- [x] Windows Update maintenance for services, policy, scan/download/install actions.
- [x] Scheduled task list, path filtering, start/stop, enable/disable.
- [x] Local security page for password policy, UAC, and audit policy viewing.
- [x] Advanced network page for network profile category and IPv4 routes.
- [x] Environment variables page for user/system variables.
- [x] System properties page for computer name, workgroup, domain info, and Remote Assistance.
- [x] Shared folders and SMB workstation controls:
  shares, file and printer sharing, network discovery, LanmanServer/LanmanWorkstation status.
- [x] Repository-level agent instructions added in `AGENTS.md`.
- [x] Checkpoint tracking added in `CHECKPOINTS.md`.
- [x] Sound page upgraded with Core Audio endpoint listing, default playback/recording device selection, and legacy Wave volume control.
- [x] Display page upgraded with supported display-mode enumeration and confirmed resolution/refresh-rate/color-depth switching.
- [x] PnP device management expanded with hardware scan and detailed device property viewing.
- [x] Driver package maintenance added for non-Inbox driver package listing, single/bulk export backup, safe delete, and uninstall/delete through pnputil.
- [x] Runtime/elevation page added with visible admin state, restart as administrator, and application operation log.
- [x] Application operation logging added for UI setting actions, including success/failure, error summaries without raw command arguments, export, and clear actions.
- [x] Deployment basics added: application manifest, package metadata, and `publish-win-x64.ps1` single-file publish script.

## Active Blockers

- [ ] Build verification is blocked by WPF intermediate cache permissions:
  `obj\Debug\net8.0-windows\WindowsSettingsClone_MarkupCompile.cache`.
- [ ] The current sandbox cannot delete that generated cache file or create alternate intermediate output directories.
- [ ] Latest build attempt on 2026-05-17 still fails before C# compilation; a fresh `obj-codex` intermediate directory is also denied by the environment.
- [ ] Latest retry after runtime/logging changes still stops at the same WPF markup cache permission error.
- [ ] Latest retry after manifest/publish additions now stops even earlier on denied write access to a temporary file under `obj`.
- [ ] Latest retry after PnP driver maintenance changes still stops on denied write access to a temporary file under `obj`.
- [ ] Latest retry after log export changes still stops on denied write access to a temporary file under `obj`.
- [ ] Latest retry after driver restart/export changes still stops on denied write access to a temporary file under `obj`.
- [ ] Latest retry after bulk driver export changes still stops on denied write access to a temporary file under `obj`.
- [ ] Direct `CoreCompile` is not a useful workaround in this environment because it runs without resolved framework references and reports missing `System`/WPF namespaces.
- [ ] Git is not available in this shell environment, so changes cannot be committed here.

## Next Checkpoints

- [ ] Fix the WPF build cache permission issue and run a real build.
- [ ] Improve device management:
  richer device dependency warnings and optional dependency graph before destructive actions.
- [ ] Improve application logging:
  optional command output capture for non-sensitive operations and log filtering.
- [ ] Improve elevation handling:
  per-action admin requirement hints and clearer permission errors.
- [ ] Package for deployment:
  icon, signed output option, and post-build verification once build cache permissions are fixed.

## Documentation Rule

Every future feature batch must update this file and `README.md` before the work is considered complete.
