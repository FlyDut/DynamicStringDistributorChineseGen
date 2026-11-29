using System;
using Mutagen.Bethesda.Plugins;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// DSD 配置的天然主键：一个 <c>(form, type, index)</c> 三元组对应一段文本。
///
/// <para>
/// DSD 运行时正是用这个三元组做索引的：
/// </para>
/// <list type="bullet">
/// <item>无 index 的 type 走 <c>m_constTranslation</c>，按 <c>(formID, type)</c> 多重映射；</item>
/// <item>有 index 的 type 走 <c>m_runtimeMap2</c>，key 是 <c>packU32(index, formID)</c>（<c>Manager.cpp:313-334</c>）。</item>
/// </list>
/// 所以同一插件里若出现重复三元组，后写的会覆盖先写的——这里用字典恰好保持同样语义。
/// </summary>
public readonly record struct EntryKey(FormKey FormKey, string Type, int? Index)
{
    /// <summary>输出成 DSD 的 <c>form_id</c> 字段：<c>0x0176CD|Skyrim.esm</c>。</summary>
    /// <remarks>
    /// 左边固定 6 位十六进制局部 ID。ESL 的 ID 天然不超过 0xFFF，
    /// DSD 读入后会自己 <c>&amp; 0xFFF</c>（<c>Utils.cpp:48-53</c>），所以 6 位写法对 ESL 同样正确，
    /// 也和官方 xEdit 脚本 <c>IntToHex(iLocalID, 6)</c>（<c>DSD - Export plugins.pas:39</c>）一致。
    /// </remarks>
    public string ToFormId() => $"0x{FormKey.ID:X6}|{FormKey.ModKey.FileName}";

    public override string ToString() => $"{ToFormId()} {Type} #{Index?.ToString() ?? "-"}";
}
