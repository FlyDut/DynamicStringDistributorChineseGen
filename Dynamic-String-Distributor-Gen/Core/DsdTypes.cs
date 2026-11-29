using System.Collections.Generic;
using System.Linq;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// DSD 认可的 <c>type</c> 白名单与索引规则。
/// 来源：<c>SSE-Dynamic-String-Distributor\src\Manager.cpp</c> 的 <c>getTranslationType()</c>（135-262 行），
/// 该函数是一个 <c>switch (string::const_hash(formType))</c>，没有任何通配符匹配，
/// 因此拼错一个字符（比如写成 <c>NPC FULL</c> 而不是 <c>NPC_ FULL</c>）这条配置就会被 DSD 静默丢弃。
/// </summary>
public static class DsdTypes
{
    /// <summary>不需要 index 的 type：一个 (form, type) 只有一段文本。</summary>
    public static readonly IReadOnlySet<string> NoIndexTypes = new HashSet<string>
    {
        // ── FULL，38 项 ──────────────────────────────────────────────
        "ACTI FULL", "ALCH FULL", "AMMO FULL", "APPA FULL", "ARMO FULL", "AVIF FULL",
        "BOOK FULL", "CELL FULL", "CONT FULL", "CLAS FULL", "DOOR FULL", "ENCH FULL",
        "EXPL FULL", "FLOR FULL", "FURN FULL", "HAZD FULL", "INGR FULL", "KEYM FULL",
        "LCTN FULL", "LIGH FULL", "MESG FULL", "MGEF FULL", "MISC FULL", "PERK FULL",
        "PROJ FULL", "QUST FULL", "RACE FULL", "SCRL FULL", "SHOU FULL", "SLGM FULL",
        "SPEL FULL", "TACT FULL", "TREE FULL", "WATR FULL", "WEAP FULL", "WOOP FULL",
        "WRLD FULL", "NPC_ FULL",

        // ── DESC，11 项 ──────────────────────────────────────────────
        "AMMO DESC", "ARMO DESC", "AVIF DESC", "BOOK DESC", "MESG DESC", "PERK DESC",
        "RACE DESC", "SCRL DESC", "SHOU DESC", "SPEL DESC", "WEAP DESC",

        // ── 其它无 index 项 ──────────────────────────────────────────
        "DIAL FULL",   // 对话话题名，走 DIAL 的 FULL 子记录
        "LSCR DESC",
        "MGEF DNAM",   // 注意：是 DNAM 不是 DESC
        "NPC_ SHRT",
        "REGN RDMP",
        "WOOP TNAM",
        "ACTI RNAM",
        "FLOR RNAM",
        "GMST DATA",   // 必须额外给 editor_id
        "REFR FULL",
        "BOOK CNAM",
        "INFO RNAM",
    };

    /// <summary>必须带 index 的 type：一个 (form, type) 有多段文本，靠 index 区分。</summary>
    public static readonly IReadOnlySet<string> IndexedTypes = new HashSet<string>
    {
        "MESG ITXT",   // index = menuButtons 的下标，从 0 正序
        "QUST NNAM",   // index = QOBJ 值
        "QUST CNAM",   // index = 日志条目下标 + 阶段号（不是单纯的条目下标！）
        "INFO NAM1",   // index = TRDT 子记录里的 Response number
        "PERK EPF2",   // index = EPF3 里的 Fragment Index
        "PERK EPFD",   // index = 第几条 Text 型 entry point（顺序见 DsdExtractor 注释）
    };

    /// <summary>DSD 支持 <c>conditions</c> 字段的 type（其余 type 写了也不会被评估）。</summary>
    public static readonly IReadOnlySet<string> ConditionCapableTypes = new HashSet<string>
    {
        "ACTI FULL", "ACTI RNAM", "FLOR FULL", "FLOR RNAM", "NPC_ FULL", "NPC_ SHRT",
        "INFO NAM1", "INFO RNAM", "DIAL FULL",
    };

    /// <summary>所有合法 type 的并集，用于自检。</summary>
    public static IReadOnlySet<string> All { get; } = new HashSet<string>(
        NoIndexTypes.Concat(IndexedTypes));

    /// <summary>是否需要 index。</summary>
    public static bool RequiresIndex(string type) => IndexedTypes.Contains(type);

    /// <summary>是否是 DSD 认得的 type。</summary>
    public static bool IsValid(string type) => All.Contains(type);
}
