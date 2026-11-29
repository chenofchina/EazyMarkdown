using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Markdig;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.Web.WebView2.Core;
using Microsoft.Win32;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;
using Windows.Graphics;
using Windows.UI;
using Windows.UI.ViewManagement;
using Line = Microsoft.UI.Xaml.Shapes.Line;

namespace EazyMarkdown;

public sealed partial class MainWindow : Window
{
    private const string EmptyCardText = "（空文字块）";
    private const double MinFontSize = 10.0;
    private const double MaxFontSize = 72.0;
    private const double QuoteIndentThreshold = 40.0;
    private const string StartupRegistryKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupValueName = "EazyMarkdown";
    private const string StartupShortcutName = "EazyMarkdown.lnk";
    private const string DeveloperName = "Maoge Dev";

    private const string PrivacyPolicyText = """
        EazyMarkdown 隐私协议
        生效日期：2026 年 11 月 29 日
        开发者：Maoge Dev
        适用版本：EazyMarkdown 1.0.0（Windows 桌面版）

        一、协议目的
        本协议说明 EazyMarkdown 如何处理你在使用本应用时产生的信息。EazyMarkdown 是一款本地优先的 Markdown 可视化编辑器，核心工作全部在你的设备上完成。

        二、本地优先的数据处理
        1. 画布中的文字、图标、思维导图、代码、清单及其他块内容，只保存在当前应用会话的内存中。
        2. Markdown 生成、Markdig 解析和 WebView2 预览均在本地完成，不会把画布内容上传到任何服务器。
        3. 本应用没有账号体系，不要求登录，不建立用户画像。

        三、我们不收集的信息
        我们不收集、不出售、不共享以下信息：
        1. 姓名、手机号、邮箱、住址、身份证件等身份信息；
        2. 通讯录、短信、通话记录、精确位置；
        3. 设备唯一标识、广告标识、使用时长、点击埋点；
        4. 画布内容、Markdown 文本、代码片段或思维导图结构；
        5. 剪贴板历史或输入法输入内容。

        四、本地存储
        1. 本原型默认不持久化画布内容；关闭应用后，当前画布会随会话结束而释放。
        2. 开机自启动优先写入当前用户注册表：HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run，值名为 EazyMarkdown。若系统策略拒绝注册表写入，则回退为“启动”文件夹中的 EazyMarkdown.lnk 快捷方式。
        3. 关闭开机自启动时，本应用会删除上述注册表值和启动快捷方式。
        4. 上述本地设置不会离开你的设备。

        五、剪贴板
        1. 当你点击“一键复制”时，应用会把对应内容写入 Windows 剪贴板。
        2. 剪贴板内容由 Windows 和你的其他应用共同管理；EazyMarkdown 不会读取、记录或上传剪贴板历史。
        3. 复制操作由你主动触发，不会在后台自动执行。

        六、WebView2 与网络访问
        1. 实时预览使用 Microsoft Edge WebView2 在本地渲染 HTML。
        2. 本应用向 WebView2 注入的内容不包含远程脚本，并默认关闭脚本执行。
        3. 如果 Markdown 中包含远程图片、链接或其他外部资源，WebView2 可能按渲染需要请求对应地址。此时目标网站可能接收到你的 IP 地址、浏览器标识和请求时间。是否插入这类内容由你决定。
        4. 应用本身不接入分析 SDK、广告 SDK 或远程配置服务。

        七、开机自启动
        1. 该功能默认关闭，只有在你主动开启后才写入当前用户启动项。
        2. 启动项仅用于在 Windows 登录后启动 EazyMarkdown。
        3. 你可以随时在“设置与隐私”中关闭，或通过 Windows 任务管理器停用该启动项。

        八、第三方组件
        本应用使用以下开源或系统组件：
        1. Markdig：将 Markdown 转换为 HTML，在本地运行；
        2. Microsoft Edge WebView2：本地渲染预览；
        3. Windows App SDK / WinUI 3：桌面界面框架。
        这些组件不包含由 Maoge Dev 配置的遥测或广告功能。第三方组件的独立隐私实践以其官方说明为准。

        九、儿童隐私
        本应用不面向儿童单独收集任何个人信息，也不提供社交、上传或公开分享功能。

        十、数据安全
        1. 本应用采用本地处理、最小权限和按需写入的原则。
        2. 画布内容不离开设备，因此不存在由本应用运营的云端数据副本。
        3. 请自行保护设备登录凭据和本地文件安全。

        十一、协议更新
        当功能、数据实践或法律要求发生变化时，本协议可能更新。更新后的文本会随应用版本发布，并在本页面标注新的生效日期。

        十二、联系开发者
        开发者：Maoge Dev
        如对本协议或数据处理方式有疑问，请通过 EazyMarkdown 的发布页面联系开发者。

        十三、你的选择
        你可以随时：
        1. 不添加任何内容，或关闭应用；
        2. 关闭开机自启动；
        3. 不触发复制操作；
        4. 不插入远程图片或外链；
        5. 通过 Windows 卸载入口移除本应用。
        """;

    private static readonly string[] IconChoices =
    {
        "✨", "🚀", "💡", "🎯", "📌", "⚙️", "✅", "⚠️",
        "📚", "🧠", "🔥", "❤️", "🛠️", "🧩", "🌈", "⭐",
    };

    // Markdig pipeline: advanced extensions for richer Markdown; raw HTML is
    // disabled so a text card can never inject markup into the preview.
    private static readonly MarkdownPipeline MarkdownPipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .DisableHtml()
        .Build();

    // Mind maps are emitted as a ```mindmap fence. We post-process that specific
    // block into a CSS tree after Markdig has escaped the content.
    private static readonly Regex MindMapCodeBlockRegex = new(
        """<pre><code class="language-mindmap">(?<code>.*?)</code></pre>""",
        RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);

    private readonly List<MarkdownCard> _cards = new();
    private readonly Dictionary<Guid, CardWindow> _cardWindows = new();
    private readonly DispatcherQueueTimer _previewTimer;
    private readonly DispatcherQueueTimer _inspectorTimer;
    private readonly SolidColorBrush _accentBrush;

    private MarkdownCard? _selectedCard;
    private string _currentMarkdown = string.Empty;
    private int _topZIndex;
    private int _cardSerial;
    private bool _webViewReady;
    private bool _webViewInitializationStarted;
    private bool _isInspectorVisible = true;
    private bool _isUpdatingInspector;
    private bool _isCompactMode;
    private bool _isSettingsDialogOpen;
    private bool _isUpdatingSettings;
    private bool _isApplyingFromCardWindow;
    private Thumb? _activeSplitter;
    private bool _activeHorizontalSplitter;
    private double _splitStartX;
    private double _splitStartY;
    private double _splitStartCanvasWidth;
    private double _splitStartSourceWidth;
    private double _splitStartInspectorWidth;
    private double _splitStartSourceHeight;
    private double _splitStartPreviewHeight;

    private TextBox? _inspectorPrimaryText;
    private TextBox? _inspectorBodyText;
    private TextBox? _inspectorLanguageBox;
    private TextBox? _inspectorMarkdownPreview;
    private ComboBox? _inspectorIconPicker;
    private NumberBox? _inspectorFontSizeBox;
    private NumberBox? _inspectorXBox;
    private NumberBox? _inspectorYBox;
    private Canvas? _mindMapCanvas;
    private TextBlock? _mindMapSelectionHint;
    private MarkdownCard? _mindMapEditingCard;
    private string? _selectedMindMapPath;
    private string? _mindMapLinkSourcePath;
    private Line? _mindMapLinkLine;
    private readonly Dictionary<string, FrameworkElement> _mindMapNodeViews = new();
    private readonly List<(Line Line, string ParentPath, string ChildPath)> _mindMapLinkViews = new();

    public MainWindow()
    {
        InitializeComponent();
        Localization.ApplyToVisualTree(RootGrid);

        Title = "EazyMarkdown";
        _accentBrush = new SolidColorBrush(GetSystemAccentColor());

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        _previewTimer = DispatcherQueue.CreateTimer();
        _previewTimer.Interval = TimeSpan.FromMilliseconds(140);
        _previewTimer.IsRepeating = false;
        _previewTimer.Tick += (_, _) => RenderPreviewNow();

        _inspectorTimer = DispatcherQueue.CreateTimer();
        _inspectorTimer.Interval = TimeSpan.FromMilliseconds(110);
        _inspectorTimer.IsRepeating = false;
        _inspectorTimer.Tick += (_, _) => ApplyInspectorToSelectedCard();

        PreviewWebView.NavigationCompleted += OnPreviewNavigationCompleted;
        RootGrid.ActualThemeChanged += OnActualThemeChanged;
        Closed += OnMainWindowClosed;
        AttachSplitterHandlers();

        TryApplyBackdrop();
        ConfigureWindow();
        TryCustomizeTitleBar();
        UpdateThemeButton();
        UpdateInspectorToggleContent();
        UpdateCompactModeButton();
        UpdateChrome();
    }

    // ---------------------------------------------------------------------
    // Window / WebView2 lifecycle
    // ---------------------------------------------------------------------

    private void TryApplyBackdrop()
    {
        try
        {
            SystemBackdrop = new MicaBackdrop { Kind = MicaKind.Base };
        }
        catch
        {
            try
            {
                SystemBackdrop = new DesktopAcrylicBackdrop();
            }
            catch
            {
                // The app remains fully usable with a plain window background.
            }
        }
    }

