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
        // OnlyPlugins 非空时，先把它转成大小写不敏感的集合。
        HashSet<string>? only = null;
        if (settings.OnlyPlugins.Count > 0)
        {
            only = new HashSet<string>(settings.OnlyPlugins, StringComparer.OrdinalIgnoreCase);
        }

        var exclude = new HashSet<string>(settings.ExcludePlugins, StringComparer.OrdinalIgnoreCase);

        foreach (var listing in loadOrder.ListedOrder)
        {
            if (!listing.Enabled) continue;
            if (!listing.ExistsOnDisk) continue;

            var name = listing.ModKey.FileName.String;

            if (exclude.Contains(name)) continue;
            if (only is not null && !only.Contains(name)) continue;

            yield return listing;
        }
    }
}
