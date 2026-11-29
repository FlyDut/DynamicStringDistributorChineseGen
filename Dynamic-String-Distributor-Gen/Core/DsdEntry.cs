using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// DSD 运行时读取的一条配置项，对应 <c>Data/SKSE/Plugins/DynamicStringDistributor/&lt;插件&gt;/*.json</c>
/// 数组里的一个对象。
///
/// 字段集来源于 DSD 的 <c>ParseData</c> 结构（<c>include\Shared.h:27-36</c>）：
/// <code>
/// struct ParseData {
///     std::string form_id;
///     std::string type;
///     std::string string;
///     std::optional&lt;std::string&gt; original;
///     std::optional&lt;std::uint32_t&gt; index;
///     std::optional&lt;std::string&gt; editor_id;
///     std::optional&lt;std::vector&lt;std::string&gt;&gt; conditions;
/// };
/// </code>
///
/// 这里故意不输出 <c>original</c>：DSD 1.4.0 起该字段已废弃，只在
/// <c>TranslationType::kRuntimeLegacy</c>（QUST CNAM）分支里作为旧版兼容路径存在
/// （<c>Manager.cpp:324-336</c>）。给了它反而会走 <c>m_legacyMap</c> 那条旧的按原文匹配的路径。
/// </summary>
public sealed class DsdEntry
{
    /// <summary>
    /// 形如 <c>0x0176CD|Skyrim.esm</c>。
    /// 左边是**局部 FormID**（不含加载序高位；ESL 只用低 12 位），右边必须是加载列表里的插件完整文件名。
    /// DSD 会按 <c>|</c> 切成恰好两段（<c>Manager.cpp:104-117</c>），段数不对就整条丢弃。
    /// </summary>
    [JsonPropertyName("form_id")]
    public string FormId { get; init; } = string.Empty;

    /// <summary>见 <see cref="DsdTypes"/>：必须精确匹配 61 项白名单之一。</summary>
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    /// <summary>替换成的文本。空字符串会被 DSD 写成单个空格，所以调用方要过滤掉空值。</summary>
    [JsonPropertyName("string")]
    public string Text { get; init; } = string.Empty;

    /// <summary>
    /// 仅 <c>GMST DATA</c> 需要：给游戏设置项的名字（不是 FormID）。
    /// DSD 拿它去 <c>GameSettingCollection::GetSetting(editor_id)</c> 查（<c>StrHelper.cpp:30-52</c>）。
    /// </summary>
    [JsonPropertyName("editor_id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EditorId { get; init; }

    /// <summary>见 <see cref="DsdTypes.IndexedTypes"/> 的 6 个 type；其余 type 带上会被忽略。</summary>
    [JsonPropertyName("index")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Index { get; init; }

    /// <summary>
    /// 条件表达式，仅 9 个 type 会被真正评估（<see cref="DsdTypes.ConditionCapableTypes"/>）。
    /// 首版不产出该字段。
    /// </summary>
    [JsonPropertyName("conditions")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<string>? Conditions { get; init; }
}
