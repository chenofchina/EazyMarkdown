using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Globalization;

namespace EazyMarkdown;

public sealed record LanguageOption(string Code, string NativeName, string EnglishName)
{
    public override string ToString() => NativeName;
}

public static class Localization
{
    public const string DefaultLanguage = "zh-Hans";

    public static string CurrentLanguage { get; private set; } = DefaultLanguage;

    public static IReadOnlyList<LanguageOption> Languages { get; } = new[]
    {
        new LanguageOption("zh-Hans", "简体中文", "Simplified Chinese"),
        new LanguageOption("zh-Hant", "繁體中文", "Traditional Chinese"),
        new LanguageOption("en", "English", "English"),
        new LanguageOption("es", "Español", "Spanish"),
    };

    private static Dictionary<string, Dictionary<string, string>> _translations = new();
    private static bool _loaded;

    public static void Initialize(string[] args)
    {
        LoadTranslations();

        var commandLineLanguage = TryReadCommandLineLanguage(args);
        var savedLanguage = TryReadSavedLanguage();
        var cultureLanguage = TryDetectCultureLanguage();

        CurrentLanguage = NormalizeLanguage(
            commandLineLanguage ?? savedLanguage ?? cultureLanguage ?? DefaultLanguage);
        ApplyFrameworkLanguage(CurrentLanguage);
    }

    public static void SetLanguage(string language)
    {
        CurrentLanguage = NormalizeLanguage(language);
        TrySaveLanguage(CurrentLanguage);
    }

    public static string T(string source)
    {
        if (string.IsNullOrEmpty(source) || CurrentLanguage == DefaultLanguage)
        {
            return source;
        }

        if (_translations.TryGetValue(CurrentLanguage, out var map) &&
            map.TryGetValue(source, out var translated) &&
            !string.IsNullOrWhiteSpace(translated))
        {
            return translated;
        }

        return source;
    }

    public static string F(string source, params object?[] args)
    {
        try
        {
            return string.Format(T(source), args);
        }
        catch (FormatException)
        {
            return T(source);
        }
    }

    private static void ApplyFrameworkLanguage(string language)
    {
        var cultureTag = language switch
        {
            "zh-Hant" => "zh-TW",
            "en" => "en-US",
            "es" => "es-ES",
            _ => "zh-CN",
        };

        try
        {
            ApplicationLanguages.PrimaryLanguageOverride = cultureTag;
        }
        catch
        {
        }

        try
        {
            var culture = CultureInfo.GetCultureInfo(cultureTag);
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        catch
        {
        }
    }

    public static LanguageOption GetCurrentOption()
    {
        return Languages.FirstOrDefault(option => option.Code == CurrentLanguage) ?? Languages[0];
    }

    public static string NormalizeLanguage(string? language)
    {
        var value = (language ?? string.Empty).Trim().ToLowerInvariant();

        if (value is "zh-hant" or "zh-tw" or "zh-hk" or "zh-mo" ||
            value.StartsWith("zh-hant-", StringComparison.Ordinal) ||
            value.StartsWith("zh-tw-", StringComparison.Ordinal) ||
            value.StartsWith("zh-hk-", StringComparison.Ordinal))
        {
            return "zh-Hant";
        }

        if (value.StartsWith("zh", StringComparison.Ordinal))
        {
            return "zh-Hans";
        }

        if (value.StartsWith("es", StringComparison.Ordinal))
        {
            return "es";
        }

        if (value.StartsWith("en", StringComparison.Ordinal))
        {
            return "en";
        }

        return DefaultLanguage;
    }

    public static void ApplyToVisualTree(DependencyObject root)
    {
        ApplyToElement(root);

        if (root is TextBox or NumberBox or ComboBox or WebView2 or Canvas)
        {
            return;
        }

        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            ApplyToVisualTree(VisualTreeHelper.GetChild(root, i));
        }
    }

    private static void ApplyToElement(DependencyObject element)
    {
        switch (element)
        {
            case TextBlock textBlock:
                textBlock.Text = T(textBlock.Text);
                break;

            case TextBox textBox:
                textBox.Header = TranslateObject(textBox.Header);
                textBox.PlaceholderText = T(textBox.PlaceholderText);
                break;

            case NumberBox numberBox:
                numberBox.Header = TranslateObject(numberBox.Header);
                break;

            case ComboBox comboBox:
                comboBox.Header = TranslateObject(comboBox.Header);
                comboBox.PlaceholderText = T(comboBox.PlaceholderText);
                break;

            case ToggleSwitch toggle:
                toggle.Header = TranslateObject(toggle.Header);
                toggle.OnContent = TranslateObject(toggle.OnContent);
                toggle.OffContent = TranslateObject(toggle.OffContent);
                break;

            case InfoBar infoBar:
                infoBar.Title = T(infoBar.Title);
                infoBar.Message = T(infoBar.Message);
                break;

            case Button button when button.Content is string content:
                button.Content = T(content);
                break;
        }

        if (element is FrameworkElement frameworkElement)
        {
            var toolTip = ToolTipService.GetToolTip(frameworkElement);
            if (toolTip is string toolTipText)
            {
                ToolTipService.SetToolTip(frameworkElement, T(toolTipText));
            }
        }
    }

    private static object TranslateObject(object? value)
    {
        return value is string text ? T(text) : value ?? string.Empty;
    }

    private static void LoadTranslations()
    {
        if (_loaded)
        {
            return;
        }

        _loaded = true;

        try
        {
            using var stream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("EazyMarkdown.Localization.json");
            if (stream is null)
            {
                return;
            }

            _translations = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(stream)
                ?? new Dictionary<string, Dictionary<string, string>>();
        }
        catch
        {
            _translations = new Dictionary<string, Dictionary<string, string>>();
        }
    }

    private static string? TryReadCommandLineLanguage(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg.StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
            {
                return arg["--lang=".Length..];
            }

            if (string.Equals(arg, "--lang", StringComparison.OrdinalIgnoreCase) &&
                i + 1 < args.Length)
            {
                return args[i + 1];
            }
        }

        return null;
    }

    private static string? TryReadSavedLanguage()
    {
        try
        {
            var path = GetSettingsPath();
            return File.Exists(path) ? File.ReadAllText(path).Trim() : null;
        }
        catch
        {
            return null;
        }
    }

    private static void TrySaveLanguage(string language)
    {
        try
        {
            var path = GetSettingsPath();
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, language);
        }
        catch
        {
        }
    }

    private static string GetSettingsPath()
    {
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EazyMarkdown",
            "language.txt");
    }

    private static string? TryDetectCultureLanguage()
    {
        try
        {
            var culture = CultureInfo.CurrentUICulture;
            if (culture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            {
                return culture.Name.Contains("Hant", StringComparison.OrdinalIgnoreCase) ||
                       culture.Name.Contains("TW", StringComparison.OrdinalIgnoreCase) ||
                       culture.Name.Contains("HK", StringComparison.OrdinalIgnoreCase) ||
                       culture.Name.Contains("MO", StringComparison.OrdinalIgnoreCase)
                    ? "zh-Hant"
                    : "zh-Hans";
            }

            return culture.TwoLetterISOLanguageName is "en" or "es"
                ? culture.TwoLetterISOLanguageName
                : "en";
        }
        catch
        {
            return null;
        }
    }
}