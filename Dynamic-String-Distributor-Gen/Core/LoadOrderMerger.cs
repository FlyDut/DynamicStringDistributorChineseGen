using System;
using System.Collections.Generic;
using System.Linq;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// 按加载列表的覆盖规则合并各插件抽出的文本。
///
/// <para>
/// 上古卷轴的记录是「按子记录覆盖」的：高优先级插件只改 DATA 却不带 FULL 时，
/// 游戏里显示的仍是低优先级插件的名字。<see cref="DsdExtractor"/> 对没有值的字段返回 null，
/// 因此这里只要「有值才写入、没值就跳过」，就自然复现了游戏的实际结果。
/// </para>
///
/// <para>
/// 合并结果的 key 用记录的 <see cref="FormKey"/>，而 Mutagen 的 override 记录其
/// <c>FormKey.ModKey</c> 已经是**起源插件**（实测：Update.esm 里的 1058 条 override 报的是 Skyrim.esm），
/// 所以合并后的条目会自动归到原始的插件文件夹下——这正是 DSD 需要的，
/// 因为它在运行时也是拿 formID 去查最早声明该 form 的插件。
/// </para>
/// </summary>
public sealed class LoadOrderMerger
{
    /// <summary>合并过程中的统计，用于最后打印摘要。</summary>
    public sealed class Stats
    {
        /// <summary>插件完整文件名 → 该插件贡献了多少条最终条目。</summary>
        public Dictionary<string, int> PerPlugin { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>type → 条目数。</summary>
        public Dictionary<string, int> PerType { get; } = new(StringComparer.Ordinal);

        /// <summary>被高优先级插件覆盖了多少次。</summary>
        public int Overridden { get; private set; }

        /// <summary>因为中英相同被跳过了多少条。</summary>
        public int SkippedIdentical { get; private set; }

        /// <summary>被处理（完整读取）的插件数。</summary>
        public int ProcessedPlugins { get; internal set; }

        /// <summary>因为非本地化被跳过的插件名。</summary>
        public List<string> SkippedNonLocalized { get; } = new();

        internal void NoteOverride() => Overridden++;

        internal void NoteSkippedIdentical(int count) => SkippedIdentical += count;
    }

    private readonly Dictionary<EntryKey, DsdEntry> _entries = new();

    private readonly DsdExtractor _extractor;

    /// <param name="enabledTypes">
    /// 用户在 GUI 里勾选的 DSD type 集合；null 表示全部 67 项。
    /// </param>
    public LoadOrderMerger(IReadOnlySet<string>? enabledTypes = null)
    {
        _extractor = new DsdExtractor(enabledTypes);
    }

    /// <summary>
    /// 处理一个插件：抽出条目并合进总表。
    /// </summary>
    /// <param name="mod">单个插件的 overlay。</param>
    /// <param name="settings">用来决定是否跳过中英相同项。</param>
    /// <param name="stats">统计对象。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    public void AddPlugin(
        ISkyrimModGetter mod,
        Settings settings,
        Stats stats,
        CancellationToken cancellationToken = default)
    {
        var skippedHere = 0;

        foreach (var extracted in _extractor.Extract(mod, cancellationToken))
        {
            var key = new EntryKey(extracted.FormKey, extracted.Type, extracted.Index);

            if (settings.SkipIdenticalText
                && extracted.English is { } en
                && string.Equals(en, extracted.Chinese, StringComparison.Ordinal))
            {
                skippedHere++;
                continue;
            }

            // 同一个 key 已被低优先级插件写过，说明这条被覆盖了。
            if (_entries.ContainsKey(key)) stats.NoteOverride();

            _entries[key] = new DsdEntry
            {
                FormId = key.ToFormId(),
                Type = extracted.Type,
                Text = extracted.Chinese,
                EditorId = extracted.EditorId,
                Index = extracted.Index,
            };
        }

        stats.NoteSkippedIdentical(skippedHere);
        stats.ProcessedPlugins++;
    }

    /// <summary>按起源插件分组，方便一个插件一个文件夹地写出去。</summary>
    public IEnumerable<IGrouping<string, KeyValuePair<EntryKey, DsdEntry>>> GroupByPlugin() =>
        _entries
            .GroupBy(kv => kv.Key.FormKey.ModKey.FileName.String, StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g.Key, StringComparer.OrdinalIgnoreCase);

    /// <summary>把分组结果计入统计。</summary>
    public void FillPluginStats(Stats stats)
    {
        foreach (var group in GroupByPlugin())
        {
            var count = group.Count();
            stats.PerPlugin[group.Key] = count;
            foreach (var kv in group)
                stats.PerType[kv.Key.Type] = stats.PerType.GetValueOrDefault(kv.Key.Type) + 1;
        }
    }

    /// <summary>最终条目总数。</summary>
    public int Count => _entries.Count;
}