    private void ConfigureWindow()
    {
        try
        {
            var appWindow = AppWindow;
            var area = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Nearest);
            var width = Math.Clamp((int)(area.WorkArea.Width * 0.9), 1100, 1600);
            var height = Math.Clamp((int)(area.WorkArea.Height * 0.9), 700, 1000);

            appWindow.Resize(new SizeInt32(width, height));
            appWindow.Move(new PointInt32(
                area.WorkArea.X + (area.WorkArea.Width - width) / 2,
                area.WorkArea.Y + (area.WorkArea.Height - height) / 2));

            var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "EazyMarkdown.ico");
            if (File.Exists(iconPath))
            {
                appWindow.SetIcon(iconPath);
            }
        }
        catch
        {
            // Some windowing environments cannot report a display area; use defaults.
        }
    }

    private void TryCustomizeTitleBar()
    {
        try
        {
            var titleBar = AppWindow.TitleBar;
            var dark = RootGrid.ActualTheme == ElementTheme.Dark;
            var foreground = dark
                ? Color.FromArgb(255, 246, 246, 246)
                : Color.FromArgb(255, 32, 32, 32);

            titleBar.ButtonBackgroundColor = Colors.Transparent;
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            titleBar.ButtonHoverBackgroundColor = dark
                ? Color.FromArgb(40, 255, 255, 255)
                : Color.FromArgb(24, 0, 0, 0);
            titleBar.ButtonPressedBackgroundColor = dark
                ? Color.FromArgb(64, 255, 255, 255)
                : Color.FromArgb(40, 0, 0, 0);
            titleBar.ButtonForegroundColor = foreground;
            titleBar.ButtonHoverForegroundColor = foreground;
            titleBar.ButtonInactiveForegroundColor = dark
                ? Color.FromArgb(140, 255, 255, 255)
                : Color.FromArgb(140, 0, 0, 0);
        }
        catch
        {
            // Custom caption colors are optional on older Windows versions.
        }
    }

    private async void OnRootGridLoaded(object sender, RoutedEventArgs e)
    {
        if (_webViewInitializationStarted)
        {
            return;
        }

        _webViewInitializationStarted = true;
        await InitializeWebViewAsync();
        Localization.ApplyToVisualTree(RootGrid);
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            // WinUI 3 initializes WebView2 asynchronously. Never call NavigateToString
            // before EnsureCoreWebView2Async has completed.
            await PreviewWebView.EnsureCoreWebView2Async();

            if (PreviewWebView.CoreWebView2 is null)
            {
                throw new InvalidOperationException("WebView2 CoreWebView2 初始化返回空值。");
            }

            var settings = PreviewWebView.CoreWebView2.Settings;
            settings.IsScriptEnabled = false;
            settings.IsWebMessageEnabled = false;
            settings.AreDefaultScriptDialogsEnabled = false;
            settings.AreDevToolsEnabled = false;
            settings.IsStatusBarEnabled = false;
            settings.AreDefaultContextMenusEnabled = true;

            _webViewReady = true;
            PreviewLoadingRing.IsActive = false;
            PreviewLoadingOverlay.Visibility = Visibility.Collapsed;
            PreviewStatusText.Text = Localization.T("WebView2 · 实时");
            RenderPreviewNow();
        }
        catch (Exception ex)
        {
            _webViewReady = false;
            PreviewLoadingRing.IsActive = false;
            PreviewLoadingRing.Visibility = Visibility.Collapsed;
            PreviewOverlayText.Text = Localization.T("预览初始化失败") + "\n" + ex.Message;
            PreviewStatusText.Text = Localization.T("WebView2 · 不可用");
            ShowError(Localization.T("无法初始化 WebView2"), ex.Message);
        }
    }

    private void OnPreviewNavigationCompleted(
        WebView2 sender,
        CoreWebView2NavigationCompletedEventArgs args)
    {
        if (!args.IsSuccess)
        {
            PreviewStatusText.Text = Localization.T("预览渲染失败");
            ShowError(
                Localization.T("预览渲染失败"),
                Localization.F("WebView2 错误状态：{0}", args.WebErrorStatus));
            return;
        }

        PreviewStatusText.Text = Localization.T("WebView2 · 实时");
    }

    private void RenderPreviewNow()
    {
        if (!_webViewReady || PreviewWebView.CoreWebView2 is null)
        {
            return;
        }

        try
        {
            var html = BuildPreviewHtml(_currentMarkdown, GetPreviewTheme());
            PreviewWebView.NavigateToString(html);
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("无法更新预览"), ex.Message);
        }
    }

    private void QueuePreviewUpdate(bool immediate = false)
    {
        if (!_webViewReady)
        {
            // The Loaded handler renders the current Markdown after initialization.
            return;
        }

        _previewTimer.Stop();

        if (immediate)
        {
            RenderPreviewNow();
        }
        else
        {
            _previewTimer.Start();
        }
    }

    // ---------------------------------------------------------------------
    // Card creation
    // ---------------------------------------------------------------------

    private void OnAddCardClick(object sender, RoutedEventArgs e)
    {
        AddCard(BlockKind.Text);
    }

    private void OnPaletteBlockClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string tag } && Enum.TryParse<BlockKind>(tag, out var kind))
        {
            AddCard(kind);
        }
    }

    private void AddCard(BlockKind kind)
    {
        try
        {
            var isCode = kind == BlockKind.Code;
            var isDivider = kind == BlockKind.Divider;

            var border = new Border
            {
                Width = isCode ? 410 : kind == BlockKind.MindMap ? 430 : isDivider ? 300 : 330,
                MinHeight = isDivider ? 46 : 70,
                Padding = new Thickness(18, 14, 18, 14),
                CornerRadius = new CornerRadius(12),
                BorderThickness = new Thickness(2),
                Background = CreateCardBackgroundBrush(),
                BorderBrush = CreateDefaultCardBorderBrush(),
                ManipulationMode = ManipulationModes.TranslateX
                    | ManipulationModes.TranslateY
                    | ManipulationModes.Scale,
                Shadow = new ThemeShadow(),
                Translation = new Vector3(0, 0, 0),
            };

            var card = CreateCardModel(border, kind);
            border.Tag = card;

            RefreshCardContent(card);

            border.ManipulationStarted += OnCardManipulationStarted;
            border.ManipulationDelta += OnCardManipulationDelta;
            border.ManipulationCompleted += OnCardManipulationCompleted;
            border.Tapped += OnCardTapped;
            border.DoubleTapped += OnCardDoubleTapped;
            border.PointerWheelChanged += OnCardPointerWheelChanged;

            // New text cards start at X=24 so 16px text is a normal paragraph.
            // Drag right past 40px to turn it into a blockquote; drag vertically
            // to control document order.
            var cascade = (_cardSerial++ % 6) * 24.0;
            var left = 24.0;
            var top = Math.Max(32.0, CardScrollViewer.VerticalOffset + 32.0 + cascade);

            Canvas.SetLeft(border, left);
            Canvas.SetTop(border, top);
            Canvas.SetZIndex(border, ++_topZIndex);

            _cards.Add(card);
            CardCanvas.Children.Add(border);

            SelectCard(card);
            EnsureCanvasExtent(card);
            UpdateMarkdown();
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("添加画块失败"), ex.Message);
        }
    }

    private static MarkdownCard CreateCardModel(Border border, BlockKind kind)
    {
        var card = new MarkdownCard(border)
        {
            Kind = kind,
            FontSize = 16.0,
        };

        switch (kind)
        {
            case BlockKind.Text:
                card.Text = Localization.T("双击编辑文字");
                break;

            case BlockKind.Icon:
                card.Icon = "✨";
                card.Text = Localization.T("图标卡片");
                card.Secondary = Localization.T("双击编辑图标、标题与说明");
                break;

            case BlockKind.MindMap:
                card.Text = string.Join(
                    "\n",
                    Localization.T("中心主题"),
                    "  " + Localization.T("卡片编辑"),
                    "  " + Localization.T("高维画块"),
                    "    " + Localization.T("图标"),
                    "    " + Localization.T("代码"),
                    "  " + Localization.T("实时预览"));
                break;

            case BlockKind.Code:
                card.Language = "csharp";
                card.Text = Localization.T("// 双击编辑代码") +
                            "\nConsole.WriteLine(\"Hello, EazyMarkdown!\");";
                break;

            case BlockKind.Checklist:
                card.Text = Localization.T("任务清单");
                card.Items.Add(new ChecklistItem(Localization.T("拖拽卡片"), true));
                card.Items.Add(new ChecklistItem(Localization.T("双击编辑"), false));
                card.Items.Add(new ChecklistItem(Localization.T("新增高维画块"), false));
                break;

            case BlockKind.Divider:
                break;
        }

        return card;
    }

    // ---------------------------------------------------------------------
    // Card interaction
    // ---------------------------------------------------------------------

    private void OnCardManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
    {
        if (GetCard(sender) is not { } card)
        {
            return;
        }

        SelectCard(card);
        card.DragStartLeft = GetCanvasLeft(card.Container);
        card.DragStartTop = GetCanvasTop(card.Container);
        card.DragStartFontSize = card.FontSize;
        e.Handled = true;
    }

    private void OnCardManipulationDelta(object sender, ManipulationDeltaRoutedEventArgs e)
    {
        if (GetCard(sender) is not { } card)
        {
            return;
        }

        var left = Math.Max(0, card.DragStartLeft + e.Cumulative.Translation.X);
        var top = Math.Max(0, card.DragStartTop + e.Cumulative.Translation.Y);
        Canvas.SetLeft(card.Container, left);
        Canvas.SetTop(card.Container, top);

        // Pinch / touchpad scale updates the real FontSize. For text cards this
        // also changes heading semantics; other block kinds scale their visuals.
        var scale = e.Cumulative.Scale;
        if (scale > 0.01 && Math.Abs(scale - 1.0) > 0.002)
        {
            SetCardFontSize(card, card.DragStartFontSize * scale);
        }

        e.Handled = true;
    }

    private void OnCardManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
    {
        if (GetCard(sender) is not { } card)
        {
            return;
        }

        EnsureCanvasExtent(card);
        SyncInspectorFromCard(card);
        UpdateChrome();
        UpdateMarkdown();
        e.Handled = true;
    }

    private void OnCardPointerWheelChanged(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not Border border || border.Tag is not MarkdownCard card)
        {
            return;
        }

        var delta = e.GetCurrentPoint(border).Properties.MouseWheelDelta;
        if (delta == 0)
        {
            return;
        }

        SelectCard(card);
        var factor = delta > 0 ? 1.08 : 1.0 / 1.08;
        SetCardFontSize(card, card.FontSize * factor);
        EnsureCanvasExtent(card);
        SyncInspectorFromCard(card);
        UpdateChrome();
        UpdateMarkdown();

        // Keep the ScrollViewer still while the pointer is over a card.
        e.Handled = true;
    }

    private void OnCardTapped(object sender, TappedRoutedEventArgs e)
    {
        if (GetCard(sender) is not { } card)
        {
            return;
        }

        SelectCard(card);
        e.Handled = true;
    }

