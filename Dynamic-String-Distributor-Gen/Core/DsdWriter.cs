using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// 把合并后的条目按 DSD 的目录约定落盘，并做一次产出自检。
/// </summary>
public static class DsdWriter
{
    /// <summary>写出的文件数、条目数与自检问题。</summary>
    public sealed record Result(
        int FileCount,
        int EntryCount,
        IReadOnlyList<string> Problems,
        string Root);

    /// <summary>
    /// 写出全部 JSON。
    /// </summary>
    /// <param name="merger">已合并好的条目。</param>
    /// <param name="root">DSD 目录（即 <c>.../DynamicStringDistributor</c> 本身）。</param>
    /// <param name="fileName">每个插件文件夹下的文件名。</param>
    /// <param name="indented">是否缩进输出。</param>
    /// <param name="cancellationToken">取消令牌。</param>
    public static Result Write(
        LoadOrderMerger merger,
        string root,
        string fileName,
        bool indented,
        CancellationToken cancellationToken = default)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = indented,
            // 中文直接输出，不转义成 \uXXXX。
            // DSD 用 glaze 解析，能吃 \u 转义，但文件会大三倍且人不可读。
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        };

        var problems = new List<string>();
        var fileCount = 0;
        var entryCount = 0;

        Directory.CreateDirectory(root);

        foreach (var group in merger.GroupByPlugin())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var pluginName = group.Key;

            // DSD 只扫一层目录，且目录名必须精确等于加载列表里的插件文件名
            // （Manager.cpp:50-60，大小写不敏感的比较靠哈希，但这里保持原样最稳）。
            var pluginDir = Path.Combine(root, pluginName);
            Directory.CreateDirectory(pluginDir);

            var entries = group
                .Select(kv => kv.Value)
                // 排序只影响可读性：DSD 对同一 (form,type,index) 是后写覆盖先写，
                // 而我们已经保证同 key 只有一条，所以顺序不影响结果。
                .OrderBy(e => e.FormId, StringComparer.Ordinal)
                .ThenBy(e => e.Type, StringComparer.Ordinal)
                .ThenBy(e => e.Index ?? -1)
                .ToList();

            // 自检：DSD 会静默丢弃非法 type / 非法 form_id，这里提前抓出来。
            foreach (var e in entries)
            {
                if (!DsdTypes.IsValid(e.Type))
                    problems.Add($"{pluginName}: 非法 type \"{e.Type}\"");

                if (DsdTypes.RequiresIndex(e.Type) && e.Index is null)
                    problems.Add($"{pluginName}: {e.Type} 缺少 index（{e.FormId}）");

                if (!DsdTypes.RequiresIndex(e.Type) && e.Index is not null)
                    problems.Add($"{pluginName}: {e.Type} 不应带 index（{e.FormId}）");

                if (e.Type == "GMST DATA" && string.IsNullOrWhiteSpace(e.EditorId))
                    problems.Add($"{pluginName}: GMST DATA 缺少 editor_id（{e.FormId}）");

                if (string.IsNullOrWhiteSpace(e.Text))
                    problems.Add($"{pluginName}: 空字符串会被写成单个空格（{e.FormId} {e.Type}）");
            }

            var path = Path.Combine(pluginDir, fileName);
            var json = JsonSerializer.Serialize(entries, options);
            // 带 BOM 会让 glaze 解析失败（它按字节从 '{' 开始找），所以必须写无 BOM 的 UTF-8。
            File.WriteAllText(path, json, new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            fileCount++;
            entryCount += entries.Count;
        }

        return new Result(fileCount, entryCount, problems, root);
    }
}
