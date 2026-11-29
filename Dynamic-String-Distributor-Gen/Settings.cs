using System.Collections.Generic;
using Mutagen.Bethesda.Synthesis.Settings;

namespace DynamicStringDistributorGen;

/// <summary>
/// Synthesis GUI 里展示的设置项。写在 <c>Data/&lt;Profile&gt;/Synthesis/&lt;Patcher&gt;/Settings/settings.json</c>。
/// </summary>
public class Settings
{
    [SynthesisSettingName("DSD 配置根目录")]
    [SynthesisTooltip(
        "指向 DynamicStringDistributor 这个文件夹本身，不是它的父目录。\n" +
        "留空 = 补丁 esp 旁边，即 <补丁输出目录>\\SKSE\\Plugins\\DynamicStringDistributor。\n" +
        "若你的 MO2 模组装在别处，填它的绝对路径，例如：\n" +
        "  D:\\MO2\\mods\\DSD 自动汉化\\SKSE\\Plugins\\DynamicStringDistributor")]
    public string? OutputRoot { get; set; }

    [SynthesisSettingName("跳过没有本地化的插件")]
    [SynthesisTooltip(
        "开启后只处理用了本地化的插件（TES4 头 0x80 标志）。\n" +
        "非本地化插件的文本内联在 esp 里、只有一种语言，做不出中英对照，一并跳过。\n" +
        "默认开启。")]
    public bool SkipNonLocalizedPlugins { get; set; } = true;

    [SynthesisSettingName("只处理这些插件")]
    [SynthesisTooltip(
        "留空 = 处理整个加载列表。\n" +
        "填了就只处理列表里的插件（写完整文件名，如 Skyrim.esm）。")]
    public List<string> OnlyPlugins { get; set; } = new();

    [SynthesisSettingName("排除这些插件")]
    [SynthesisTooltip("列表里的插件会被跳过（写完整文件名，如 Update.esm）。")]
    public List<string> ExcludePlugins { get; set; } = new();

    [SynthesisSettingName("跳过中英相同的条目")]
    [SynthesisTooltip(
        "中文和英文一模一样时，替换没有意义，不写进 JSON。\n" +
        "能显著减小文件体积（实测约 2.5% 的条目属于这种）。默认开启。")]
    public bool SkipIdenticalText { get; set; } = true;

    [SynthesisSettingName("生成的文件名")]
    [SynthesisTooltip(
        "每个插件文件夹下生成的 JSON 文件名。\n" +
        "DSD 在同一文件夹内按文件名 Z→A 处理、先处理的优先级更高，\n" +
        "所以这里故意用 A 开头，让你手写的修正文件（如 Z_Manual.json）能盖过自动生成的。")]
    public string FileName { get; set; } = "AutoChinese.json";

    [SynthesisSettingName("带缩进输出")]
    [SynthesisTooltip("便于人工检查，但文件会大不少。默认关闭。")]
    public bool Indented { get; set; }

    [SynthesisSettingName("文本类型开关")]
    [SynthesisTooltip(
        "DSD 共支持 67 种文本类型，这里逐项控制是否生成。\n" +
        "全部默认开启。只想翻名称就关掉 DESC 组；嫌文件太大可关掉 BOOK CNAM / INFO NAM1。")]
    public DsdTypeToggles Types { get; set; } = new();
}
