using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.ApplicationModel.DataTransfer;
using Windows.Graphics;

namespace EazyMarkdown;

public sealed partial class CardWindow : Window
{
    private static readonly string[] IconChoices =
    {
        "✨", "🚀", "💡", "🎯", "📌", "⚙️", "✅", "⚠️",
        "📚", "🧠", "🔥", "❤️", "🛠️", "🧩", "🌈", "⭐",
    };

    private readonly Action<CardSnapshot> _onChanged;
    private readonly Action _onClosed;
    private readonly DispatcherQueueTimer _syncTimer;

    private CardSnapshot _snapshot;
    private bool _isUpdating;
    private bool _isClosed;
    private TextBox? _titleEditor;
    private TextBox? _bodyEditor;
    private TextBox? _languageEditor;
    private TextBox? _codeEditor;
    private TextBox? _mindMapEditor;
    private ComboBox? _iconPicker;
    private NumberBox? _fontSizeBox;
    private StackPanel? _checklistHost;

    public CardWindow(
        CardSnapshot snapshot,
        ElementTheme theme,
        Action<CardSnapshot> onChanged,
        Action onClosed)
    {
        InitializeComponent();

        _snapshot = snapshot;
        _onChanged = onChanged;
        _onClosed = onClosed;

        RootGrid.RequestedTheme = theme;
        var kindTitle = Localization.T(GetKindTitle(snapshot.Kind));
        Title = $"EazyMarkdown · {kindTitle} · {Localization.T("放大编辑")}";
        WindowTitleText.Text = $"{kindTitle} · {Localization.T("放大编辑")}";
        WindowSubtitleText.Text = Localization.T("二级窗口 · 修改实时同步到主画布、Markdown 与预览");
        KindBadgeText.Text = snapshot.Kind.ToString().ToUpperInvariant();

        _syncTimer = DispatcherQueue.CreateTimer();
        _syncTimer.Interval = TimeSpan.FromMilliseconds(120);
        _syncTimer.IsRepeating = false;
        _syncTimer.Tick += (_, _) => FlushToMain();

        Closed += (_, _) =>
        {
            _isClosed = true;
            _syncTimer.Stop();
            _onClosed();
        };

        TryApplyBackdrop();
        ConfigureWindow();
        BuildEditor();
        Localization.ApplyToVisualTree(RootGrid);
        RootGrid.Loaded += (_, _) => Localization.ApplyToVisualTree(RootGrid);
    }

    public Guid CardId => _snapshot.Id;

