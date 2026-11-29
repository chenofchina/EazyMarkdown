# EazyMarkdown

EazyMarkdown 是一个 **WinUI 3 / Windows App SDK** 的卡片式 Markdown 可视化编辑器原型。  
开发者：**Maoge Dev**。

- GitHub：<https://github.com/chenofchina/EazyMarkdown>
- Release：<https://github.com/chenofchina/EazyMarkdown/releases/tag/v1.0.0>  
- 无重定向下载：<https://raw.githubusercontent.com/chenofchina/EazyMarkdown/adeac3c4cc189af1f2597d3e6696477690f56e59/download/1.0.0/EazyMarkdown-1.0.0-win-x64.exe>
- 多语言隐私政策：<https://chenofchina.github.io/EazyMarkdown/Assets/PrivacyPolicy.html>

把文字、图标、思维导图、代码、清单和分割线放到画布上，拖动位置、调整字号和层级，应用会实时生成 Markdown，并用 Markdig + WebView2 渲染网页预览。

---

## 功能总览

### 画布与画块

- **六种画块全部常驻块库**：文字、图标、思维导图、代码、清单、分割线，不再藏在“更多块”弹窗里。
- 画布支持双向滚动，卡片自由拖拽、滚轮缩放、触控板/触屏捏合缩放。
- 选中卡片显示强调色边框与 Fluent 阴影。
- 侧边属性面板可编辑选中画块的：
  - 完整正文 / 标题 / 说明；
  - 图标；
  - 代码语言与完整代码；
  - 思维导图源码与图形化节点；
  - 清单条目的勾选、文字、增删；
  - 字号、X/Y 坐标；
  - 生成的 Markdown 片段。
- 属性面板使用防抖同步，长文本不会每敲一个字符就重建整棵画布。

### 思维导图图形编辑器

- 属性面板内提供专用 **图形编辑 Canvas**。
- 节点可直接拖动排布，节点间连接线实时重绘。
- 点选节点后可以：
  - 添加子节点；
  - 删除节点（含子树）；
  - 一键重排。
- 每个节点右侧有连接手柄：**从手柄拖线到另一个节点**，即可把当前节点连同子树挂到目标节点下。
- 画布卡片本身会以完整树形显示所有节点，不再只显示前几个分支。
- 预览区会把 ` ```mindmap ` 围栏转换为纯 CSS 树形图，节点可换行，窄窗口自动切换为纵向布局。

### 清单块

- 清单块不再是“一大段需要手写 `[x]` 的文本框”。
- 属性面板逐条显示复选框、文本输入框和删除按钮。
- 勾选、改写、增删条目都会实时同步到画布、Markdown 和网页预览。
- Markdown 输出为标准任务列表：
  ```markdown
  **标题**
  - [x] 已完成事项
  - [ ] 未完成事项
  ```

### 二级放大窗口

- 选中任意画块后，点击工具栏的“放大”图标，或在属性面板底部点击“在二级窗口中放大”。
- 每个画块拥有独立二级窗口；同一画块重复点击会激活已有窗口。
- 二级窗口与主窗口 **双向实时同步**：
  - 二级窗口修改文字、图标、代码、清单、字号 → 主画布、Markdown、预览同步；
  - 主窗口修改 → 已打开的二级窗口同步刷新。
- 删除画块或关闭主窗口时，对应二级窗口会关闭。
- 二级窗口同样支持一键复制代码。

### 可调整的一级窗口布局

- 画布 / 源码预览之间的竖向分隔条可拖动；
- 源码预览 / 属性面板之间的竖向分隔条可拖动；
- 源码与网页预览之间的横向分隔条可拖动。
- 使用 WinUI `Thumb` 实现，鼠标、触控笔和触摸都能拖动。
- “迷你布局”按钮可折叠源码、预览和属性面板，只保留画布与块库；标准标题栏最小化也保留。

### 复制

- Markdown 源码区右上角：**一键复制全部 Markdown**。
- 代码块属性面板：**一键复制代码**。
- 代码块二级窗口：**一键复制代码**。
- 复制后通过 InfoBar 显示成功状态。

### 设置、隐私与自启动

- 工具栏设置按钮打开 `设置与隐私`：
  - **随 Windows 启动**：优先写入/删除 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` 的 `EazyMarkdown` 值；注册表被策略拒绝时自动回退到用户的“启动”文件夹 `EazyMarkdown.lnk`，默认关闭；
  - 如果系统同时锁死两处，可使用设置里的「以管理员身份重新启动」；
  - 深色/浅色主题；
  - 迷你布局；
  - 完整隐私协议（可在设置内直接阅读、选择文本）；
  - 开发者信息：**Maoge Dev**。
