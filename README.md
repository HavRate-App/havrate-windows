# 哈夫币折算器 (HavRate Windows)

**平台版本**：Windows（当前仓库） ｜ [iOS / iPadOS / macOS (havrate-apple)](https://github.com/HavRate-App/havrate-apple) ｜ [Android (havrate-android)](https://github.com/HavRate-App/havrate-android)

一款面向不同 Windows 时代的**纯正原生离线工具系列**——按每个时代当年的微软官方技术栈与设计规范打造真实兼容版本，同时共享同一套高精度折算引擎与皮肤规范，保证全平台计算与备注结果 100% 一致。

> 所有折算均在本机离线完成，**不申请网络能力、不联网、不追踪、不收集任何个人数据**；历史记录与偏好设置仅保存在本机。

---

## Windows 历代原生兼容路线图

| 时代版本 | 官方设计规范 | 技术栈 | 目标架构 / 分发形态 | 状态 |
| :--- | :--- | :--- | :--- | :--- |
| **Windows 11（主力旗舰）** | **Fluent 2** | **WinUI 3 + Windows App SDK (.NET 8)** | **`x64` / `ARM64`**（便携版 `.exe` + `MSIX` 双形态） | ✅ 已完成 |
| **Windows 10** | **Fluent 1.0 (MDL2)** | **UWP + WinUI 2**（商店版 + 桌面 `.exe` 形态） | `x64` / `ARM64` / `x86` | 🔜 规划中 |
| **Windows Vista / 7** | **Windows Aero** | **WPF (.NET Framework)** + DWM Aero Glass | `x64` / `x86` | 🔜 规划中 |
| **Windows XP** | **Luna（露娜）** | **WinForms (.NET Framework)** + ComCtl32 v6 | `x86` | 🔜 规划中 |
| **Windows 95 / 98 / 2000** | **Windows Classic** | **纯原生 Win32 API (C/C++)**，Subsystem `4.0` | `x86`（零运行时依赖） | 🔜 规划中 |

---

## Windows 11 主力版特性（WinUI 3 / Fluent 2）

### 1. 纯正 Windows 11 原生体验
- **Mica 云母背景 + 沉浸式标题栏**：自然融入系统壁纸，标题栏支持高 DPI（含 Surface ARM64 200% 缩放）并内置**一键窗口置顶（Always-on-Top，`Ctrl+Shift+T`）**。
- **自适应 `NavigationView` 导航**：宽屏展开左侧栏、窄屏自动折叠，`折算历史`与`实验室`带实时 `InfoBadge` 计数徽章。
- **主题与系统强调色**：完整支持 **浅色 / 深色 / 跟随系统**，实时同步标题栏控制按钮配色并遵循 Windows 系统强调色与等宽数字排版（Tabular Figures）。
- **原生 Windows on ARM64**：零第三方非托管 x86 依赖，原生编译 `win-x64` 与 `win-arm64`。

### 2. 完整对齐 Apple / Android 业务能力
- **纯币折算**：自适应双栏/单栏布局，支持 **无 / `K`（千）/ `M`（百万）/ `B`（十亿）** 单位切换与任意精度精确十进制运算（`ExactDecimal`）。
- **进阶折算与 Acrylic 悬浮结果栏**：
  - 宽屏采用左侧 `Expander` 配置卡片 + 右侧常驻结果卡片；窄屏自动切换为**底部实时 Acrylic 毛玻璃常驻结果栏**（可点击展开备注预览）。
  - 支持红皮 / 刀皮（及实验室中的特殊金皮 / 普通金皮）可搜索原生 `ContentDialog` 多选、保险格数与 9 格体验卡、特勤处等级、以及 A大子弹 / 六套 / 红弹特殊物品计价与小计徽章。
- **折算历史 & 实验室 & 设置**：可搜索历史（点击复制 + 右键 `MenuFlyout`）、3 项实验室开关、全套 Windows 11 `SettingsCard` 风格设置与实时示例预览。

### 3. 桌面快捷键
| 快捷键 | 功能 |
| :--- | :--- |
| `Ctrl + 1` ~ `Ctrl + 5` | 切换 纯币折算 / 进阶折算 / 折算历史 / 实验室 / 设置 |
| `Ctrl + Shift + C` | 复制当前页主结果（纯币复制金额，进阶复制备注） |
| `Ctrl + Alt + C` | 复制当前页完整结构化备注 |
| `Ctrl + Shift + R` | 重置当前折算页 |
| `Ctrl + Shift + T` | 切换窗口置顶（Always-on-Top） |

---

## 快速构建与运行（Windows 11 x64 / ARM64）

### 环境要求
- Windows 10 1809+ 或 Windows 11（推荐 Windows 11 x64 / Windows 11 on ARM64）
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- 如使用 IDE：Visual Studio 2022（17.12+），勾选 **Windows 应用开发（WinUI 3）** 工作负载

### 1. 运行共享核心单元测试与跨平台测试向量
```powershell
dotnet test Core\HavRate.Core.Tests\HavRate.Core.Tests.csproj -c Release
```

### 2. 使用 Visual Studio 运行
1. 打开 `HavRate.Windows.sln`。
2. 架构选择 **`x64`** 或 **`ARM64`**（与本机一致）。
3. 顶部配置选择：
   - **`Debug` / `Release`** + 启动项 **`HavRate (Unpackaged)`**：直接以独立 `.exe` 运行调试；
   - **`Debug-MSIX` / `Release-MSIX`** + 启动项 **`HavRate (MSIX Package)`**：以 MSIX 打包模式部署调试。

### 3. 命令行打包独立便携版（Unpackaged `.exe`，解压即用）
```powershell
# Windows 11 x64 便携版
dotnet restore Win11-WinUI3\HavRate.WinUI3\HavRate.WinUI3.csproj -r win-x64
dotnet publish Win11-WinUI3\HavRate.WinUI3\HavRate.WinUI3.csproj -c Release -p:PublishProfile=win-x64 -o dist\HavRate-Win11-Portable-x64

# Windows 11 on ARM64 便携版
dotnet restore Win11-WinUI3\HavRate.WinUI3\HavRate.WinUI3.csproj -r win-arm64
dotnet publish Win11-WinUI3\HavRate.WinUI3\HavRate.WinUI3.csproj -c Release -p:PublishProfile=win-arm64 -o dist\HavRate-Win11-Portable-ARM64
```

### 4. 命令行打包 MSIX 安装包（Packaged）
```powershell
# x64 MSIX（将 Platform=ARM64 替换即可产出 ARM64 MSIX）
msbuild HavRate.Windows.sln /t:Restore /p:Configuration=Release-MSIX /p:Platform=x64
msbuild HavRate.Windows.sln /p:Configuration=Release-MSIX /p:Platform=x64 /p:GenerateAppxPackageOnBuild=true
```
> 如需用于本地侧载签名或上架 Microsoft Store，请在 `Package.appxmanifest` 中替换 `Publisher` 并配置自己的代码签名证书（`*.pfx` 已加入 `.gitignore`，切勿提交到仓库）。

---

## 项目结构

```text
Windows/
├── HavRate.Windows.sln                         # Visual Studio 解决方案
├── .github/workflows/build-win11-winui3.yml    # GitHub Actions 自动测试与双形态双架构打包
├── spec/calc_test_vectors.json                 # 跨平台共享折算测试向量
├── Core/
│   ├── HavRate.Core/                           # 共享纯 C# 高精度引擎、皮肤目录与状态库 (.NET Standard 2.0 + .NET 8)
│   └── HavRate.Core.Tests/                     # xUnit 核心与测试向量单元测试
└── Win11-WinUI3/
    └── HavRate.WinUI3/                         # Windows 11 Fluent 2 原生 WinUI 3 应用
        ├── Assets/                             # AppIcon.ico 与全套 MSIX 矢量派生磁贴资源
        ├── Controls/                           # HavocBrandLogo / SettingsCard / QuickLevelSelector
        ├── Helpers/                            # 主题联动、窗口置顶、剪贴板、本地存储与 Toast 服务
        └── Views/                              # 纯币 / 进阶 / 皮肤弹窗 / 历史 / 实验室 / 设置
```

---

## 隐私与声明
- 本应用为纯本地离线工具，不联网、不收集任何用户数据。
- 内置皮肤列表与计价选项仅作辅助记录参考，可根据实际行情自定义单价与比例。

## 开源协议
本项目基于 [MIT License](LICENSE) 开源。