    public void UpdateFromMain(CardSnapshot snapshot)
    {
        if (_isClosed || SnapshotsEqual(_snapshot, snapshot))
        {
            return;
        }

        _isUpdating = true;
        _snapshot = snapshot;
        BuildEditor();
        Localization.ApplyToVisualTree(RootGrid);
        DispatcherQueue.TryEnqueue(() => Localization.ApplyToVisualTree(RootGrid));
        _isUpdating = false;
        SyncStatusText.Text = Localization.T("已从主窗口同步");
    }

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
            }
        }
    }

    private void ConfigureWindow()
    {
        try
        {
            var appWindow = AppWindow;
            var area = Microsoft.UI.Windowing.DisplayArea.GetFromWindowId(
                appWindow.Id,
                Microsoft.UI.Windowing.DisplayAreaFallback.Nearest);
            var width = Math.Clamp((int)(area.WorkArea.Width * 0.48), 640, 900);
            var height = Math.Clamp((int)(area.WorkArea.Height * 0.8), 620, 900);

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
        }
    }

    private void BuildEditor()
    {
        _isUpdating = true;
        EditorHost.Children.Clear();
        _titleEditor = null;
        _bodyEditor = null;
        _languageEditor = null;
        _codeEditor = null;
        _mindMapEditor = null;
        _iconPicker = null;
        _fontSizeBox = null;
        _checklistHost = null;

        _fontSizeBox = new NumberBox
        {
            Header = "字号",
            Minimum = 10,
            Maximum = 72,
            SmallChange = 1,
            SpinButtonPlacementMode = NumberBoxSpinButtonPlacementMode.Compact,
            Value = Math.Round(_snapshot.FontSize, 1),
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        _fontSizeBox.ValueChanged += (_, _) =>
        {
            if (_isUpdating || double.IsNaN(_fontSizeBox.Value))
            {
                return;
            }

            _snapshot = _snapshot with
            {
                FontSize = Math.Clamp(Math.Round(_fontSizeBox.Value, 1), 10, 72),
            };
            QueueChange();
        };
        EditorHost.Children.Add(_fontSizeBox);

        switch (_snapshot.Kind)
        {
            case BlockKind.Text:
                BuildTextEditor();
                break;
            case BlockKind.Icon:
                BuildIconEditor();
                break;
            case BlockKind.MindMap:
                BuildMindMapEditor();
                break;
            case BlockKind.Code:
                BuildCodeEditor();
                break;
            case BlockKind.Checklist:
                BuildChecklistEditor();
                break;
            case BlockKind.Divider:
                EditorHost.Children.Add(new TextBlock
                {
                    Text = "分割线固定生成 ---。可以在主窗口调整位置，或直接删除。",
                    TextWrapping = TextWrapping.Wrap,
                    Opacity = 0.7,
                });
                break;
        }

        EditorHost.Children.Add(new TextBlock
        {
            Text = "提示：这里的修改会实时同步到主窗口的画布、源码和网页预览。",
            FontSize = 11,
            Opacity = 0.55,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 4, 0, 8),
        });

        _isUpdating = false;
    }

    private void BuildTextEditor()
    {
        _titleEditor = CreateMultilineEditor(_snapshot.Text, "输入卡片文字…", 360);
        _titleEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Text = _titleEditor.Text };
            QueueChange();
        };
        AddSection("全部文字", _titleEditor);
    }

    private void BuildIconEditor()
    {
        _iconPicker = new ComboBox
        {
            Header = "图标",
            ItemsSource = IconChoices,
            SelectedItem = IconChoices.Contains(_snapshot.Icon) ? _snapshot.Icon : IconChoices[0],
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        _iconPicker.SelectionChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Icon = _iconPicker.SelectedItem as string ?? "✨" };
            QueueChange();
        };
        EditorHost.Children.Add(_iconPicker);

        _titleEditor = new TextBox
        {
            Header = "标题",
            Text = _snapshot.Text,
            PlaceholderText = "图标卡片标题",
            FontSize = 16,
        };
        _titleEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Text = _titleEditor.Text };
            QueueChange();
        };
        EditorHost.Children.Add(_titleEditor);

        _bodyEditor = CreateMultilineEditor(_snapshot.Secondary, "图标卡片的说明（可选）", 150);
        _bodyEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Secondary = _bodyEditor.Text };
            QueueChange();
        };
        AddSection("说明", _bodyEditor);
    }

    private void BuildMindMapEditor()
    {
        _mindMapEditor = CreateMultilineEditor(_snapshot.Text, "中心主题\n  子主题\n    子分支", 380);
        _mindMapEditor.FontFamily = new FontFamily("Consolas");
        _mindMapEditor.FontSize = 13;
        _mindMapEditor.TextWrapping = TextWrapping.NoWrap;
        ScrollViewer.SetHorizontalScrollBarVisibility(_mindMapEditor, ScrollBarVisibility.Auto);
        _mindMapEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Text = _mindMapEditor.Text };
            QueueChange();
        };
        AddSection("思维导图源码", _mindMapEditor);
        EditorHost.Children.Add(new TextBlock
        {
            Text = "每 2 个空格表示一级缩进。更自由的拖线 / 节点编排在主窗口的属性面板中完成。",
            FontSize = 11,
            Opacity = 0.6,
            TextWrapping = TextWrapping.Wrap,
        });
    }

    private void BuildCodeEditor()
    {
        _languageEditor = new TextBox
        {
            Header = "语言",
            Text = _snapshot.Language,
            PlaceholderText = "csharp / python / json",
        };
        _languageEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Language = _languageEditor.Text };
            QueueChange();
        };
        EditorHost.Children.Add(_languageEditor);

        _codeEditor = CreateMultilineEditor(_snapshot.Text, "输入代码…", 340);
        _codeEditor.FontFamily = new FontFamily("Consolas");
        _codeEditor.FontSize = 13;
        _codeEditor.TextWrapping = TextWrapping.NoWrap;
        ScrollViewer.SetHorizontalScrollBarVisibility(_codeEditor, ScrollBarVisibility.Auto);
        _codeEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Text = _codeEditor.Text };
            QueueChange();
        };
        AddSection("代码", _codeEditor);

        var copyButton = new Button
        {
            Content = "一键复制代码",
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        copyButton.Click += (_, _) => CopyText(_snapshot.Text, Localization.T("代码已复制"));
        EditorHost.Children.Add(copyButton);
    }

    private void BuildChecklistEditor()
    {
        _titleEditor = new TextBox
        {
            Header = "清单标题",
            Text = _snapshot.Text,
            PlaceholderText = "任务清单",
        };
        _titleEditor.TextChanged += (_, _) =>
        {
            if (_isUpdating)
            {
                return;
            }

            _snapshot = _snapshot with { Text = _titleEditor.Text };
            QueueChange();
        };
        EditorHost.Children.Add(_titleEditor);

        _checklistHost = new StackPanel { Spacing = 6 };
        EditorHost.Children.Add(new TextBlock
        {
            Text = "清单条目",
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Opacity = 0.7,
        });
        EditorHost.Children.Add(_checklistHost);
        BuildChecklistRows();

        var addButton = new Button
        {
            Content = "＋ 添加条目",
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        addButton.Click += (_, _) =>
        {
            var items = _snapshot.Items.ToList();
            items.Add(new ChecklistItemSnapshot("新条目", false));
            _snapshot = _snapshot with { Items = items };
            QueueChange();
            BuildChecklistRows();
        };
        EditorHost.Children.Add(addButton);
    }

    private void BuildChecklistRows()
    {
        if (_checklistHost is null)
        {
            return;
        }

        _isUpdating = true;
        _checklistHost.Children.Clear();

        for (var index = 0; index < _snapshot.Items.Count; index++)
        {
            var itemIndex = index;
            var item = _snapshot.Items[index];

            var check = new CheckBox
            {
                IsChecked = item.IsDone,
                MinWidth = 0,
                Padding = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
            };
            check.Checked += (_, _) => UpdateChecklistItem(itemIndex, item.Text, true);
            check.Unchecked += (_, _) => UpdateChecklistItem(itemIndex, item.Text, false);

            var text = new TextBox
            {
                Text = item.Text,
                FontSize = 13,
                MinHeight = 32,
                Padding = new Thickness(7, 4, 7, 4),
                IsSpellCheckEnabled = false,
                IsTextPredictionEnabled = false,
            };
            text.TextChanged += (_, _) =>
            {
                if (_isUpdating)
                {
                    return;
                }

                UpdateChecklistItem(itemIndex, text.Text, item.IsDone);
            };

            var delete = new Button
            {
                Content = "×",
                Width = 30,
                Height = 30,
                Padding = new Thickness(0),
                FontSize = 18,
                CornerRadius = new CornerRadius(7),
            };
            delete.Click += (_, _) =>
            {
                var items = _snapshot.Items.ToList();
                if (itemIndex >= 0 && itemIndex < items.Count)
                {
                    items.RemoveAt(itemIndex);
                    _snapshot = _snapshot with { Items = items };
                    QueueChange();
                    BuildChecklistRows();
                }
            };

            var row = new Grid { ColumnSpacing = 6 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(check);
            Grid.SetColumn(text, 1);
            row.Children.Add(text);
            Grid.SetColumn(delete, 2);
            row.Children.Add(delete);

            if (item.IsDone)
            {
                text.Opacity = 0.55;
            }

            _checklistHost.Children.Add(row);
        }

        _isUpdating = false;
    }

    private void UpdateChecklistItem(int index, string text, bool isDone)
    {
        if (_isUpdating)
        {
            return;
        }

        var items = _snapshot.Items.ToList();
        if (index < 0 || index >= items.Count)
        {
            return;
        }

        items[index] = new ChecklistItemSnapshot(text, isDone);
        _snapshot = _snapshot with { Items = items };
        QueueChange();
    }

    private void AddSection(string label, FrameworkElement control)
    {
        var panel = new StackPanel { Spacing = 6 };
        panel.Children.Add(new TextBlock
        {
            Text = label,
            FontSize = 12,
            FontWeight = FontWeights.SemiBold,
            Opacity = 0.7,
        });
        panel.Children.Add(control);
        EditorHost.Children.Add(panel);
    }

    private static TextBox CreateMultilineEditor(string text, string placeholder, double minHeight)
    {
        var editor = new TextBox
        {
            Text = text,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            MinHeight = minHeight,
            MaxHeight = 620,
            PlaceholderText = placeholder,
            IsSpellCheckEnabled = false,
            IsTextPredictionEnabled = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
        };
        ScrollViewer.SetVerticalScrollBarVisibility(editor, ScrollBarVisibility.Auto);
        return editor;
    }

    private void QueueChange()
    {
        if (_isUpdating || _isClosed)
        {
            return;
        }

        SyncStatusText.Text = Localization.T("正在同步…");
        _syncTimer.Stop();
        _syncTimer.Start();
    }

    private void FlushToMain()
    {
        if (_isClosed)
        {
            return;
        }

        _onChanged(_snapshot);
        SyncStatusText.Text = Localization.T("已同步到主窗口");
    }

    private void CopyText(string text, string message)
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
            StatusInfoBar.Message = message;
            StatusInfoBar.Severity = InfoBarSeverity.Success;
            StatusInfoBar.IsOpen = true;
        }
        catch (Exception ex)
        {
            StatusInfoBar.Title = Localization.T("复制失败");
            StatusInfoBar.Message = ex.Message;
            StatusInfoBar.Severity = InfoBarSeverity.Error;
            StatusInfoBar.IsOpen = true;
        }
    }

    private static string GetKindTitle(BlockKind kind)
    {
        return kind switch
        {
            BlockKind.Text => "文字块",
            BlockKind.Icon => "图标块",
            BlockKind.MindMap => "思维导图",
            BlockKind.Code => "代码块",
            BlockKind.Checklist => "清单块",
            BlockKind.Divider => "分割线",
            _ => "画块",
        };
    }

    private static bool SnapshotsEqual(CardSnapshot left, CardSnapshot right)
    {
        if (left.Id != right.Id ||
            left.Kind != right.Kind ||
            left.Text != right.Text ||
            left.Secondary != right.Secondary ||
            left.Icon != right.Icon ||
            left.Language != right.Language ||
            Math.Abs(left.FontSize - right.FontSize) > 0.01 ||
            left.Items.Count != right.Items.Count)
        {
            return false;
        }

        for (var i = 0; i < left.Items.Count; i++)
        {
            if (left.Items[i] != right.Items[i])
            {
                return false;
            }
        }

        return true;
    }
}