- 隐私协议覆盖：本地处理、收集范围、本地存储、剪贴板、WebView2 网络访问、自启动、第三方组件、儿童隐私、安全、协议更新、联系方式与用户选择。

### 界面

- Mica / 亚克力背景回退。
- 沉浸式无边框标题栏（`ExtendsContentIntoTitleBar` + 自定义拖拽区），保留系统标准最小化/最大化/关闭按钮。
- 内置图标全部使用 **SVG path 的 `PathIcon`**，不再使用字体图标。
- 应用图标由 `Assets/EazyMarkdown.svg` 绘制，并通过脚本生成多尺寸 `.ico`。

---

## 项目结构

```text
EazyMarkdown/
├─ App.xaml
├─ App.xaml.cs
├─ CardSnapshot.cs              # 主窗口 / 二级窗口共享的卡片快照与块类型
├─ CardWindow.xaml              # 二级放大编辑窗口 UI
├─ CardWindow.xaml.cs           # 二级窗口编辑逻辑与实时同步
├─ Localization.cs              # 四语言运行时本地化与语言切换
├─ EazyMarkdown.csproj
├─ MainWindow.xaml              # 无边框标题栏、块库、画布、源码/预览、属性面板、分隔条
├─ MainWindow.xaml.cs           # 画布、Markdown 映射、预览、检查器、导图编辑器、设置
├─ app.manifest
├─ Program.cs                   # 自定义入口，兼容单文件运行目录
├─ launcher/
│  ├─ EazyMarkdownLauncher.csproj
│  └─ Program.cs                # 单文件自解压启动器（内嵌完整 app 负载）
├─ dist/
│  └─ EazyMarkdown-1.0.0-win-x64.exe
├─ Assets/
│  ├─ EazyMarkdown.svg          # 应用图标 SVG 源文件
│  ├─ EazyMarkdown.ico          # 16/24/32/48/64/128/256 多尺寸图标
│  ├─ icon-256.png              # 透明 PNG 预览
│  ├─ Localization.json         # 四语言 UI 文案
│  └─ PrivacyPolicy.html        # 四语言隐私政策
└─ tools/
   ├─ render-icon.ps1           # SVG → PNG → 多尺寸 ICO
   └─ package-single-exe.ps1    # 生成单文件自解压 EXE
```

---

## NuGet 依赖

```xml
<PackageReference Include="Microsoft.WindowsAppSDK" Version="1.7.260224002" />
<PackageReference Include="Microsoft.Windows.SDK.BuildTools" Version="10.0.26100.9457" />
<PackageReference Include="Markdig" Version="0.41.3" />
```

WebView2 由 Windows App SDK / Edge WebView2 Runtime 提供。Windows 10 / 11 通常已安装；若缺失，应用会显示错误提示而不是崩溃。

---

## 构建与运行

要求：

- Windows 10 1809+ / Windows 11
- .NET 8 SDK
- x64（项目默认 `win-x64`；ARM64 请改 `PlatformTarget` / `RuntimeIdentifier`）
- Microsoft Edge WebView2 Runtime

### 普通文件夹版

```powershell
dotnet restore
dotnet build .\EazyMarkdown.csproj -c Release -p:Platform=x64
```

运行：

```powershell
.\bin\x64\Release\net8.0-windows10.0.19041.0\win-x64\EazyMarkdown.exe
```

`WindowsPackageType=None` + `WindowsAppSDKSelfContained=true`，因此是免安装 Win32 应用，不依赖 MSIX 包。

### 单 EXE 文件

已生成：

```text
dist\EazyMarkdown-1.0.0-win-x64.exe
```