private void OnCardDoubleTapped(object sender, DoubleTappedRoutedEventArgs e)
    {
        e.Handled = true;

        if (GetCard(sender) is not { } card || card.Kind == BlockKind.Divider)
        {
            return;
        }

        SelectCard(card);
        SetInspectorVisible(true);
        FocusInspectorPrimary();
    }

    // ---------------------------------------------------------------------
    // Inspector: full, live editing for the selected block
    // ---------------------------------------------------------------------

    private void OnToggleInspectorClick(object sender, RoutedEventArgs e)
    {
        SetInspectorVisible(!_isInspectorVisible);
    }

    private void SetInspectorVisible(bool visible)
    {
        _isInspectorVisible = visible;
        InspectorBorder.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        SourceInspectorSplitter.Visibility = visible && !_isCompactMode
            ? Visibility.Visible
            : Visibility.Collapsed;
        InspectorColumn.Width = visible ? new GridLength(320) : new GridLength(0);
        UpdateInspectorToggleContent();
    }

    private void UpdateInspectorToggleContent()
    {
        InspectorToggleButton.Content = _isInspectorVisible
            ? Localization.T("隐藏属性")
            : Localization.T("属性栏");
    }

    private void FocusInspectorPrimary()
    {
        if (!_isInspectorVisible)
        {
            SetInspectorVisible(true);
        }

        DispatcherQueue.TryEnqueue(() =>
        {
            Control? target = _inspectorPrimaryText;
            target ??= _inspectorIconPicker;
            target?.Focus(FocusState.Programmatic);
        });
    }

    private void RebuildInspector(MarkdownCard? card, string? selectedMindMapPath = null)
    {
        _inspectorTimer.Stop();
        _isUpdatingInspector = true;

        InspectorEditorPanel.Children.Clear();
        _inspectorPrimaryText = null;
        _inspectorBodyText = null;
        _inspectorLanguageBox = null;
        _inspectorMarkdownPreview = null;
        _inspectorIconPicker = null;
        _inspectorFontSizeBox = null;
        _inspectorXBox = null;
        _inspectorYBox = null;
        _mindMapCanvas = null;
        _mindMapSelectionHint = null;
        _selectedMindMapPath = selectedMindMapPath;
        _mindMapNodeViews.Clear();
        _mindMapLinkViews.Clear();
        _mindMapLinkLine = null;
        _mindMapLinkSourcePath = null;

        if (card is null)
        {
            InspectorEmptyState.Visibility = Visibility.Visible;
            InspectorEditorPanel.Visibility = Visibility.Collapsed;
            InspectorMetaText.Text = Localization.T("未选择画块");
            _isUpdatingInspector = false;
            return;
        }

        InspectorEmptyState.Visibility = Visibility.Collapsed;
        InspectorEditorPanel.Visibility = Visibility.Visible;
        InspectorMetaText.Text = Localization.F("{0} · 可直接编辑全部属性", GetKindLabel(card.Kind));

        _inspectorFontSizeBox = new NumberBox
        {
            Minimum = MinFontSize,
            Maximum = MaxFontSize,
            SmallChange = 1,
            Value = Math.Round(card.FontSize, 1),
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        _inspectorFontSizeBox.ValueChanged += OnInspectorNumberChanged;
        AddInspectorSection("字号", _inspectorFontSizeBox);

        var positionGrid = new Grid { ColumnSpacing = 8 };
        positionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        positionGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        _inspectorXBox = new NumberBox
        {
            Minimum = 0,
            Maximum = 20000,
            SmallChange = 1,
            Value = GetCanvasLeft(card.Container),
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        _inspectorXBox.ValueChanged += OnInspectorNumberChanged;
        positionGrid.Children.Add(_inspectorXBox);

        _inspectorYBox = new NumberBox
        {
            Minimum = 0,
            Maximum = 20000,
            SmallChange = 1,
            Value = GetCanvasTop(card.Container),
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        _inspectorYBox.ValueChanged += OnInspectorNumberChanged;
        Grid.SetColumn(_inspectorYBox, 1);
        positionGrid.Children.Add(_inspectorYBox);

        AddInspectorSection("画布位置  X / Y", positionGrid);
        AddInspectorHint("位置会参与 Markdown 生成：普通文字 X > 40 会自动变成引用。");

        switch (card.Kind)
        {
            case BlockKind.Text:
                _inspectorPrimaryText = CreateInspectorEditor(card.Text, 250, wrap: true, monospace: false);
                _inspectorPrimaryText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("全部文字", _inspectorPrimaryText);
                AddInspectorHint("整个正文都可以在侧栏直接修改；双击画布块会把焦点送到这里。");
                break;

            case BlockKind.Icon:
                _inspectorIconPicker = new ComboBox
                {
                    ItemsSource = IconChoices,
                    SelectedItem = IconChoices.Contains(card.Icon) ? card.Icon : IconChoices[0],
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                };
                _inspectorIconPicker.SelectionChanged += OnInspectorSelectionChanged;
                AddInspectorSection("图标", _inspectorIconPicker);

                _inspectorPrimaryText = CreateInspectorEditor(card.Text, 44, wrap: true, monospace: false);
                _inspectorPrimaryText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("标题", _inspectorPrimaryText);

                _inspectorBodyText = CreateInspectorEditor(card.Secondary, 130, wrap: true, monospace: false);
                _inspectorBodyText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("说明", _inspectorBodyText);
                break;

            case BlockKind.MindMap:
                _inspectorPrimaryText = CreateInspectorEditor(card.Text, 220, wrap: false, monospace: true);
                _inspectorPrimaryText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("完整思维导图", _inspectorPrimaryText);
                AddInspectorSection("图形编辑", BuildMindMapGraphEditor(card));
                AddInspectorHint("拖动节点自由排布；拖节点右侧圆点拉线到另一节点即可改父级；点选节点后可添加或删除。");
                break;

            case BlockKind.Code:
                _inspectorLanguageBox = new TextBox
                {
                    Text = card.Language,
                    PlaceholderText = "csharp / python / json",
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                };
                _inspectorLanguageBox.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("语言", _inspectorLanguageBox);

                _inspectorPrimaryText = CreateInspectorEditor(card.Text, 300, wrap: false, monospace: true);
                _inspectorPrimaryText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("完整代码", _inspectorPrimaryText);

                var copyCodeButton = new Button
                {
                    Content = "一键复制代码",
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                };
                copyCodeButton.Click += (_, _) =>
                    CopyTextToClipboard(_inspectorPrimaryText?.Text ?? card.Text, Localization.T("代码已复制到剪贴板"));
                InspectorEditorPanel.Children.Add(copyCodeButton);
                break;

            case BlockKind.Checklist:
                _inspectorPrimaryText = CreateInspectorEditor(card.Text, 44, wrap: true, monospace: false);
                _inspectorPrimaryText.TextChanged += OnInspectorTextChanged;
                AddInspectorSection("标题", _inspectorPrimaryText);
                AddInspectorSection(
                    Localization.F(
                        "清单条目 · {0}/{1} 完成",
                        card.Items.Count(item => item.IsDone),
                        card.Items.Count),
                    BuildChecklistEditor(card));
                AddInspectorHint("勾选即完成；文字、增删改都会实时同步到画布与 Markdown。");
                break;

            case BlockKind.Divider:
                AddInspectorHint("分割线在 Markdown 中固定输出 ---。可以调整字号、位置，或直接删除。");
                break;
        }

        _inspectorMarkdownPreview = new TextBox
        {
            Text = BuildMarkdownBlock(card).TrimEnd(),
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.NoWrap,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 11.5,
            MinHeight = 80,
            MaxHeight = 180,
            IsSpellCheckEnabled = false,
            IsTextPredictionEnabled = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(_inspectorMarkdownPreview, ScrollBarVisibility.Auto);
        ScrollViewer.SetVerticalScrollBarVisibility(_inspectorMarkdownPreview, ScrollBarVisibility.Auto);
        AddInspectorSection("生成的 Markdown", _inspectorMarkdownPreview);

        var openWindowButton = new Button
        {
            Content = "在二级窗口中放大",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 4, 0, 0),
        };
        openWindowButton.Click += (_, _) => OpenCardWindow(card);
        InspectorEditorPanel.Children.Add(openWindowButton);

        var deleteButton = new Button
        {
            Content = "删除这个画块",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 4, 0, 0),
        };
        deleteButton.Click += (_, _) => DeleteSelectedCard();
        InspectorEditorPanel.Children.Add(deleteButton);

        _isUpdatingInspector = false;
        Localization.ApplyToVisualTree(InspectorEditorPanel);
    }

private FrameworkElement BuildMindMapGraphEditor(MarkdownCard card)
    {
        var panel = new StackPanel { Spacing = 8 };

        var tools = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 6,
        };

        var addButton = new Button
        {
            Content = "＋ 子节点",
            Padding = new Thickness(8, 4, 8, 4),
            FontSize = 11,
            CornerRadius = new CornerRadius(7),
        };
        addButton.Click += (_, _) => AddMindMapChild(card);

        var deleteButton = new Button
        {
            Content = "删除节点",
            Padding = new Thickness(8, 4, 8, 4),
            FontSize = 11,
            CornerRadius = new CornerRadius(7),
        };
        deleteButton.Click += (_, _) => DeleteMindMapNode(card);

        var resetButton = new Button
        {
            Content = "重排",
            Padding = new Thickness(8, 4, 8, 4),
            FontSize = 11,
            CornerRadius = new CornerRadius(7),
        };
        resetButton.Click += (_, _) =>
        {
            card.MindMapPositions.Clear();
            RefreshMindMapCanvas(card);
        };

        tools.Children.Add(addButton);
        tools.Children.Add(deleteButton);
        tools.Children.Add(resetButton);
        panel.Children.Add(tools);

        var canvas = new Canvas
        {
            Width = 280,
            Height = 320,
            Background = new SolidColorBrush(Colors.Transparent),
        };
        canvas.PointerMoved += OnMindMapCanvasPointerMoved;
        canvas.PointerReleased += OnMindMapCanvasPointerReleased;
        canvas.PointerCaptureLost += OnMindMapCanvasPointerCaptureLost;

        _mindMapCanvas = canvas;
        var surface = new Border
        {
            Background = CreateCodeSurfaceBrush(),
            CornerRadius = new CornerRadius(10),
            Padding = new Thickness(0),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Child = canvas,
        };
        panel.Children.Add(surface);

        _mindMapSelectionHint = new TextBlock
        {
            Text = "点选一个节点，然后添加子节点或拖线改父级。",
            FontSize = 10.5,
            Opacity = 0.55,
            TextWrapping = TextWrapping.Wrap,
        };
        panel.Children.Add(_mindMapSelectionHint);

        _mindMapEditingCard = card;
        RefreshMindMapCanvas(card);
        return panel;
    }

    private void RefreshMindMapCanvas(MarkdownCard card, string? selectPath = null)
    {
        var canvas = _mindMapCanvas;
        if (canvas is null)
        {
            return;
        }

        _mindMapEditingCard = card;
        EndMindMapLink(canvas);
        canvas.Children.Clear();
        _mindMapNodeViews.Clear();
        _mindMapLinkViews.Clear();

        if (selectPath is not null)
        {
            _selectedMindMapPath = selectPath;
        }

        var roots = ParseMindMap(card.Text);
        if (_selectedMindMapPath is not null && FindMindMapNode(roots, _selectedMindMapPath) is null)
        {
            _selectedMindMapPath = null;
        }

        var flat = new List<(MindNode Node, string Path, int Depth)>();
        FlattenMindMap(roots, string.Empty, 0, flat);

        var row = 0;
        var maxBottom = 320.0;

        foreach (var entry in flat)
        {
            if (!card.MindMapPositions.TryGetValue(entry.Path, out var position))
            {
                var x = Math.Min(10 + entry.Depth * 18, 125);
                var y = 10 + row * 38;
                position = new Point(x, y);
                card.MindMapPositions[entry.Path] = position;
            }

            var view = BuildMindMapGraphNode(card, entry.Node, entry.Path, entry.Depth == 0);
            Canvas.SetLeft(view, position.X);
            Canvas.SetTop(view, position.Y);
            Canvas.SetZIndex(view, 2);
            canvas.Children.Add(view);
            _mindMapNodeViews[entry.Path] = view;

            view.SizeChanged += (_, _) => UpdateMindMapLines(canvas);
            maxBottom = Math.Max(maxBottom, position.Y + Math.Max(view.Height, 30));

            if (entry.Depth > 0)
            {
                var parentPath = entry.Path[..entry.Path.LastIndexOf('/')];
                var line = new Line
                {
                    Stroke = CreateTreeLineBrush(),
                    StrokeThickness = 1.7,
                };
                Canvas.SetZIndex(line, 1);
                canvas.Children.Add(line);
                _mindMapLinkViews.Add((line, parentPath, entry.Path));
            }

            row++;
        }

        canvas.Height = Math.Max(320, Math.Ceiling(maxBottom + 34));
        UpdateMindMapLines(canvas);

        if (_mindMapSelectionHint is not null)
        {
            var selectedNode = _selectedMindMapPath is null ? null : FindMindMapNode(roots, _selectedMindMapPath);
            _mindMapSelectionHint.Text = selectedNode is null
                ? flat.Count == 0
                    ? Localization.T("没有节点。点击「＋ 子节点」创建中心主题。")
                    : Localization.T("点选一个节点，然后添加子节点或拖线改父级。")
                : Localization.F("已选：{0}", selectedNode.Text);
        }
    }

    private FrameworkElement BuildMindMapGraphNode(
        MarkdownCard card,
        MindNode node,
        string path,
        bool isRoot)
    {
        var selected = string.Equals(_selectedMindMapPath, path, StringComparison.Ordinal);
        var text = new TextBlock
        {
            Text = node.Text,
            FontSize = 11.5,
            TextWrapping = TextWrapping.Wrap,
            MaxLines = 4,
            TextTrimming = TextTrimming.CharacterEllipsis,
            IsHitTestVisible = false,
        };

        var border = new Border
        {
            Width = 150,
            Padding = new Thickness(8, 5, 8, 5),
            CornerRadius = new CornerRadius(8),
            Background = isRoot ? _accentBrush : CreateMindMapNodeBrush(),
            BorderBrush = selected ? _accentBrush : CreateTreeLineBrush(),
            BorderThickness = new Thickness(selected ? 2 : 1),
            Child = text,
            IsHitTestVisible = false,
        };

        var handle = new Border
        {
            Width = 11,
            Height = 11,
            CornerRadius = new CornerRadius(5.5),
            Background = _accentBrush,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, -5, 0),
        };
        ToolTipService.SetToolTip(handle, Localization.T("从这里拖线到另一个节点，建立父子关系"));
        handle.PointerPressed += (_, e) => BeginMindMapLink(card, path, e);
        handle.ManipulationMode = ManipulationModes.None;

        var host = new Grid { Width = 150, Background = new SolidColorBrush(Colors.Transparent) };
        host.Children.Add(border);
        host.Children.Add(handle);
        host.ManipulationMode = ManipulationModes.TranslateX | ManipulationModes.TranslateY;

        var startLeft = 0.0;
        var startTop = 0.0;

        host.ManipulationStarted += (_, e) =>
        {
            _selectedMindMapPath = path;
            startLeft = Canvas.GetLeft(host);
            startTop = Canvas.GetTop(host);
            e.Handled = true;
        };

        host.ManipulationDelta += (_, e) =>
        {
            var canvas = _mindMapCanvas;
            if (canvas is null)
            {
                return;
            }

            var maxX = Math.Max(0, canvas.Width - host.ActualWidth);
            var maxY = Math.Max(0, canvas.Height - host.ActualHeight);
            var newLeft = Math.Clamp(startLeft + e.Cumulative.Translation.X, 0, maxX);
            var newTop = Math.Clamp(startTop + e.Cumulative.Translation.Y, 0, maxY);

            Canvas.SetLeft(host, newLeft);
            Canvas.SetTop(host, newTop);
            card.MindMapPositions[path] = new Point(newLeft, newTop);
            UpdateMindMapLines(canvas);
            e.Handled = true;
        };

        host.ManipulationCompleted += (_, e) =>
        {
            var canvas = _mindMapCanvas;
            if (canvas is not null)
            {
                card.MindMapPositions[path] = new Point(Canvas.GetLeft(host), Canvas.GetTop(host));
                UpdateMindMapLines(canvas);
            }

            RefreshMindMapCanvas(card, path);
            e.Handled = true;
        };

        host.Tapped += (_, e) =>
        {
            _selectedMindMapPath = path;
            RefreshMindMapCanvas(card, path);
            e.Handled = true;
        };

        return host;
    }

    private void BeginMindMapLink(MarkdownCard card, string path, PointerRoutedEventArgs e)
    {
        var canvas = _mindMapCanvas;
        if (canvas is null || !_mindMapNodeViews.TryGetValue(path, out var sourceView))
        {
            return;
        }

        _mindMapEditingCard = card;
        _mindMapLinkSourcePath = path;

        var startX = Canvas.GetLeft(sourceView) + GetElementWidth(sourceView);
        var startY = Canvas.GetTop(sourceView) + GetElementHeight(sourceView) / 2;
        var point = e.GetCurrentPoint(canvas).Position;

        _mindMapLinkLine = new Line
        {
            X1 = startX,
            Y1 = startY,
            X2 = point.X,
            Y2 = point.Y,
            Stroke = _accentBrush,
            StrokeThickness = 2,
            StrokeDashArray = new DoubleCollection { 4, 3 },
        };
        Canvas.SetZIndex(_mindMapLinkLine, 10);
        canvas.Children.Add(_mindMapLinkLine);
        canvas.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void OnMindMapCanvasPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_mindMapLinkLine is null || _mindMapCanvas is null)
        {
            return;
        }

        var point = e.GetCurrentPoint(_mindMapCanvas).Position;
        _mindMapLinkLine.X2 = point.X;
        _mindMapLinkLine.Y2 = point.Y;
        e.Handled = true;
    }

    private void OnMindMapCanvasPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        var canvas = _mindMapCanvas;
        if (canvas is null || _mindMapLinkLine is null)
        {
            return;
        }

        var point = e.GetCurrentPoint(canvas).Position;
        var sourcePath = _mindMapLinkSourcePath;
        var targetPath = FindMindMapNodeAt(point);

        EndMindMapLink(canvas);

        if (_mindMapEditingCard is { } card &&
            sourcePath is not null &&
            targetPath is not null)
        {
            ReparentMindMapNode(card, sourcePath, targetPath);
        }

        e.Handled = true;
    }

    private void OnMindMapCanvasPointerCaptureLost(object sender, PointerRoutedEventArgs e)
    {
        if (_mindMapCanvas is not null)
        {
            EndMindMapLink(_mindMapCanvas);
        }
    }

    private void EndMindMapLink(Canvas canvas)
    {
        if (_mindMapLinkLine is not null)
        {
            canvas.Children.Remove(_mindMapLinkLine);
        }

        _mindMapLinkLine = null;
        _mindMapLinkSourcePath = null;
    }

    private string? FindMindMapNodeAt(Point point)
    {
        foreach (var pair in _mindMapNodeViews)
        {
            var view = pair.Value;
            var left = Canvas.GetLeft(view);
            var top = Canvas.GetTop(view);
            var width = GetElementWidth(view);
            var height = GetElementHeight(view);

            if (point.X >= left && point.X <= left + width &&
                point.Y >= top && point.Y <= top + height)
            {
                return pair.Key;
            }
        }

        return null;
    }

    private static double GetElementWidth(FrameworkElement element)
    {
        return element.ActualWidth > 0 ? element.ActualWidth : element.Width;
    }

    private static double GetElementHeight(FrameworkElement element)
    {
        return element.ActualHeight > 0 ? element.ActualHeight : 30;
    }


    private void UpdateMindMapLines(Canvas canvas)
    {
        foreach (var link in _mindMapLinkViews)
        {
            if (!_mindMapNodeViews.TryGetValue(link.ParentPath, out var parent) ||
                !_mindMapNodeViews.TryGetValue(link.ChildPath, out var child))
            {
                continue;
            }

            var parentLeft = Canvas.GetLeft(parent);
            var parentTop = Canvas.GetTop(parent);
            var childLeft = Canvas.GetLeft(child);
            var childTop = Canvas.GetTop(child);

            link.Line.X1 = parentLeft + GetElementWidth(parent);
            link.Line.Y1 = parentTop + GetElementHeight(parent) / 2;
            link.Line.X2 = childLeft;
            link.Line.Y2 = childTop + GetElementHeight(child) / 2;
        }
    }

    private void AddMindMapChild(MarkdownCard card)
    {
        var roots = ParseMindMap(card.Text);
        var path = _selectedMindMapPath;
        var parent = FindMindMapNode(roots, path);

        if (parent is null)
        {
            if (roots.Count == 0)
            {
                roots.Add(new MindNode("中心主题"));
                path = "0";
            }
            else
            {
                path = "0";
            }

            parent = roots[0];
        }

        parent.Children.Add(new MindNode(Localization.T("新节点")));
        var newPath = (path ?? "0") + "/" + (parent.Children.Count - 1);
        ApplyMindMapSource(card, SerializeMindMap(roots), newPath);
    }

    private void DeleteMindMapNode(MarkdownCard card)
    {
        if (_selectedMindMapPath is null)
        {
            return;
        }

        var path = _selectedMindMapPath;
        var roots = ParseMindMap(card.Text);
        if (!RemoveMindMapNode(roots, path, out _))
        {
            return;
        }

        var parentPath = path.Contains('/') ? path[..path.LastIndexOf('/')] : null;
        ApplyMindMapSource(card, SerializeMindMap(roots), parentPath);
    }

    private void ReparentMindMapNode(MarkdownCard card, string sourcePath, string targetPath)
    {
        if (string.Equals(sourcePath, targetPath, StringComparison.Ordinal) ||
            targetPath.StartsWith(sourcePath + "/", StringComparison.Ordinal))
        {
            return;
        }

        var roots = ParseMindMap(card.Text);
        var source = FindMindMapNode(roots, sourcePath);
        var target = FindMindMapNode(roots, targetPath);

        if (source is null || target is null || IsMindMapDescendant(source, target))
        {
            return;
        }

        if (!RemoveMindMapNode(roots, sourcePath, out var removed) || removed is null)
        {
            return;
        }

        target.Children.Add(removed);
        var newPath = targetPath + "/" + (target.Children.Count - 1);
        ApplyMindMapSource(card, SerializeMindMap(roots), newPath);
    }

    private void ApplyMindMapSource(MarkdownCard card, string source, string? selectPath)
    {
        card.Text = NormalizeMindMapSource(source);
        card.MindMapPositions.Clear();
        _selectedMindMapPath = selectPath;

        _isUpdatingInspector = true;
        if (_inspectorPrimaryText is not null)
        {
            _inspectorPrimaryText.Text = card.Text;
        }
        _isUpdatingInspector = false;

        RefreshMindMapCanvas(card, selectPath);
        RefreshCardContent(card);
        ApplyCardAppearance(card);
        EnsureCanvasExtent(card);
        PushSnapshotToCardWindow(card);
        UpdateMarkdown();
    }

    private static void FlattenMindMap(
        IReadOnlyList<MindNode> nodes,
        string parentPath,
        int depth,
        List<(MindNode Node, string Path, int Depth)> output)
    {
        for (var i = 0; i < nodes.Count; i++)
        {
            var path = parentPath.Length == 0 ? i.ToString() : parentPath + "/" + i;
            output.Add((nodes[i], path, depth));
            FlattenMindMap(nodes[i].Children, path, depth + 1, output);
        }
    }

    private static MindNode? FindMindMapNode(IReadOnlyList<MindNode> roots, string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        IReadOnlyList<MindNode> current = roots;
        MindNode? found = null;

        foreach (var part in parts)
        {
            if (!int.TryParse(part, out var index) || index < 0 || index >= current.Count)
            {
                return null;
            }

            found = current[index];
            current = found.Children;
        }

        return found;
    }

    private static bool RemoveMindMapNode(List<MindNode> roots, string path, out MindNode? removed)
    {
        removed = null;
        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            return false;
        }

        if (!int.TryParse(parts[0], out var rootIndex) || rootIndex < 0 || rootIndex >= roots.Count)
        {
            return false;
        }

        if (parts.Length == 1)
        {
            removed = roots[rootIndex];
            roots.RemoveAt(rootIndex);
            return true;
        }

        var parentPath = string.Join('/', parts.Take(parts.Length - 1));
        var parent = FindMindMapNode(roots, parentPath);
        if (parent is null || !int.TryParse(parts[^1], out var index) ||
            index < 0 || index >= parent.Children.Count)
        {
            return false;
        }

        removed = parent.Children[index];
        parent.Children.RemoveAt(index);
        return true;
    }

    private static bool IsMindMapDescendant(MindNode root, MindNode candidate)
    {
        foreach (var child in root.Children)
        {
            if (ReferenceEquals(child, candidate) || IsMindMapDescendant(child, candidate))
            {
                return true;
            }
        }

        return false;
    }

    private static string SerializeMindMap(IReadOnlyList<MindNode> roots)
    {
        var builder = new StringBuilder();
        foreach (var root in roots)
        {
            AppendMindMapNode(builder, root, 0);
        }

        return builder.ToString().TrimEnd();
    }

    private static void AppendMindMapNode(StringBuilder builder, MindNode node, int depth)
    {
        builder.Append(' ', depth * 2)
            .Append(node.Text)
            .Append('\n');

        foreach (var child in node.Children)
        {
            AppendMindMapNode(builder, child, depth + 1);
        }
    }

    private FrameworkElement BuildChecklistEditor(MarkdownCard card)
    {
        var panel = new StackPanel { Spacing = 6 };

        if (card.Items.Count == 0)
        {
            panel.Children.Add(new TextBlock
            {
                Text = "还没有条目，添加一条开始吧。",
                FontSize = 12,
                Opacity = 0.55,
            });
        }

        foreach (var item in card.Items)
        {
            var checkBox = new CheckBox
            {
                IsChecked = item.IsDone,
                MinWidth = 0,
                Padding = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
            };
            checkBox.Checked += (_, _) => SetChecklistItemDone(card, item, true);
            checkBox.Unchecked += (_, _) => SetChecklistItemDone(card, item, false);

            var textBox = new TextBox
            {
                Text = item.Text,
                FontSize = 13,
                MinHeight = 32,
                Padding = new Thickness(7, 4, 7, 4),
                TextWrapping = TextWrapping.Wrap,
                AcceptsReturn = false,
                IsSpellCheckEnabled = false,
                IsTextPredictionEnabled = false,
                HorizontalAlignment = HorizontalAlignment.Stretch,
            };
            textBox.TextChanged += (_, _) =>
            {
                if (_isUpdatingInspector)
                {
                    return;
                }

                item.Text = textBox.Text;
                ScheduleInspectorApply();
            };

            var deleteButton = new Button
            {
                Content = "×",
                Width = 28,
                Height = 28,
                Padding = new Thickness(0),
                FontSize = 18,
                CornerRadius = new CornerRadius(7),
                VerticalAlignment = VerticalAlignment.Center,
            };
            deleteButton.Click += (_, _) =>
            {
                card.Items.Remove(item);
                RebuildInspector(card);
                UpdateMarkdown();
            };

            var row = new Grid { ColumnSpacing = 6 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            row.Children.Add(checkBox);
            Grid.SetColumn(textBox, 1);
            row.Children.Add(textBox);
            Grid.SetColumn(deleteButton, 2);
            row.Children.Add(deleteButton);

            if (item.IsDone)
            {
                textBox.Opacity = 0.55;
            }

            panel.Children.Add(row);
        }

        var addButton = new Button
        {
            Content = "＋ 添加条目",
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 2, 0, 0),
        };
        addButton.Click += (_, _) =>
        {
            card.Items.Add(new ChecklistItem("新条目", false));
            RebuildInspector(card);
            UpdateMarkdown();
        };
        panel.Children.Add(addButton);

        return panel;
    }

    private void SetChecklistItemDone(MarkdownCard card, ChecklistItem item, bool isDone)
    {
        if (_isUpdatingInspector || item.IsDone == isDone)
        {
            return;
        }

        item.IsDone = isDone;
        RefreshCardContent(card);
        ApplyCardAppearance(card);
        EnsureCanvasExtent(card);
        PushSnapshotToCardWindow(card);
        UpdateMarkdown();
    }

    private void AddInspectorSection(string label, FrameworkElement control)
    {
        var section = new StackPanel { Spacing = 5 };
        section.Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Opacity = 0.7,
        });
        section.Children.Add(control);
        InspectorEditorPanel.Children.Add(section);
    }

    private void AddInspectorHint(string text)
    {
        InspectorEditorPanel.Children.Add(new TextBlock
        {
            Text = text,
            FontSize = 11,
            Opacity = 0.55,
            TextWrapping = TextWrapping.Wrap,
        });
    }

    private static TextBox CreateInspectorEditor(string text, double minHeight, bool wrap, bool monospace)
    {
        var editor = new TextBox
        {
            Text = text,
            AcceptsReturn = true,
            TextWrapping = wrap ? TextWrapping.Wrap : TextWrapping.NoWrap,
            MinHeight = minHeight,
            MaxHeight = 520,
            Padding = new Thickness(10),
            IsSpellCheckEnabled = false,
            IsTextPredictionEnabled = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };

        if (monospace)
        {
            editor.FontFamily = new FontFamily("Consolas");
            editor.FontSize = 12.5;
        }

        ScrollViewer.SetVerticalScrollBarVisibility(editor, ScrollBarVisibility.Auto);
        if (!wrap)
        {
            ScrollViewer.SetHorizontalScrollBarVisibility(editor, ScrollBarVisibility.Auto);
        }

        return editor;
    }

    private void OnInspectorTextChanged(object sender, TextChangedEventArgs e)
    {
        ScheduleInspectorApply();
    }

    private void OnInspectorSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ScheduleInspectorApply();
    }

    private void OnInspectorNumberChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        ScheduleInspectorApply();
    }

    private void ScheduleInspectorApply()
    {
        if (_isUpdatingInspector || _selectedCard is null)
        {
            return;
        }

        _inspectorTimer.Stop();
        _inspectorTimer.Start();
    }

    private void ApplyInspectorToSelectedCard()
    {
        if (_isUpdatingInspector || _selectedCard is not { } card)
        {
            return;
        }

        _inspectorTimer.Stop();

        try
        {
            if (_inspectorFontSizeBox is not null && IsFiniteNumber(_inspectorFontSizeBox.Value))
            {
                card.FontSize = Math.Clamp(
                    Math.Round(_inspectorFontSizeBox.Value, 1),
                    MinFontSize,
                    MaxFontSize);
            }

            if (_inspectorXBox is not null && IsFiniteNumber(_inspectorXBox.Value))
            {
                Canvas.SetLeft(card.Container, Math.Max(0, _inspectorXBox.Value));
            }

            if (_inspectorYBox is not null && IsFiniteNumber(_inspectorYBox.Value))
            {
                Canvas.SetTop(card.Container, Math.Max(0, _inspectorYBox.Value));
            }

            switch (card.Kind)
            {
                case BlockKind.Text:
                    card.Text = NormalizeUserText(_inspectorPrimaryText?.Text ?? string.Empty);
                    if (card.TextView is null)
                    {
                        RefreshCardContent(card);
                    }
                    else
                    {
                        card.TextView.Text = card.Text.Length == 0 ? EmptyCardText : card.Text;
                        card.TextView.FontSize = card.FontSize;
                    }
                    break;

                case BlockKind.Icon:
                    card.Icon = _inspectorIconPicker?.SelectedItem as string ?? "✨";
                    card.Text = NormalizeUserText(_inspectorPrimaryText?.Text ?? string.Empty);
                    card.Secondary = NormalizeUserText(_inspectorBodyText?.Text ?? string.Empty);
                    RefreshCardContent(card);
                    break;

                case BlockKind.MindMap:
                    card.Text = NormalizeMindMapSource(_inspectorPrimaryText?.Text ?? string.Empty);
                    RefreshMindMapCanvas(card);
                    RefreshCardContent(card);
                    break;

                case BlockKind.Code:
                    card.Language = SanitizeLanguage(_inspectorLanguageBox?.Text ?? string.Empty);
                    card.Text = (_inspectorPrimaryText?.Text ?? string.Empty)
                        .Replace("\r\n", "\n")
                        .Replace('\r', '\n')
                        .TrimEnd();
                    RefreshCardContent(card);
                    break;

                case BlockKind.Checklist:
                    card.Text = NormalizeUserText(_inspectorPrimaryText?.Text ?? string.Empty);
                    RefreshCardContent(card);
                    break;

                case BlockKind.Divider:
                    RefreshCardContent(card);
                    break;
            }

            ApplyCardAppearance(card);
            EnsureCanvasExtent(card);
            PushSnapshotToCardWindow(card);
            UpdateMarkdown();
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("属性同步失败"), ex.Message);
        }
    }

    private void SyncInspectorFromCard(MarkdownCard card)
    {
        if (!ReferenceEquals(card, _selectedCard))
        {
            return;
        }

        _isUpdatingInspector = true;
        try
        {
            if (_inspectorFontSizeBox is not null)
            {
                _inspectorFontSizeBox.Value = Math.Round(card.FontSize, 1);
            }

            if (_inspectorXBox is not null)
            {
                _inspectorXBox.Value = GetCanvasLeft(card.Container);
            }

            if (_inspectorYBox is not null)
            {
                _inspectorYBox.Value = GetCanvasTop(card.Container);
            }
        }
        finally
        {
            _isUpdatingInspector = false;
        }
    }

    private static bool IsFiniteNumber(double value)
    {
        return !double.IsNaN(value) && !double.IsInfinity(value);
    }

    private void DeleteSelectedCard()
    {
        if (_selectedCard is not { } card)
        {
            return;
        }

        _cards.Remove(card);
        CardCanvas.Children.Remove(card.Container);
        if (_cardWindows.Remove(card.Id, out var cardWindow))
        {
            cardWindow.Close();
        }

        _selectedCard = null;
        RebuildInspector(null);
        UpdateMarkdown();
    }

    private void OnDeleteCardClick(object sender, RoutedEventArgs e)
    {
        DeleteSelectedCard();
    }

    private void OnToggleThemeClick(object sender, RoutedEventArgs e)
    {
        RootGrid.RequestedTheme = RootGrid.ActualTheme == ElementTheme.Dark
            ? ElementTheme.Light
            : ElementTheme.Dark;
    }

    private void OnActualThemeChanged(FrameworkElement sender, object args)
    {
        foreach (var card in _cards)
        {
            RefreshCardContent(card);
            ApplyCardAppearance(card);
        }

        UpdateThemeButton();
        TryCustomizeTitleBar();
        QueuePreviewUpdate(immediate: true);
    }

    // ---------------------------------------------------------------------
    // Card content rendering
    // ---------------------------------------------------------------------

    private void RefreshCardContent(MarkdownCard card)
    {
        card.TextView = null;
        card.Content = BuildCardContent(card);
        card.Container.Child = card.Content;
    }

    private FrameworkElement BuildCardContent(MarkdownCard card)
    {
        return card.Kind switch
        {
            BlockKind.Text => BuildTextContent(card),
            BlockKind.Icon => BuildIconContent(card),
            BlockKind.MindMap => BuildMindMapContent(card),
            BlockKind.Code => BuildCodeContent(card),
            BlockKind.Checklist => BuildChecklistContent(card),
            BlockKind.Divider => BuildDividerContent(card),
            _ => BuildTextContent(card),
        };
    }

    private FrameworkElement BuildTextContent(MarkdownCard card)
    {
        var textBlock = new TextBlock
        {
            Text = string.IsNullOrEmpty(card.Text) ? EmptyCardText : card.Text,
            FontSize = card.FontSize,
            TextWrapping = TextWrapping.Wrap,
            IsHitTestVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
        };

        card.TextView = textBlock;
        return textBlock;
    }

    private FrameworkElement BuildIconContent(MarkdownCard card)
    {
        var title = string.IsNullOrWhiteSpace(card.Text) ? "图标卡片" : card.Text;
        var icon = new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(card.Icon) ? "✨" : card.Icon,
            FontFamily = new FontFamily("Segoe UI Emoji"),
            FontSize = Math.Clamp(card.FontSize * 1.9, 30, 54),
            IsHitTestVisible = false,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 14, 0),
        };

        var titleBlock = new TextBlock
        {
            Text = title,
            FontSize = Math.Clamp(card.FontSize, 14, 30),
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            IsHitTestVisible = false,
        };

        var header = new StackPanel { Spacing = 3 };
        header.Children.Add(new TextBlock
        {
            Text = "ICON BLOCK",
            FontSize = 9.5,
            CharacterSpacing = 100,
            Opacity = 0.5,
            IsHitTestVisible = false,
        });
        header.Children.Add(titleBlock);

        var textColumn = new StackPanel { Spacing = 6, VerticalAlignment = VerticalAlignment.Center };
        textColumn.Children.Add(header);

        if (!string.IsNullOrWhiteSpace(card.Secondary))
        {
            textColumn.Children.Add(new TextBlock
            {
                Text = card.Secondary,
                FontSize = Math.Clamp(card.FontSize * 0.82, 12, 18),
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.64,
                IsHitTestVisible = false,
            });
        }

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.Children.Add(icon);
        Grid.SetColumn(textColumn, 1);
        grid.Children.Add(textColumn);
        return grid;
    }

    private FrameworkElement BuildMindMapContent(MarkdownCard card)
    {
        var roots = ParseMindMap(card.Text);
        var nodeCount = roots.Sum(CountNodes);

        var panel = new StackPanel { Spacing = 8, MaxWidth = 390 };
        panel.Children.Add(new TextBlock
        {
            Text = Localization.F("🧠  MIND MAP  ·  {0} 节点", nodeCount),
            FontSize = 9.5,
            CharacterSpacing = 100,
            Opacity = 0.52,
            IsHitTestVisible = false,
        });

        if (roots.Count == 0)
        {
            panel.Children.Add(new TextBlock
            {
                Text = "在右侧属性栏输入中心主题，每 2 个空格缩进一级。",
                FontSize = Math.Clamp(card.FontSize * 0.82, 12, 16),
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.62,
                IsHitTestVisible = false,
            });
            return panel;
        }

        foreach (var root in roots)
        {
            panel.Children.Add(BuildMindMapTree(root, card.FontSize, isRoot: true));
        }

        return panel;
    }

    private FrameworkElement BuildMindMapTree(MindNode node, double baseFontSize, bool isRoot)
    {
        var stack = new StackPanel { Spacing = 3 };
        stack.Children.Add(BuildMindMapNode(node, baseFontSize, isRoot));

        if (node.Children.Count == 0)
        {
            return stack;
        }

        var branch = new StackPanel { Spacing = 3 };
        foreach (var child in node.Children)
        {
            branch.Children.Add(BuildMindMapTree(child, baseFontSize, isRoot: false));
        }

        stack.Children.Add(new Border
        {
            Margin = new Thickness(9, 3, 0, 0),
            Padding = new Thickness(11, 0, 0, 0),
            BorderBrush = CreateTreeLineBrush(),
            BorderThickness = new Thickness(1.5, 0, 0, 0),
            Child = branch,
        });

        return stack;
    }

    private FrameworkElement BuildMindMapNode(MindNode node, double baseFontSize, bool isRoot)
    {
        var nodeText = new TextBlock
        {
            Text = node.Text,
            FontSize = Math.Clamp(
                isRoot ? baseFontSize + 1 : baseFontSize * 0.84,
                isRoot ? 15 : 11,
                isRoot ? 24 : 17),
            FontWeight = isRoot ? FontWeights.SemiBold : FontWeights.Normal,
            TextWrapping = TextWrapping.Wrap,
            IsHitTestVisible = false,
        };

        if (isRoot)
        {
            nodeText.Foreground = new SolidColorBrush(Colors.White);
        }

        var nodeBorder = new Border
        {
            HorizontalAlignment = HorizontalAlignment.Left,
            MaxWidth = isRoot ? 340 : 320,
            Padding = new Thickness(isRoot ? 12 : 9, isRoot ? 6 : 4, isRoot ? 12 : 9, isRoot ? 6 : 4),
            CornerRadius = new CornerRadius(isRoot ? 9 : 8),
            Background = isRoot ? _accentBrush : CreateMindMapNodeBrush(),
            BorderBrush = isRoot ? _accentBrush : CreateTreeLineBrush(),
            BorderThickness = new Thickness(1),
            IsHitTestVisible = false,
            Child = nodeText,
        };

        return nodeBorder;
    }

    private FrameworkElement BuildCodeContent(MarkdownCard card)
    {
        var code = string.IsNullOrWhiteSpace(card.Text) ? "// 双击编辑代码" : card.Text;
        var panel = new StackPanel { Spacing = 8 };

        var header = new Grid();
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Children.Add(new TextBlock
        {
            Text = "CODE BLOCK",
            FontSize = 9.5,
            CharacterSpacing = 100,
            Opacity = 0.5,
            IsHitTestVisible = false,
        });
        var language = new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(card.Language) ? "TEXT" : card.Language.ToUpperInvariant(),
            FontSize = 9.5,
            CharacterSpacing = 80,
            Opacity = 0.55,
            IsHitTestVisible = false,
        };
        Grid.SetColumn(language, 1);
        header.Children.Add(language);
        panel.Children.Add(header);

        var codeSurface = new Border
        {
            Background = CreateCodeSurfaceBrush(),
            CornerRadius = new CornerRadius(7),
            Padding = new Thickness(10, 8, 10, 8),
            Child = new TextBlock
            {
                Text = code,
                FontFamily = new FontFamily("Consolas"),
                FontSize = Math.Clamp(card.FontSize * 0.8, 11, 16),
                TextWrapping = TextWrapping.NoWrap,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxLines = 6,
                IsHitTestVisible = false,
            },
        };

        panel.Children.Add(codeSurface);
        return panel;
    }

    private FrameworkElement BuildChecklistContent(MarkdownCard card)
    {
        var panel = new StackPanel { Spacing = 7 };

        panel.Children.Add(new TextBlock
        {
            Text = string.IsNullOrWhiteSpace(card.Text) ? "任务清单" : card.Text,
            FontSize = Math.Clamp(card.FontSize, 14, 24),
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            IsHitTestVisible = false,
        });

        foreach (var item in card.Items)
        {
            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(22) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var mark = new TextBlock
            {
                Text = item.IsDone ? "☑" : "☐",
                FontSize = Math.Clamp(card.FontSize * 0.92, 13, 20),
                Opacity = item.IsDone ? 0.45 : 0.8,
                IsHitTestVisible = false,
            };
            row.Children.Add(mark);

            var text = new TextBlock
            {
                Text = item.Text,
                FontSize = Math.Clamp(card.FontSize * 0.88, 12, 18),
                TextWrapping = TextWrapping.Wrap,
                Opacity = item.IsDone ? 0.48 : 0.9,
                IsHitTestVisible = false,
            };
            Grid.SetColumn(text, 1);
            row.Children.Add(text);
            panel.Children.Add(row);
        }

        return panel;
    }

    private FrameworkElement BuildDividerContent(MarkdownCard card)
    {
        var panel = new StackPanel { Spacing = 7 };
        panel.Children.Add(new TextBlock
        {
            Text = "DIVIDER  ·  ---",
            FontSize = 9.5,
            CharacterSpacing = 100,
            Opacity = 0.48,
            IsHitTestVisible = false,
        });
        panel.Children.Add(new Border
        {
            Height = 2,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Background = CreateDividerBrush(),
            CornerRadius = new CornerRadius(1),
        });
        return panel;
    }

    private void ApplyCardAppearance(MarkdownCard card)
    {
        var selected = ReferenceEquals(_selectedCard, card);

        card.Container.Background = CreateCardBackgroundBrush();
        card.Container.BorderBrush = selected ? _accentBrush : CreateDefaultCardBorderBrush();
        card.Container.Translation = new Vector3(0, 0, selected ? 24f : 0f);
    }

    private void SetCardFontSize(MarkdownCard card, double requestedSize)
    {
        var clamped = Math.Clamp(requestedSize, MinFontSize, MaxFontSize);
        clamped = Math.Round(clamped * 10.0) / 10.0;

        if (Math.Abs(clamped - card.FontSize) < 0.05)
        {
            return;
        }

        card.FontSize = clamped;

        if (card.Kind == BlockKind.Text && card.TextView is not null)
        {
            card.TextView.FontSize = clamped;
        }
        else
        {
            RefreshCardContent(card);
        }

        PushSnapshotToCardWindow(card);
    }

    private void EnsureCanvasExtent(MarkdownCard card)
    {
        var left = GetCanvasLeft(card.Container);
        var top = GetCanvasTop(card.Container);
        var width = card.Container.Width;
        var height = card.Container.ActualHeight;

        if (double.IsNaN(width) || width <= 0)
        {
            width = 330;
        }

        if (double.IsNaN(height) || height <= 0)
        {
            height = 96;
        }

        var neededWidth = Math.Ceiling(left + width + 180);
        var neededHeight = Math.Ceiling(top + height + 180);

        if (neededWidth > CardCanvas.Width)
        {
            CardCanvas.Width = neededWidth;
        }

        if (neededHeight > CardCanvas.Height)
        {
            CardCanvas.Height = neededHeight;
        }
    }

    private static MarkdownCard? GetCard(object sender)
    {
        return (sender as FrameworkElement)?.Tag as MarkdownCard;
    }

    private static double GetCanvasLeft(FrameworkElement element)
    {
        var value = Canvas.GetLeft(element);
        return double.IsNaN(value) ? 0.0 : value;
    }

    private static double GetCanvasTop(FrameworkElement element)
    {
        var value = Canvas.GetTop(element);
        return double.IsNaN(value) ? 0.0 : value;
    }

    private void SelectCard(MarkdownCard? card)
    {
        if (card is not null && !_isInspectorVisible)
        {
            SetInspectorVisible(true);
        }

        if (ReferenceEquals(_selectedCard, card))
        {
            UpdateChrome();
            return;
        }

        var previous = _selectedCard;
        _selectedCard = card;

        if (previous is not null)
        {
            ApplyCardAppearance(previous);
        }

        if (card is not null)
        {
            Canvas.SetZIndex(card.Container, ++_topZIndex);
            ApplyCardAppearance(card);
        }

        RebuildInspector(card);
        UpdateChrome();
    }

