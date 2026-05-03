# Windows Settings Clone

这是一个纯 WPF 的 Windows 10 Enterprise LTSC 2021 设置界面骨架。

目标：

- 不使用 UWP。
- 不依赖第三方 NuGet 包。
- 先复刻 Windows 10 设置应用的信息结构和基础交互。
- 每个设置项先保留 `ms-settings:` 入口，后续可以替换成自己的实现。

## 运行

如果已经安装了系统级 .NET 8 SDK：

```powershell
dotnet run
```

如果使用本项目目录里的本地 SDK：

```powershell
.\.dotnet\dotnet.exe run
```

构建：

```powershell
.\.dotnet\dotnet.exe build
```

## 范围

Windows 10 Enterprise LTSC 2021 的功能范围等同于 Windows 10 version 21H2。当前骨架保留 LTSC/21H2 典型设置分类：

- 系统
- 设备
- 网络和 Internet
- 个性化
- 应用
- 帐户
- 时间和语言
- 游戏
- 轻松使用
- 搜索
- 隐私
- 更新和安全

刻意没有放入手机、Cortana、Microsoft Store 消费入口和 Windows 11 专属页面。部分页面仍会受硬件、驱动、组策略和系统组件影响，例如 WLAN、触摸板、电池、Game Bar、查找我的设备。
