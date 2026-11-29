using System.Collections.Generic;
using Mutagen.Bethesda.Synthesis.Settings;

namespace DynamicStringDistributorGen;

/// <summary>
/// Synthesis GUI 里展示的设置项。写在 <c>Data/&lt;Profile&gt;/Synthesis/&lt;Patcher&gt;/Settings/settings.json</c>。
/// </summary>
public class Settings
{
    [SynthesisSettingName("DSD 输出位置")]
    public string? OutputRoot { get; set; }

    [SynthesisSettingName("只处理这些插件")]
    [SynthesisTooltip(
        "留空 = 处理整个加载列表。\n" +
        "填了就只处理这里列出的插件，多个用分号 ; 隔开，写完整文件名。\n" +
        "例：Skyrim.esm;Update.esm;MyMod.esp")]
    public string OnlyPlugins { get; set; } = string.Empty;

    [SynthesisSettingName("JSON 是否开启缩进")]
    public bool Indented { get; set; } = true;

    [SynthesisSettingName("文本类型开关")]
    [SynthesisTooltip(
        "DSD 共支持 67 种文本类型，这里逐项控制是否生成。\n" +
        "全部默认开启。只想翻名称就关掉 DESC 组；嫌文件太大可关掉 BOOK CNAM / INFO NAM1。")]
    public DsdTypeToggles Types { get; set; } = new();
}