重新打包：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\package-single-exe.ps1
```

单文件版是一个自解压启动器：

1. 完整便携版应用以 ZIP 负载内嵌在启动器 EXE 中；
2. 首次运行解压到 `%LOCALAPPDATA%\EazyMarkdown\app-1.0.0-<payload-hash>`；
3. 随后启动 `EazyMarkdown.exe`，并带上 Windows App SDK 运行时目录；
4. 后续启动直接复用已解压目录，不会重复解压。

可选便携覆盖：设置环境变量 `EAZYMARKDOWN_HOME` 可改变解压根目录。启动器本身是 .NET 8 self-contained + trimmed 单文件，目标机不需要安装 .NET；WinUI 3 的运行时随负载一起分发。

---

## 卡片 → Markdown 映射

| 画块 | 规则 |
| --- | --- |
| 文字块，字号 ≥ 28 | `# 标题` |
| 文字块，字号 22–27 | `## 二级标题` |
| 文字块，字号 < 22 且 X > 40 | `> 引用` |
| 文字块，字号 < 22 且 X ≤ 40 | 普通段落 |
| 图标块 | `> **✨ 标题**` + 可选说明引用 |
| 思维导图 | ` ```mindmap ` 围栏 + 2 空格缩进树；预览用 CSS 树渲染 |
| 代码块 | 带语言标记的 fenced code block |
| 清单块 | `**标题**` + GitHub task list |
| 分割线 | `---` |

所有画块按 Canvas Y 升序（视觉从上到下）输出，块与块之间空一行。

---

### 多语言界面

- 软件界面支持 **简体中文 / 繁體中文 / English / Español**。
- 在 `设置与隐私 → 语言` 中选择；切换后应用会自动重启并应用新语言。
- 语言选择会保存在 `%LOCALAPPDATA%\EazyMarkdown\language.txt`。
- 独立隐私政策文件也支持四种语言：[`Assets/PrivacyPolicy.html`](Assets/PrivacyPolicy.html)。

### 隐私与自启动

- 应用内 `设置与隐私` 提供当前语言的隐私摘要，并可打开完整多语言政策文件；
- 独立多语言政策文件：[`Assets/PrivacyPolicy.html`](Assets/PrivacyPolicy.html)，支持 **简体中文 / 繁體中文 / English / Español**，右上角切换语言，选择会记忆在浏览器本地；
- 单文件版首次启动解压到 `%LOCALAPPDATA%\EazyMarkdown`，只涉及本地运行文件；
- 开机自启动优先使用 `HKCU\...\Run`，失败自动回退到启动文件夹快捷方式。

### 图标

编辑 `Assets/EazyMarkdown.svg` 后重新生成 ICO：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\tools\render-icon.ps1
```

脚本使用无头 Microsoft Edge 渲染透明 PNG，再通过 Pillow 合成 16/24/32/48/64/128/256 像素的 ICO。

---

## 设计说明与边界

- 这是本地原型：画布内容默认不持久化，关闭应用即释放；隐私协议已明确说明。
- 思维导图的 ` ```mindmap ` 是 EazyMarkdown 的预览扩展；普通 Markdown 阅读器会把它当普通代码块显示，内容仍然可读。
- WebView2 关闭脚本执行，Markdig 禁用原始 HTML，预览侧还设置了 CSP；避免卡片文字注入脚本。
- 开机自启动默认关闭，优先写当前用户注册表，失败时回退到启动文件夹快捷方式，可随时关闭。
- 默认目标为 x64 免安装桌面应用；未加入 MSIX 打包与代码签名。
- 二级窗口与主窗口共享内存快照；本原型不提供跨设备同步或云端保存。

---

## Microsoft Store EXE 安装器填写参考

单文件版启动器同时支持静默安装：

```powershell
EazyMarkdown-1.0.0-win-x64.exe /S
```

静默安装会解压到 `%LOCALAPPDATA%\EazyMarkdown\app-1.0.0-<payload-hash>`，创建开始菜单快捷方式和当前用户的卸载项，不启动 UI。普通双击仍然直接启动应用。

| 字段 | 建议值 |
| --- | --- |
| 架构 | **x64** |
| 应用类型 | **EXE** |
| 安装参数 | `/S` |
| 语言 | **简体中文、繁體中文、English、Español**（4 种，不要选 7 种） |
| 包 URL | `https://raw.githubusercontent.com/chenofchina/EazyMarkdown/adeac3c4cc189af1f2597d3e6696477690f56e59/download/1.0.0/EazyMarkdown-1.0.0-win-x64.exe` |
| 安装程序处理文档 URL | `https://github.com/chenofchina/EazyMarkdown/blob/main/README.md` |

静默安装返回码：

| 场景 | 返回值 |
| --- | --- |
| 用户取消 | `1223` |
| 应用已存在 | `1638`（ERROR_PRODUCT_VERSION） |
| 安装进行中 | `1618` |
| 磁盘空间已满 | `112` |
| 需要重启 | `3010` |
| 网络故障 | `12029` |
| 因安全策略拒绝 | `1260` |
| 安装成功 | `0` |
| 其他安装失败 | `1` |

商店包 URL 使用 GitHub Raw 的固定 commit 直链（没有 302）：`https://raw.githubusercontent.com/chenofchina/EazyMarkdown/adeac3c4cc189af1f2597d3e6696477690f56e59/download/1.0.0/EazyMarkdown-1.0.0-win-x64.exe`。  
隐私政策 Pages 地址：`https://chenofchina.github.io/EazyMarkdown/Assets/PrivacyPolicy.html`。

> 返回码必须在整个表单内唯一：`0` 只表示安装成功；`1638` 只表示应用/版本已存在。不要把“应用已存在”也填成 `0`。

---

开发者：**Maoge Dev**  
EazyMarkdown 1.0.0 · WinUI 3 / Windows App SDK