namespace SilverPalaceTool;

public sealed class ResolutionPreset
{
    public ResolutionPreset(string name, string label, int width, int height)
    {
        Name = name;
        Label = label;
        Width = width;
        Height = height;
    }

    public string Name { get; }
    public string Label { get; }
    public string PixelSize => $"{Width} × {Height}";
    public string ActionTip => $"将游戏客户区调整为 {PixelSize}（窗口化或无边框窗口模式）";
    public int Width { get; }
    public int Height { get; }
}

public sealed class ResolutionGroup
{
    public ResolutionGroup(string title, string subtitle, IReadOnlyList<ResolutionPreset> presets)
    {
        Title = title;
        Subtitle = subtitle;
        Presets = presets;
    }

    public string Title { get; }
    public string Subtitle { get; }
    public string CountText => $"{Presets.Count} 项";
    public IReadOnlyList<ResolutionPreset> Presets { get; }
}

/// <summary>
/// 720p–4K 范围内常见的 PC 游戏分辨率，按画面比例分组。
/// 所有预设均指游戏窗口的客户区像素尺寸，不高于 4K UHD（3840 × 2160）。
/// </summary>
public static class ResolutionCatalog
{
    public static IReadOnlyList<ResolutionGroup> Groups { get; } =
    [
        new ResolutionGroup(
            "16:9 主流宽屏",
            "显示器与电视最常用",
            [
                new ResolutionPreset("720p / HD", "高清 · 竞技网游常用", 1280, 720),
                new ResolutionPreset("768p / WXGA", "笔记本与老款显示器", 1366, 768),
                new ResolutionPreset("900p / HD+", "高清+ · 轻量游戏", 1600, 900),
                new ResolutionPreset("1080p / Full HD", "全高清 · 主流基准", 1920, 1080),
                new ResolutionPreset("1440p / QHD", "2K 级超清 · 画质进阶", 2560, 1440),
                new ResolutionPreset("2160p / 4K UHD", "4K 超高清", 3840, 2160),
            ]),
        new ResolutionGroup(
            "16:10 高效宽屏",
            "笔记本与设计屏常见",
            [
                new ResolutionPreset("WXGA / 800p", "16:10 笔记本", 1280, 800),
                new ResolutionPreset("WXGA+ / 900p", "16:10 高分屏", 1440, 900),
                new ResolutionPreset("WSXGA+ / 1050p", "16:10 经典高分", 1680, 1050),
                new ResolutionPreset("WUXGA / 1200p", "16:10 全高清+", 1920, 1200),
                new ResolutionPreset("WQXGA / 1600p", "16:10 2.5K", 2560, 1600),
            ]),
        new ResolutionGroup(
            "21:9 带鱼屏",
            "超宽屏沉浸视野",
            [
                new ResolutionPreset("UW-FHD / 1080p", "21:9 宽屏入门", 2560, 1080),
                new ResolutionPreset("UWQHD / 1440p", "21:9 2K 带鱼屏", 3440, 1440),
                new ResolutionPreset("UWQHD+ / 1600p", "21:9 4K 级带鱼屏", 3840, 1600),
            ]),
        new ResolutionGroup(
            "4:3 经典比例",
            "怀旧游戏与拉伸电竞",
            [
                new ResolutionPreset("SXGA− / 960p", "4:3 经典电竞", 1280, 960),
                new ResolutionPreset("UXGA / 1200p", "4:3 大屏经典", 1600, 1200),
            ]),
    ];

    public static IReadOnlyList<ResolutionPreset> AllPresets { get; } =
        Groups.SelectMany(group => group.Presets).ToArray();
}
