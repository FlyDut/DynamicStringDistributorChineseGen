using System;
using System.Collections.Generic;
using System.Linq;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Skyrim;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// 按加载列表枚举要处理的插件。
/// </summary>
public static class PluginScanner
{
    /// <summary>
    /// 按**加载顺序**（低优先级在前）返回待处理插件。
    ///
    /// <para>
    /// 顺序很关键：合并时后处理的会覆盖先处理的，而游戏里也是后加载的插件覆盖先加载的。
    /// 所以这里必须用 <c>ListedOrder</c>，不能用 <c>PriorityOrder</c>（那个是反的）。
    /// </para>
    /// </summary>
    public static IEnumerable<IModListingGetter<ISkyrimModGetter>> Scan(
        ILoadOrderGetter<IModListingGetter<ISkyrimModGetter>> loadOrder,
        Settings settings)
    {
        var only = ParsePluginList(settings.OnlyPlugins);

        foreach (var listing in loadOrder.ListedOrder)
        {
            if (!listing.Enabled) continue;
            if (!listing.ModExists) continue;

            var name = listing.ModKey.FileName.String;

            if (only is not null && !only.Contains(name)) continue;

            yield return listing;
        }
    }

    /// <summary>
    /// 把设置里的分号分隔字符串拆成插件名集合。
    ///
    /// <para>
    /// 同时容忍英文分号 <c>;</c> 和中文分号 <c>；</c>——用户在中文输入法下很容易打出后者。
    /// 空白项会被丢弃，所以末尾多打一个分号也没关系。
    /// </para>
    /// </summary>
    /// <returns>留空时返回 null，表示「不限制」。</returns>
    internal static HashSet<string>? ParsePluginList(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;

        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var part in text.Split(new[] { ';', '；' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var name = part.Trim();
            if (name.Length > 0) set.Add(name);
        }

        return set.Count > 0 ? set : null;
    }
}