// ---------------------------------------------------------------------
    // Compact layout, clipboard, settings and privacy
    // ---------------------------------------------------------------------

    private void OnToggleCompactModeClick(object sender, RoutedEventArgs e)
    {
        SetCompactMode(!_isCompactMode);
    }

    private void SetCompactMode(bool compact)
    {
        _isCompactMode = compact;
        SourcePreviewPane.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        CanvasSourceSplitter.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;
        SourceInspectorSplitter.Visibility = compact ? Visibility.Collapsed : Visibility.Visible;

        if (compact)
        {
            CanvasColumn.Width = new GridLength(1, GridUnitType.Star);
            SourcePreviewColumn.Width = new GridLength(0);
            SetInspectorVisible(false);
        }
        else
        {
            CanvasColumn.Width = new GridLength(5, GridUnitType.Star);
            SourcePreviewColumn.Width = new GridLength(4, GridUnitType.Star);
            SetInspectorVisible(true);
        }

        UpdateCompactModeButton();
    }

    private void UpdateCompactModeButton()
    {
        ToolTipService.SetToolTip(
            CompactModeButton,
            _isCompactMode
                ? Localization.T("退出迷你布局，恢复源码与预览")
                : Localization.T("迷你布局：只保留画布与块库"));
    }

    private void AttachSplitterHandlers()
    {
        CanvasSourceSplitter.AddHandler(
            UIElement.PointerPressedEvent,
            new PointerEventHandler(OnVerticalSplitterPointerPressed),
            handledEventsToo: true);
        SourceInspectorSplitter.AddHandler(
            UIElement.PointerPressedEvent,
            new PointerEventHandler(OnVerticalSplitterPointerPressed),
            handledEventsToo: true);
        SourcePreviewSplitter.AddHandler(
            UIElement.PointerPressedEvent,
            new PointerEventHandler(OnHorizontalSplitterPointerPressed),
            handledEventsToo: true);

        RootGrid.AddHandler(
            UIElement.PointerMovedEvent,
            new PointerEventHandler(OnRootGridPointerMovedForSplitter),
            handledEventsToo: true);
        RootGrid.AddHandler(
            UIElement.PointerReleasedEvent,
            new PointerEventHandler(OnSplitterPointerReleased),
            handledEventsToo: true);
        RootGrid.AddHandler(
            UIElement.PointerCaptureLostEvent,
            new PointerEventHandler(OnSplitterPointerCaptureLost),
            handledEventsToo: true);
    }

    private void OnRootGridPointerMovedForSplitter(object sender, PointerRoutedEventArgs e)
    {
        if (_activeSplitter is null)
        {
            return;
        }

        if (_activeHorizontalSplitter)
        {
            OnHorizontalSplitterPointerMoved(sender, e);
        }
        else
        {
            OnVerticalSplitterPointerMoved(sender, e);
        }
    }

    private void OnVerticalSplitterPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not Thumb splitter)
        {
            return;
        }

        _activeSplitter = splitter;
        _activeHorizontalSplitter = false;
        _splitStartX = e.GetCurrentPoint(RootGrid).Position.X;
        _splitStartCanvasWidth = CanvasColumn.ActualWidth;
        _splitStartSourceWidth = SourcePreviewColumn.ActualWidth;
        _splitStartInspectorWidth = InspectorColumn.ActualWidth;
        splitter.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void OnVerticalSplitterPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_activeSplitter is null || _activeHorizontalSplitter)
        {
            return;
        }

        var delta = e.GetCurrentPoint(RootGrid).Position.X - _splitStartX;

        if (ReferenceEquals(_activeSplitter, CanvasSourceSplitter))
        {
            var total = _splitStartCanvasWidth + _splitStartSourceWidth;
            var maxCanvas = total - 260;
            var minCanvas = Math.Min(320, maxCanvas);
            if (maxCanvas <= minCanvas)
            {
                return;
            }

            var newCanvas = Math.Clamp(_splitStartCanvasWidth + delta, minCanvas, maxCanvas);
            var ratio = newCanvas / total;
            CanvasColumn.Width = new GridLength(ratio, GridUnitType.Star);
            SourcePreviewColumn.Width = new GridLength(1 - ratio, GridUnitType.Star);
        }
        else if (ReferenceEquals(_activeSplitter, SourceInspectorSplitter))
        {
            var newInspector = Math.Clamp(_splitStartInspectorWidth - delta, 270, 620);
            InspectorColumn.Width = new GridLength(newInspector);
        }

        e.Handled = true;
    }

    private void OnHorizontalSplitterPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not Thumb splitter)
        {
            return;
        }

        _activeSplitter = splitter;
        _activeHorizontalSplitter = true;
        _splitStartY = e.GetCurrentPoint(SourcePreviewPane).Position.Y;
        _splitStartSourceHeight = SourceRow.ActualHeight;
        _splitStartPreviewHeight = PreviewRow.ActualHeight;
        splitter.CapturePointer(e.Pointer);
        e.Handled = true;
    }

    private void OnHorizontalSplitterPointerMoved(object sender, PointerRoutedEventArgs e)
    {
        if (_activeSplitter is null || !_activeHorizontalSplitter)
        {
            return;
        }

        var total = _splitStartSourceHeight + _splitStartPreviewHeight;
        var maxSource = total - 120;
        var minSource = Math.Min(120, maxSource);
        if (maxSource <= minSource)
        {
            return;
        }

        var delta = e.GetCurrentPoint(SourcePreviewPane).Position.Y - _splitStartY;
        var newSource = Math.Clamp(_splitStartSourceHeight + delta, minSource, maxSource);
        var ratio = newSource / total;
        SourceRow.Height = new GridLength(ratio, GridUnitType.Star);
        PreviewRow.Height = new GridLength(1 - ratio, GridUnitType.Star);
        e.Handled = true;
    }

    private void OnSplitterPointerReleased(object sender, PointerRoutedEventArgs e)
    {
        if (_activeSplitter is { } splitter)
        {
            splitter.ReleasePointerCapture(e.Pointer);
        }

        _activeSplitter = null;
        _activeHorizontalSplitter = false;
        e.Handled = true;
    }

    private void OnSplitterPointerCaptureLost(object sender, PointerRoutedEventArgs e)
    {
        _activeSplitter = null;
        _activeHorizontalSplitter = false;
    }

    private void OnCopyMarkdownClick(object sender, RoutedEventArgs e)
    {
        CopyTextToClipboard(_currentMarkdown, Localization.T("全部 Markdown 已复制到剪贴板"));
    }

    private void OnExpandCardClick(object sender, RoutedEventArgs e)
    {
        if (_selectedCard is { } card)
        {
            OpenCardWindow(card);
        }
    }

    private void OpenCardWindow(MarkdownCard card)
    {
        if (_cardWindows.TryGetValue(card.Id, out var existing))
        {
            existing.Activate();
            return;
        }

        var snapshot = CreateSnapshot(card);
        var cardId = card.Id;
        var window = new CardWindow(
            snapshot,
            RootGrid.ActualTheme,
            updated => ApplySnapshotFromCardWindow(cardId, updated),
            () => _cardWindows.Remove(cardId));

        _cardWindows[cardId] = window;
        window.Activate();
    }

    private static CardSnapshot CreateSnapshot(MarkdownCard card)
    {
        var items = card.Items
            .Select(item => new ChecklistItemSnapshot(item.Text, item.IsDone))
            .ToList();

        return new CardSnapshot(
            card.Id,
            card.Kind,
            card.Text,
            card.Secondary,
            card.Icon,
            card.Language,
            items,
            card.FontSize);
    }

    private void ApplySnapshotFromCardWindow(Guid cardId, CardSnapshot snapshot)
    {
        if (_isApplyingFromCardWindow)
        {
            return;
        }

        var card = _cards.FirstOrDefault(item => item.Id == cardId);
        if (card is null)
        {
            return;
        }

        _isApplyingFromCardWindow = true;

        try
        {
            card.Kind = snapshot.Kind;
            card.Text = snapshot.Text;
            card.Secondary = snapshot.Secondary;
            card.Icon = snapshot.Icon;
            card.Language = snapshot.Language;
            card.FontSize = Math.Clamp(snapshot.FontSize, MinFontSize, MaxFontSize);
            card.Items.Clear();
            foreach (var item in snapshot.Items)
            {
                card.Items.Add(new ChecklistItem(item.Text, item.IsDone));
            }

            RefreshCardContent(card);
            ApplyCardAppearance(card);
            EnsureCanvasExtent(card);

            if (ReferenceEquals(_selectedCard, card))
            {
                RebuildInspector(card);
            }

            UpdateMarkdown();
        }
        finally
        {
            _isApplyingFromCardWindow = false;
        }
    }

    private void PushSnapshotToCardWindow(MarkdownCard card)
    {
        if (_isApplyingFromCardWindow ||
            !_cardWindows.TryGetValue(card.Id, out var window))
        {
            return;
        }

        window.UpdateFromMain(CreateSnapshot(card));
    }

    private void OnMainWindowClosed(object sender, WindowEventArgs args)
    {
        foreach (var window in _cardWindows.Values.ToList())
        {
            window.Close();
        }

        _cardWindows.Clear();
    }

    private void CopyTextToClipboard(string text, string successMessage)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        try
        {
            var data = new DataPackage();
            data.SetText(text);
            Clipboard.SetContent(data);
            Clipboard.Flush();

            StatusInfoBar.Title = Localization.T("已复制");
            StatusInfoBar.Message = Localization.T(successMessage);
            StatusInfoBar.Severity = InfoBarSeverity.Success;
            StatusInfoBar.IsOpen = true;
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("复制失败"), ex.Message);
        }
    }

    private async void OnOpenSettingsClick(object sender, RoutedEventArgs e)
    {
        if (_isSettingsDialogOpen || RootGrid.XamlRoot is null)
        {
            return;
        }

        _isSettingsDialogOpen = true;
        _isUpdatingSettings = true;

        try
        {
            var pivot = new Pivot
            {
                Width = 500,
                Height = 470,
                SelectedIndex = 0,
            };

            var generalTab = new PivotItem
            {
                Header = Localization.T("常规"),
                Content = BuildGeneralSettingsContent(pivot),
            };

            var privacyTab = new PivotItem
            {
                Header = Localization.T("隐私协议"),
                Content = BuildPrivacySettingsPanel(),
            };

            pivot.Items.Add(generalTab);
            pivot.Items.Add(privacyTab);
            _isUpdatingSettings = false;

            var dialog = new ContentDialog
            {
                XamlRoot = RootGrid.XamlRoot,
                Title = Localization.T("设置与隐私"),
                Content = pivot,
                CloseButtonText = Localization.T("关闭"),
                DefaultButton = ContentDialogButton.Close,
                RequestedTheme = RootGrid.RequestedTheme,
            };

            await dialog.ShowAsync();
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("无法打开设置"), ex.Message);
        }
        finally
        {
            _isUpdatingSettings = false;
            _isSettingsDialogOpen = false;
        }
    }

    private FrameworkElement BuildGeneralSettingsContent(Pivot pivot)
    {
        var panel = new StackPanel
        {
            Spacing = 14,
            Padding = new Thickness(4, 10, 4, 4),
        };

        var languagePicker = new ComboBox
        {
            Header = Localization.T("语言"),
            ItemsSource = Localization.Languages,
            DisplayMemberPath = "NativeName",
            SelectedItem = Localization.GetCurrentOption(),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        languagePicker.SelectionChanged += (_, _) =>
        {
            if (_isUpdatingSettings ||
                languagePicker.SelectedItem is not LanguageOption option ||
                option.Code == Localization.CurrentLanguage)
            {
                return;
            }

            Localization.SetLanguage(option.Code);
            RestartApplication(option.Code);
        };
        panel.Children.Add(languagePicker);
        panel.Children.Add(new TextBlock
        {
            Text = Localization.T("更改语言后应用会自动重启。"),
            FontSize = 11,
            Opacity = 0.55,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, -8, 0, 0),
        });

        var startupToggle = new ToggleSwitch
        {
            Header = Localization.T("随 Windows 启动"),
            IsOn = IsStartupEnabled(),
            OnContent = Localization.T("已开启"),
            OffContent = Localization.T("已关闭"),
        };
        startupToggle.Toggled += (_, _) =>
        {
            if (_isUpdatingSettings)
            {
                return;
            }

            try
            {
                SetStartupEnabled(startupToggle.IsOn);
            }
            catch (Exception ex)
            {
                _isUpdatingSettings = true;
                startupToggle.IsOn = !startupToggle.IsOn;
                _isUpdatingSettings = false;
                ShowError(
                    Localization.T("无法修改开机自启动"),
                    ex.Message + "\n" + Localization.T("可以点击“以管理员身份重新启动”，再修改该设置。"));
            }
        };
        panel.Children.Add(startupToggle);

        var elevatedRestartButton = new Button
        {
            Content = Localization.T("以管理员身份重新启动"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, -4, 0, 0),
        };
        elevatedRestartButton.Click += (_, _) => RelaunchElevated();
        panel.Children.Add(elevatedRestartButton);

        var themeToggle = new ToggleSwitch
        {
            Header = Localization.T("深色模式"),
            IsOn = RootGrid.ActualTheme == ElementTheme.Dark,
            OnContent = Localization.T("深色"),
            OffContent = Localization.T("浅色"),
        };
        themeToggle.Toggled += (_, _) =>
        {
            if (_isUpdatingSettings)
            {
                return;
            }

            RootGrid.RequestedTheme = themeToggle.IsOn ? ElementTheme.Dark : ElementTheme.Light;
        };
        panel.Children.Add(themeToggle);

        var compactToggle = new ToggleSwitch
        {
            Header = Localization.T("迷你布局"),
            IsOn = _isCompactMode,
            OnContent = Localization.T("仅画布 + 块库"),
            OffContent = Localization.T("完整工作台"),
        };
        compactToggle.Toggled += (_, _) =>
        {
            if (_isUpdatingSettings)
            {
                return;
            }

            SetCompactMode(compactToggle.IsOn);
        };
        panel.Children.Add(compactToggle);

        var privacyButton = new Button
        {
            Content = Localization.T("查看完整隐私协议"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        privacyButton.Click += (_, _) => pivot.SelectedIndex = 1;
        panel.Children.Add(privacyButton);

        var developerPanel = new StackPanel { Spacing = 3 };
        developerPanel.Children.Add(new TextBlock
        {
            Text = Localization.F("开发者：{0}", DeveloperName),
            FontSize = 13,
            FontWeight = FontWeights.SemiBold,
        });
        developerPanel.Children.Add(new TextBlock
        {
            Text = "EazyMarkdown 1.0.0 · WinUI 3 / Windows App SDK",
            FontSize = 11,
            Opacity = 0.65,
        });
        developerPanel.Children.Add(new TextBlock
        {
            Text = Localization.T("本地优先。无账号、无遥测、无云端上传。"),
            FontSize = 11,
            Opacity = 0.65,
            TextWrapping = TextWrapping.Wrap,
        });

        panel.Children.Add(new Border
        {
            Margin = new Thickness(0, 4, 0, 0),
            Padding = new Thickness(12),
            Background = CreateMindMapNodeBrush(),
            CornerRadius = new CornerRadius(10),
            Child = developerPanel,
        });

        Localization.ApplyToVisualTree(panel);
        return panel;
    }

    private FrameworkElement BuildPrivacySettingsPanel()
    {
        var panel = new StackPanel
        {
            Spacing = 12,
            Padding = new Thickness(4, 10, 4, 4),
        };

        panel.Children.Add(new TextBlock
        {
            Text = Localization.T("隐私协议"),
            FontSize = 20,
            FontWeight = FontWeights.SemiBold,
        });

        panel.Children.Add(new TextBlock
        {
            Text = Localization.T(
                "完整隐私政策提供简体中文、繁體中文、English 和 Español。它会说明本地数据处理、剪贴板、WebView2 网络访问、开机自启动和你的选择。"),
            FontSize = 13,
            TextWrapping = TextWrapping.Wrap,
            Opacity = 0.75,
        });

        var openPolicyButton = new Button
        {
            Content = Localization.T("打开完整隐私政策文件"),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        openPolicyButton.Click += (_, _) => OpenPrivacyPolicyFile();
        panel.Children.Add(openPolicyButton);

        panel.Children.Add(new TextBlock
        {
            Text = Localization.T("打开后可在右上角切换语言。"),
            FontSize = 11,
            Opacity = 0.55,
            TextWrapping = TextWrapping.Wrap,
        });

        var developerPanel = new StackPanel { Spacing = 3 };
        developerPanel.Children.Add(new TextBlock
        {
            Text = Localization.F("开发者：{0}", DeveloperName),
            FontSize = 13,
            FontWeight = FontWeights.SemiBold,
        });
        developerPanel.Children.Add(new TextBlock
        {
            Text = "EazyMarkdown 1.0.0 · WinUI 3 / Windows App SDK",
            FontSize = 11,
            Opacity = 0.65,
        });
        developerPanel.Children.Add(new TextBlock
        {
            Text = Localization.T("本地优先。无账号、无遥测、无云端上传。"),
            FontSize = 11,
            Opacity = 0.65,
            TextWrapping = TextWrapping.Wrap,
        });

        panel.Children.Add(new Border
        {
            Margin = new Thickness(0, 6, 0, 0),
            Padding = new Thickness(12),
            Background = CreateMindMapNodeBrush(),
            CornerRadius = new CornerRadius(10),
            Child = developerPanel,
        });

        Localization.ApplyToVisualTree(panel);
        return panel;
    }

    private void OpenPrivacyPolicyFile()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Assets", "PrivacyPolicy.html");
            if (!File.Exists(path))
            {
                ShowError(
                    Localization.T("无法打开设置"),
                    Localization.T("完整隐私政策文件缺失。"));
                return;
            }

            var language = Localization.CurrentLanguage;
            var uri = new Uri(path).AbsoluteUri + "?lang=" + Uri.EscapeDataString(language);
            Process.Start(new ProcessStartInfo
            {
                FileName = uri,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("无法打开设置"), ex.Message);
        }
    }

    private void RestartApplication(string language)
    {
        try
        {
            var executable = GetStartupExecutablePath();
            var startInfo = new ProcessStartInfo
            {
                FileName = executable,
                Arguments = $"--lang={language}",
                WorkingDirectory = Path.GetDirectoryName(executable) ?? AppContext.BaseDirectory,
                UseShellExecute = true,
            };

            Process.Start(startInfo);
            Close();
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("无法以管理员身份重新启动"), ex.Message);
        }
    }

    private void RelaunchElevated()
    {
        try
        {
            var executable = GetStartupExecutablePath();
            var startInfo = new ProcessStartInfo
            {
                FileName = executable,
                WorkingDirectory = Path.GetDirectoryName(executable) ?? AppContext.BaseDirectory,
                UseShellExecute = true,
                Verb = "runas",
            };

            Process.Start(startInfo);
            Close();
        }
        catch (Exception ex)
        {
            ShowError(Localization.T("无法以管理员身份重新启动"), ex.Message);
        }
    }

    private static bool IsStartupEnabled()
    {
        var registryEnabled = false;

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(StartupRegistryKey, writable: false);
            registryEnabled = key?.GetValue(StartupValueName) is string value &&
                              !string.IsNullOrWhiteSpace(value);
        }
        catch
        {
        }

        return registryEnabled || File.Exists(GetStartupShortcutPath());
    }

    private static void SetStartupEnabled(bool enabled)
    {
        var executable = enabled ? GetStartupExecutablePath() : string.Empty;
        var shortcutPath = GetStartupShortcutPath();
        Exception? registryError = null;
        var registrySucceeded = false;

        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(StartupRegistryKey, writable: true)
                ?? throw new InvalidOperationException("无法打开当前用户的开机启动注册表项。");

            if (enabled)
            {
                key.SetValue(StartupValueName, $"\"{executable}\"", RegistryValueKind.String);
            }
            else
            {
                key.DeleteValue(StartupValueName, throwOnMissingValue: false);
            }

            registrySucceeded = true;
        }
        catch (Exception ex)
        {
            registryError = ex;
        }

        Exception? shortcutError = null;
        var shortcutSucceeded = false;

        try
        {
            if (enabled)
            {
                if (!registrySucceeded)
                {
                    CreateStartupShortcut(shortcutPath, executable);
                }
            }
            else if (File.Exists(shortcutPath))
            {
                File.Delete(shortcutPath);
            }

            shortcutSucceeded = true;
        }
        catch (Exception ex)
        {
            shortcutError = ex;
        }

        if (enabled)
        {
            if (registrySucceeded || shortcutSucceeded)
            {
                return;
            }
        }
        else
        {
            if (registrySucceeded && shortcutSucceeded)
            {
                return;
            }

            if (!registrySucceeded && shortcutSucceeded && !File.Exists(shortcutPath))
            {
                return;
            }
        }

        var details = string.Join(
            Environment.NewLine,
            new[] { registryError?.Message, shortcutError?.Message }
                .Where(message => !string.IsNullOrWhiteSpace(message)));

        throw new InvalidOperationException(
            "Windows 拒绝了开机自启动写入（注册表与启动文件夹均不可用）。" +
            (details.Length > 0 ? Environment.NewLine + details : string.Empty));
    }

    private static string GetStartupShortcutPath()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Startup),
            StartupShortcutName);
    }

    private static string GetStartupExecutablePath()
    {
        var launcherPath = Environment.GetEnvironmentVariable("EAZYMARKDOWN_LAUNCHER_PATH");
        if (!string.IsNullOrWhiteSpace(launcherPath) && File.Exists(launcherPath))
        {
            return launcherPath;
        }

        var executable = Environment.ProcessPath;
        if (!string.IsNullOrWhiteSpace(executable) && File.Exists(executable))
        {
            return executable;
        }

        throw new InvalidOperationException("无法确定 EazyMarkdown 可执行文件路径。");
    }

    private static void CreateStartupShortcut(string shortcutPath, string executable)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(shortcutPath)!);

        var shellType = Type.GetTypeFromProgID("WScript.Shell")
            ?? throw new InvalidOperationException("当前系统没有可用的 WScript.Shell。");
        dynamic? shell = null;

        try
        {
            shell = Activator.CreateInstance(shellType)
                ?? throw new InvalidOperationException("无法创建 WScript.Shell。");
            dynamic shortcut = shell.CreateShortcut(shortcutPath);
            shortcut.TargetPath = executable;
            shortcut.WorkingDirectory = Path.GetDirectoryName(executable) ?? string.Empty;
            shortcut.IconLocation = executable + ",0";
            shortcut.Description = "EazyMarkdown by Maoge Dev";
            shortcut.Save();
        }
        finally
        {
            if (shell is not null)
            {
                Marshal.FinalReleaseComObject(shell);
            }
        }
    }

    // ---------------------------------------------------------------------
    // Canvas state -> Markdown
    // ---------------------------------------------------------------------

    // ---------------------------------------------------------------------
    // Canvas state -> Markdown
    // ---------------------------------------------------------------------

    /// <summary>
    /// Rebuilds the read-only Markdown source from all cards.
    /// Called after drag/scale completion, wheel zoom, add, edit and delete.
    /// </summary>
    private void UpdateMarkdown()
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            DispatcherQueue.TryEnqueue(UpdateMarkdown);
            return;
        }

        // Canvas Y grows downward, so ascending Y is visually top-to-bottom.
        var ordered = _cards
            .OrderBy(card => GetCanvasTop(card.Container))
            .ThenBy(card => GetCanvasLeft(card.Container))
            .ToList();

        var builder = new StringBuilder();

        foreach (var card in ordered)
        {
            var block = BuildMarkdownBlock(card);
            if (string.IsNullOrWhiteSpace(block))
            {
                continue;
            }

            builder.Append(block.TrimEnd());
            builder.Append("\n\n");
        }

        var markdown = builder.ToString().TrimEnd();
        _currentMarkdown = markdown.Length == 0 ? string.Empty : markdown + "\n";

        MarkdownBox.Text = _currentMarkdown;
        UpdateChrome();
        QueuePreviewUpdate();
    }

    private static string BuildMarkdownBlock(MarkdownCard card)
    {
        return card.Kind switch
        {
            BlockKind.Text => BuildTextMarkdown(card),
            BlockKind.Icon => BuildIconMarkdown(card),
            BlockKind.MindMap => BuildMindMapMarkdown(card),
            BlockKind.Code => BuildCodeMarkdown(card),
            BlockKind.Checklist => BuildChecklistMarkdown(card),
            BlockKind.Divider => "---",
            _ => string.Empty,
        };
    }

    private static string BuildTextMarkdown(MarkdownCard card)
    {
        var text = NormalizeText(card.Text);
        if (text.Length == 0)
        {
            return string.Empty;
        }

        var fontSize = card.TextView?.FontSize ?? card.FontSize;
        var left = GetCanvasLeft(card.Container);

        if (fontSize >= 28.0)
        {
            return "# " + FlattenForHeading(text);
        }

        if (fontSize >= 22.0)
        {
            return "## " + FlattenForHeading(text);
        }

        if (left > QuoteIndentThreshold)
        {
            return PrefixEachLine(text, "> ");
        }

        return text;
    }

    private static string BuildIconMarkdown(MarkdownCard card)
    {
        var icon = string.IsNullOrWhiteSpace(card.Icon) ? "✨" : card.Icon.Trim();
        var title = FlattenForHeading(NormalizeText(card.Text));
        if (title.Length == 0)
        {
            title = "图标";
        }

        var lines = new List<string> { $"> **{icon} {title}**" };
        var body = NormalizeText(card.Secondary);

        if (body.Length > 0)
        {
            lines.Add(">");
            foreach (var line in body.Split('\n'))
            {
                lines.Add(string.IsNullOrWhiteSpace(line) ? ">" : "> " + line.TrimEnd());
            }
        }

        return string.Join("\n", lines);
    }

    private static string BuildMindMapMarkdown(MarkdownCard card)
    {
        var source = NormalizeMindMapSource(card.Text);
        if (source.Length == 0)
        {
            return string.Empty;
        }

        return WrapFencedBlock("mindmap", source);
    }

    private static string BuildCodeMarkdown(MarkdownCard card)
    {
        var code = card.Text.Replace("\r\n", "\n").Replace('\r', '\n').Trim('\n');
        if (code.Length == 0)
        {
            return string.Empty;
        }

        return WrapFencedBlock(SanitizeLanguage(card.Language), code);
    }

    private static string BuildChecklistMarkdown(MarkdownCard card)
    {
        var builder = new StringBuilder();
        var title = FlattenForHeading(NormalizeText(card.Text));

        if (title.Length > 0)
        {
            builder.Append("**").Append(title).Append("**\n");
        }

        foreach (var item in card.Items)
        {
            var text = FlattenForHeading(NormalizeText(item.Text));
            if (text.Length == 0)
            {
                continue;
            }

            builder.Append("- [").Append(item.IsDone ? "x" : " ").Append("] ")
                .Append(text).Append('\n');
        }

        return builder.ToString().TrimEnd();
    }

    private static string NormalizeText(string text)
    {
        return text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Trim();
    }

    private static string NormalizeUserText(string text)
    {
        return NormalizeText(text);
    }

    private static string FlattenForHeading(string text)
    {
        var lines = text
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return string.Join(" ", lines);
    }

    private static string PrefixEachLine(string text, string prefix)
    {
        var lines = text.Split('\n');
        var output = new StringBuilder();

        for (var i = 0; i < lines.Length; i++)
        {
            if (i > 0)
            {
                output.Append('\n');
            }

            output.Append(string.IsNullOrWhiteSpace(lines[i])
                ? prefix.TrimEnd()
                : prefix + lines[i].Trim());
        }

        return output.ToString();
    }

    private static string WrapFencedBlock(string language, string content)
    {
        var fence = "```";
        while (content.Contains(fence, StringComparison.Ordinal))
        {
            fence += "`";
        }

        return fence + language + "\n" + content + "\n" + fence;
    }

    private static string NormalizeMindMapSource(string text)
    {
        var normalized = text
            .Replace("\r\n", "\n")
            .Replace('\r', '\n')
            .Replace("\t", "  ");

        var lines = normalized.Split('\n')
            .Select(line => line.TrimEnd())
            .ToList();

        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[0]))
        {
            lines.RemoveAt(0);
        }

        while (lines.Count > 0 && string.IsNullOrWhiteSpace(lines[^1]))
        {
            lines.RemoveAt(lines.Count - 1);
        }

        if (lines.Count == 0)
        {
            return string.Empty;
        }

        var minIndent = lines
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(CountLeadingSpaces)
            .DefaultIfEmpty(0)
            .Min();

        if (minIndent > 0)
        {
            for (var i = 0; i < lines.Count; i++)
            {
                if (lines[i].Length >= minIndent)
                {
                    lines[i] = lines[i].Substring(minIndent);
                }
            }
        }

        return string.Join("\n", lines);
    }

    private static int CountLeadingSpaces(string line)
    {
        var count = 0;
        while (count < line.Length && line[count] == ' ')
        {
            count++;
        }

        return count;
    }

    private static string SanitizeLanguage(string language)
    {
        var cleaned = Regex.Replace((language ?? string.Empty).Trim().ToLowerInvariant(), "[^a-z0-9+#._-]", string.Empty);
        if (cleaned.Length == 0)
        {
            return "text";
        }

        return cleaned.Length <= 24 ? cleaned : cleaned[..24];
    }

    // ---------------------------------------------------------------------
    // Mind map parsing and preview rendering
    // ---------------------------------------------------------------------

    private static List<MindNode> ParseMindMap(string source)
    {
        var roots = new List<MindNode>();
        var stack = new List<(int Indent, MindNode Node)>();

        foreach (var rawLine in NormalizeMindMapSource(source).Split('\n'))
        {
            if (string.IsNullOrWhiteSpace(rawLine))
            {
                continue;
            }

            var indent = CountLeadingSpaces(rawLine);
            var node = new MindNode(rawLine.Trim());

            while (stack.Count > 0 && indent <= stack[^1].Indent)
            {
                stack.RemoveAt(stack.Count - 1);
            }

            if (stack.Count == 0)
            {
                roots.Add(node);
            }
            else
            {
                stack[^1].Node.Children.Add(node);
            }

            stack.Add((indent, node));
        }

        return roots;
    }

    private static int CountNodes(MindNode node)
    {
        var count = 1;
        foreach (var child in node.Children)
        {
            count += CountNodes(child);
        }

        return count;
    }

    private static string RenderMindMapHtml(string encodedCode)
    {
        var source = WebUtility.HtmlDecode(encodedCode);
        var roots = ParseMindMap(source);

        if (roots.Count == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder();
        builder.Append("<div class=\"mindmap\"><div class=\"mindmap-forest\">");

        foreach (var root in roots)
        {
            builder.Append("<div class=\"mindmap-tree\">");
            builder.Append("<span class=\"mindmap-node mindmap-root\">")
                .Append(WebUtility.HtmlEncode(root.Text))
                .Append("</span>");
            AppendMindMapChildren(builder, root.Children);
            builder.Append("</div>");
        }

        builder.Append("</div></div>");
        return builder.ToString();
    }

    private static void AppendMindMapChildren(StringBuilder builder, IReadOnlyList<MindNode> children)
    {
        if (children.Count == 0)
        {
            return;
        }

        builder.Append("<ul class=\"mindmap-branch\">");
        foreach (var child in children)
        {
            builder.Append("<li><span class=\"mindmap-node\">")
                .Append(WebUtility.HtmlEncode(child.Text))
                .Append("</span>");
            AppendMindMapChildren(builder, child.Children);
            builder.Append("</li>");
        }

        builder.Append("</ul>");
    }

    // ---------------------------------------------------------------------
    // Checklist parsing
    // ---------------------------------------------------------------------

    private static List<ChecklistItem> ParseChecklistItems(string text)
    {
        var items = new List<ChecklistItem>();

        foreach (var rawLine in (text ?? string.Empty)
                     .Replace("\r\n", "\n")
                     .Replace('\r', '\n')
                     .Split('\n'))
        {
            var line = rawLine.Trim();
            if (line.Length == 0)
            {
                continue;
            }

            if (line.StartsWith("- ", StringComparison.Ordinal))
            {
                line = line[2..].TrimStart();
            }

            var isDone = false;
            if (line.StartsWith("[x]", StringComparison.OrdinalIgnoreCase) ||
                line.StartsWith("☑", StringComparison.Ordinal))
            {
                isDone = true;
                line = line.StartsWith("☑", StringComparison.Ordinal) ? line[1..] : line[3..];
            }
            else if (line.StartsWith("[ ]", StringComparison.Ordinal) ||
                     line.StartsWith("☐", StringComparison.Ordinal))
            {
                line = line.StartsWith("☐", StringComparison.Ordinal) ? line[1..] : line[3..];
            }

            line = line.Trim();
            if (line.Length > 0)
            {
                items.Add(new ChecklistItem(line, isDone));
            }
        }

        return items;
    }

    // ---------------------------------------------------------------------
    // Chrome / theme / status helpers
    // ---------------------------------------------------------------------

    private void UpdateChrome()
    {
        if (_selectedCard is { } selected)
        {
            var left = GetCanvasLeft(selected.Container);
            var top = GetCanvasTop(selected.Container);
            CanvasMetaText.Text = Localization.F(
                    "{0} 个画块 · {1} · 字号 {2:0.#} · X {3:0}",
                    _cards.Count,
                    GetKindLabel(selected.Kind),
                    selected.FontSize,
                    left);
            InspectorMetaText.Text = Localization.F(
                "{0} · {1:0.#}px · ({2:0}, {3:0})",
                GetKindLabel(selected.Kind),
                selected.FontSize,
                left,
                top);

            if (_inspectorMarkdownPreview is not null)
            {
                _inspectorMarkdownPreview.Text = BuildMarkdownBlock(selected).TrimEnd();
            }
        }
        else
        {
            CanvasMetaText.Text = Localization.F("{0} 个画块", _cards.Count);
            InspectorMetaText.Text = Localization.T("未选择画块");
        }

        SourceMetaText.Text = _currentMarkdown.Length == 0
            ? Localization.T("自动生成 · 只读")
            : Localization.F("{0} 字符 · 只读", _currentMarkdown.Length);

        DeleteCardButton.IsEnabled = _selectedCard is not null;
        ExpandCardButton.IsEnabled = _selectedCard is not null;
        CopyMarkdownButton.IsEnabled = _currentMarkdown.Length > 0;
        EmptyHintPanel.Visibility = _cards.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void UpdateThemeButton()
    {
        ToolTipService.SetToolTip(
            ThemeButton,
            Localization.T("切换深色 / 浅色模式"));
    }

    private static string GetKindLabel(BlockKind kind)
    {
        var label = kind switch
        {
            BlockKind.Text => "文本",
            BlockKind.Icon => "图标",
            BlockKind.MindMap => "思维导图",
            BlockKind.Code => "代码",
            BlockKind.Checklist => "清单",
            BlockKind.Divider => "分割线",
            _ => "画块",
        };

        return Localization.T(label);
    }

    private void ShowError(string title, string message)
    {
        StatusInfoBar.Title = Localization.T(title);
        StatusInfoBar.Message = message;
        StatusInfoBar.Severity = InfoBarSeverity.Error;
        StatusInfoBar.IsOpen = true;
    }

    private static Color GetSystemAccentColor()
    {
        try
        {
            var settings = new UISettings();
            return settings.GetColorValue(UIColorType.Accent);
        }
        catch
        {
            return Color.FromArgb(255, 0, 120, 212);
        }
    }

    private SolidColorBrush CreateCardBackgroundBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(246, 32, 32, 32))
            : new SolidColorBrush(Color.FromArgb(252, 255, 255, 255));
    }

    private SolidColorBrush CreateDefaultCardBorderBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(92, 255, 255, 255))
            : new SolidColorBrush(Color.FromArgb(70, 0, 0, 0));
    }

    private SolidColorBrush CreateCodeSurfaceBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(255, 23, 24, 28))
            : new SolidColorBrush(Color.FromArgb(255, 246, 248, 250));
    }

    private SolidColorBrush CreateMindMapNodeBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(255, 38, 39, 45))
            : new SolidColorBrush(Color.FromArgb(255, 244, 246, 252));
    }

    private SolidColorBrush CreateTreeLineBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(150, 120, 128, 150))
            : new SolidColorBrush(Color.FromArgb(130, 120, 130, 155));
    }

    private SolidColorBrush CreateDividerBrush()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark
            ? new SolidColorBrush(Color.FromArgb(180, 210, 210, 210))
            : new SolidColorBrush(Color.FromArgb(160, 80, 80, 80));
    }

    private string GetPreviewTheme()
    {
        return RootGrid.ActualTheme == ElementTheme.Dark ? "dark" : "light";
    }

    // ---------------------------------------------------------------------
    // Markdown -> GitHub-like HTML -> WebView2
    // ---------------------------------------------------------------------

    private static string BuildPreviewHtml(string markdown, string theme)
    {
        var body = string.IsNullOrWhiteSpace(markdown)
            ? """
              <div class="empty">
                <div class="empty-mark">#</div>
                <p>左侧画布还是空的</p>
                <p class="empty-sub">添加文字块，或用「更多块」加入图标、思维导图、代码与清单。</p>
              </div>
              """
            : BuildPreviewBody(markdown);

        return $$"""
            <!DOCTYPE html>
            <html lang="zh-CN" data-theme="{{theme}}">
            <head>
              <meta charset="utf-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1" />
              <meta http-equiv="Content-Security-Policy"
                    content="default-src 'none'; style-src 'unsafe-inline'; img-src data: https:;" />
              <title>EazyMarkdown Preview</title>
              <style>
                :root[data-theme="light"] {
                  color-scheme: light;
                  --bg: #ffffff;
                  --fg: #1f2328;
                  --muted: #59636e;
                  --border: #d1d9e0;
                  --accent: #0969da;
                  --code-bg: #f6f8fa;
                  --quote-bg: #f6f8fa;
                  --table-stripe: #f6f8fa;
                  --selection: #b6d7ff;
                }

                :root[data-theme="dark"] {
                  color-scheme: dark;
                  --bg: #0d1117;
                  --fg: #e6edf3;
                  --muted: #9198a1;
                  --border: #3d444d;
                  --accent: #4493f8;
                  --code-bg: #151b23;
                  --quote-bg: #151b23;
                  --table-stripe: #151b23;
                  --selection: #264f78;
                }

                * {
                  box-sizing: border-box;
                }

                html,
                body {
                  margin: 0;
                  min-height: 100%;
                  background: var(--bg);
                }

                body {
                  color: var(--fg);
                  font-family: "Segoe UI Variable Text", "Segoe UI", -apple-system,
                    BlinkMacSystemFont, "Microsoft YaHei UI", "Microsoft YaHei", sans-serif;
                  font-size: 16px;
                  line-height: 1.75;
                  overflow-wrap: anywhere;
                }

                ::selection {
                  background: var(--selection);
                }

                main {
                  max-width: 880px;
                  margin: 0 auto;
                  padding: 32px 40px 56px;
                }

                h1,
                h2,
                h3,
                h4,
                h5,
                h6 {
                  margin: 1.45em 0 0.55em;
                  font-weight: 650;
                  line-height: 1.25;
                  letter-spacing: -0.01em;
                }

                h1:first-child,
                h2:first-child,
                h3:first-child,
                p:first-child,
                blockquote:first-child,
                pre:first-child {
                  margin-top: 0;
                }

                h1 {
                  padding-bottom: 0.3em;
                  border-bottom: 1px solid var(--border);
                  font-size: 2em;
                }

                h2 {
                  padding-bottom: 0.25em;
                  border-bottom: 1px solid var(--border);
                  font-size: 1.5em;
                }

                h3 { font-size: 1.25em; }
                h4 { font-size: 1em; }
                h5 { font-size: 0.875em; }
                h6 { color: var(--muted); font-size: 0.85em; }

                p {
                  margin: 0 0 1em;
                }

                a {
                  color: var(--accent);
                  text-decoration: none;
                }

                a:hover {
                  text-decoration: underline;
                }

                strong {
                  font-weight: 650;
                }

                blockquote {
                  margin: 0 0 1em;
                  padding: 0.5em 1em;
                  color: var(--muted);
                  background: var(--quote-bg);
                  border-left: 4px solid var(--accent);
                  border-radius: 0 8px 8px 0;
                }

                blockquote > :last-child {
                  margin-bottom: 0;
                }

                blockquote strong:first-child {
                  color: var(--fg);
                  font-size: 1.05em;
                }

                ul,
                ol {
                  margin: 0 0 1em;
                  padding-left: 2em;
                }

                li + li {
                  margin-top: 0.3em;
                }

                li > p {
                  margin-bottom: 0.5em;
                }

                .task-list-item {
                  list-style: none;
                }

                .task-list-item input[type="checkbox"] {
                  margin: 0 0.45em 0 -1.35em;
                  vertical-align: middle;
                }

                code {
                  padding: 0.18em 0.4em;
                  background: var(--code-bg);
                  border-radius: 6px;
                  font-family: "Cascadia Code", "Cascadia Mono", Consolas,
                    "Courier New", monospace;
                  font-size: 0.86em;
                }

                pre {
                  margin: 0 0 1em;
                  padding: 16px;
                  overflow: auto;
                  background: var(--code-bg);
                  border: 1px solid var(--border);
                  border-radius: 8px;
                  line-height: 1.55;
                }

                pre code {
                  padding: 0;
                  background: transparent;
                  border-radius: 0;
                  font-size: 0.875em;
                  white-space: pre;
                }

                hr {
                  height: 1px;
                  margin: 1.8em 0;
                  background: var(--border);
                  border: 0;
                }

                table {
                  display: block;
                  width: max-content;
                  max-width: 100%;
                  margin: 0 0 1em;
                  overflow: auto;
                  border-collapse: collapse;
                  border-spacing: 0;
                }

                th,
                td {
                  padding: 7px 13px;
                  border: 1px solid var(--border);
                }

                th {
                  font-weight: 650;
                  background: var(--code-bg);
                }

                tr:nth-child(even) td {
                  background: var(--table-stripe);
                }

                img {
                  max-width: 100%;
                  height: auto;
                  border-radius: 6px;
                }

                del {
                  color: var(--muted);
                }

                .mindmap {
                  margin: 0 0 1.2em;
                  padding: 18px;
                  overflow: auto;
                  background: var(--code-bg);
                  border: 1px solid var(--border);
                  border-radius: 12px;
                }

                .mindmap-forest {
                  display: flex;
                  min-width: 0;
                  flex-direction: column;
                  gap: 16px;
                }

                .mindmap-tree {
                  display: flex;
                  min-width: 0;
                  align-items: flex-start;
                  flex-wrap: wrap;
                  gap: 4px 0;
                }

                .mindmap-node {
                  display: inline-block;
                  max-width: min(300px, 80vw);
                  padding: 5px 12px;
                  color: var(--fg);
                  background: var(--bg);
                  border: 1px solid var(--border);
                  border-radius: 999px;
                  font-size: 13px;
                  line-height: 1.5;
                  overflow-wrap: anywhere;
                  white-space: normal;
                }

                .mindmap-root {
                  flex: 0 0 auto;
                  max-width: min(340px, 84vw);
                  color: #ffffff;
                  background: var(--accent);
                  border-color: transparent;
                  font-weight: 650;
                }

                .mindmap-branch {
                  flex: 1 1 260px;
                  min-width: 0;
                  margin: 0;
                  padding-left: 26px;
                  list-style: none;
                  border-left: 2px solid var(--border);
                }

                .mindmap-branch li {
                  position: relative;
                  padding: 4px 0 4px 20px;
                }

                .mindmap-branch li::before {
                  position: absolute;
                  top: 1.05em;
                  left: 0;
                  width: 20px;
                  height: 2px;
                  background: var(--border);
                  content: "";
                }

                .mindmap-branch ul {
                  margin-top: 2px;
                }

                .mindmap-branch .mindmap-branch .mindmap-node {
                  background: var(--quote-bg);
                  border-radius: 9px;
                }

                .empty {
                  display: flex;
                  min-height: 55vh;
                  flex-direction: column;
                  align-items: center;
                  justify-content: center;
                  color: var(--muted);
                  text-align: center;
                }

                .empty-mark {
                  display: flex;
                  width: 64px;
                  height: 64px;
                  margin-bottom: 18px;
                  align-items: center;
                  justify-content: center;
                  color: var(--accent);
                  background: var(--code-bg);
                  border: 1px solid var(--border);
                  border-radius: 18px;
                  font-family: Consolas, monospace;
                  font-size: 30px;
                  font-weight: 700;
                }

                .empty p {
                  margin: 0.15em 0;
                  color: var(--fg);
                  font-size: 15px;
                  font-weight: 600;
                }

                .empty .empty-sub {
                  color: var(--muted);
                  font-size: 13px;
                  font-weight: 400;
                }

                @media (max-width: 640px) {
                  main {
                    padding: 22px 18px 40px;
                  }

                  body {
                    font-size: 15px;
                  }

                  .mindmap {
                    padding: 12px;
                  }

                  .mindmap-tree {
                    display: block;
                  }

                  .mindmap-branch {
                    margin-top: 5px;
                    padding-left: 16px;
                  }

                  .mindmap-node {
                    max-width: 100%;
                  }
                }
              </style>
            </head>
            <body>
              <main>
            {{body}}
              </main>
            </body>
            </html>
            """;
    }

    private static string BuildPreviewBody(string markdown)
    {
        var html = Markdown.ToHtml(markdown, MarkdownPipeline);

        // Convert our custom ```mindmap fences into a pure-CSS tree. The content
        // is already HTML-escaped by Markdig, so decode it, parse it, then encode
        // each node label again when rendering.
        return MindMapCodeBlockRegex.Replace(html, match =>
            RenderMindMapHtml(match.Groups["code"].Value));
    }

    // ---------------------------------------------------------------------
    // Card model
    // ---------------------------------------------------------------------

    private sealed class MarkdownCard
    {
        public MarkdownCard(Border container)
        {
            Container = container;
        }

        public Border Container { get; }

        public Guid Id { get; } = Guid.NewGuid();

        public FrameworkElement? Content { get; set; }

        public TextBlock? TextView { get; set; }

        public BlockKind Kind { get; set; }

        public string Text { get; set; } = string.Empty;

        public string Secondary { get; set; } = string.Empty;

        public string Icon { get; set; } = "✨";

        public string Language { get; set; } = "text";

        public List<ChecklistItem> Items { get; } = new();

        public Dictionary<string, Point> MindMapPositions { get; } = new();

        public double FontSize { get; set; } = 16.0;

        public double DragStartLeft { get; set; }

        public double DragStartTop { get; set; }

        public double DragStartFontSize { get; set; }
    }

    private sealed class ChecklistItem
    {
        public ChecklistItem(string text, bool isDone)
        {
            Text = text;
            IsDone = isDone;
        }

        public string Text { get; set; }

        public bool IsDone { get; set; }
    }

    private sealed class MindNode
    {
        public MindNode(string text)
        {
            Text = text;
        }

        public string Text { get; }

        public List<MindNode> Children { get; } = new();
    }
}