using System;
using System.Collections.Generic;
using Mutagen.Bethesda.Synthesis.Settings;

namespace DynamicStringDistributorGen;

/// <summary>
/// DSD 支持的 67 种文本类型，每种一个开关。
///
/// <para>
/// 属性名与 <c>DsdTypes</c> 里的 type 字符串逐一对应，由 <see cref="IsEnabled"/> 集中映射。
/// 全部默认开启，等于「能翻的都翻」；想只翻名称就关掉 DESC 那一组。
/// </para>
///
/// <para>
/// 分组与顺序直接照抄 DSD 的 <c>TranslationType</c> 分组（见 <c>src/Manager.cpp:135-262</c>），
/// 方便对着 DSD 文档核对。
/// </para>
/// </summary>
public class DsdTypeToggles
{
    // ══════════════════════════════════════════════════════════════
    // 名称类（38 项），DSD 里统一归到 kFullName
    // ══════════════════════════════════════════════════════════════

    [SynthesisSettingName("ACTI FULL — 激活器名称")]
    [SynthesisTooltip("例：灰烬堆、附魔台")]
    public bool ActiFull { get; set; } = true;

    [SynthesisSettingName("ALCH FULL — 药水名称")]
    public bool AlchFull { get; set; } = true;

    [SynthesisSettingName("AMMO FULL — 弹药名称")]
    public bool AmmoFull { get; set; } = true;

    [SynthesisSettingName("APPA FULL — 炼金器具名称")]
    public bool AppaFull { get; set; } = true;

    [SynthesisSettingName("ARMO FULL — 护甲名称")]
    public bool ArmoFull { get; set; } = true;

    [SynthesisSettingName("AVIF FULL — 技能名称")]
    [SynthesisTooltip("例：单手、重甲")]
    public bool AvifFull { get; set; } = true;

    [SynthesisSettingName("BOOK FULL — 书籍名称")]
    public bool BookFull { get; set; } = true;

    [SynthesisSettingName("CELL FULL — 场景名称")]
    [SynthesisTooltip("例：沉睡巨人客栈")]
    public bool CellFull { get; set; } = true;

    [SynthesisSettingName("CONT FULL — 容器名称")]
    public bool ContFull { get; set; } = true;

    [SynthesisSettingName("CLAS FULL — 职业名称")]
    public bool ClasFull { get; set; } = true;

    [SynthesisSettingName("DOOR FULL — 门名称")]
    public bool DoorFull { get; set; } = true;

    [SynthesisSettingName("ENCH FULL — 附魔名称")]
    public bool EnchFull { get; set; } = true;

    [SynthesisSettingName("EXPL FULL — 爆炸名称")]
    public bool ExplFull { get; set; } = true;

    [SynthesisSettingName("FLOR FULL — 植物名称")]
    public bool FlorFull { get; set; } = true;

    [SynthesisSettingName("FURN FULL — 家具名称")]
    public bool FurnFull { get; set; } = true;

    [SynthesisSettingName("HAZD FULL — 危险物名称")]
    public bool HazdFull { get; set; } = true;

    [SynthesisSettingName("INGR FULL — 炼金材料名称")]
    public bool IngrFull { get; set; } = true;

    [SynthesisSettingName("KEYM FULL — 钥匙名称")]
    public bool KeymFull { get; set; } = true;

    [SynthesisSettingName("LCTN FULL — 地点名称")]
    public bool LctnFull { get; set; } = true;

    [SynthesisSettingName("LIGH FULL — 光源名称")]
    public bool LighFull { get; set; } = true;

    [SynthesisSettingName("MESG FULL — 消息框标题")]
    public bool MesgFull { get; set; } = true;

    [SynthesisSettingName("MGEF FULL — 法术效果名称")]
    public bool MgefFull { get; set; } = true;

    [SynthesisSettingName("MISC FULL — 杂项名称")]
    public bool MiscFull { get; set; } = true;

    [SynthesisSettingName("PERK FULL — 天赋名称")]
    public bool PerkFull { get; set; } = true;

    [SynthesisSettingName("PROJ FULL — 投射物名称")]
    public bool ProjFull { get; set; } = true;

    [SynthesisSettingName("QUST FULL — 任务名称")]
    public bool QustFull { get; set; } = true;

    [SynthesisSettingName("RACE FULL — 种族名称")]
    public bool RaceFull { get; set; } = true;

    [SynthesisSettingName("SCRL FULL — 卷轴名称")]
    public bool ScrlFull { get; set; } = true;

    [SynthesisSettingName("SHOU FULL — 龙吼名称")]
    public bool ShouFull { get; set; } = true;

    [SynthesisSettingName("SLGM FULL — 灵魂石名称")]
    public bool SlgmFull { get; set; } = true;

    [SynthesisSettingName("SPEL FULL — 法术名称")]
    public bool SpelFull { get; set; } = true;

    [SynthesisSettingName("TACT FULL — 发声激活器名称")]
    public bool TactFull { get; set; } = true;

    [SynthesisSettingName("TREE FULL — 树木名称")]
    public bool TreeFull { get; set; } = true;

    [SynthesisSettingName("WATR FULL — 水体名称")]
    public bool WatrFull { get; set; } = true;

    [SynthesisSettingName("WEAP FULL — 武器名称")]
    public bool WeapFull { get; set; } = true;

    [SynthesisSettingName("WOOP FULL — 龙语名称")]
    public bool WoopFull { get; set; } = true;

    [SynthesisSettingName("WRLD FULL — 世界空间名称")]
    [SynthesisTooltip("例：天际、索瑟海姆")]
    public bool WrldFull { get; set; } = true;

    [SynthesisSettingName("NPC_ FULL — NPC 名称")]
    public bool NpcFull { get; set; } = true;

    // ══════════════════════════════════════════════════════════════
    // 说明类（11 项），DSD 里归到 kRuntime1
    // ══════════════════════════════════════════════════════════════

    [SynthesisSettingName("AMMO DESC — 弹药说明")]
    public bool AmmoDesc { get; set; } = true;

    [SynthesisSettingName("ARMO DESC — 护甲说明")]
    public bool ArmoDesc { get; set; } = true;

    [SynthesisSettingName("AVIF DESC — 技能说明")]
    public bool AvifDesc { get; set; } = true;

    [SynthesisSettingName("BOOK DESC — 书籍说明")]
    public bool BookDesc { get; set; } = true;

    [SynthesisSettingName("MESG DESC — 消息框正文")]
    public bool MesgDesc { get; set; } = true;

    [SynthesisSettingName("PERK DESC — 天赋说明")]
    public bool PerkDesc { get; set; } = true;

    [SynthesisSettingName("RACE DESC — 种族说明")]
    public bool RaceDesc { get; set; } = true;

    [SynthesisSettingName("SCRL DESC — 卷轴说明")]
    public bool ScrlDesc { get; set; } = true;

    [SynthesisSettingName("SHOU DESC — 龙吼说明")]
    public bool ShouDesc { get; set; } = true;

    [SynthesisSettingName("SPEL DESC — 法术说明")]
    public bool SpelDesc { get; set; } = true;

    [SynthesisSettingName("WEAP DESC — 武器说明")]
    public bool WeapDesc { get; set; } = true;

    // ══════════════════════════════════════════════════════════════
    // 单项类型（12 项），各自有独立的 TranslationType
    // ══════════════════════════════════════════════════════════════

    [SynthesisSettingName("DIAL FULL — 对话话题名")]
    [SynthesisTooltip("对话分支的标题，游戏里一般不可见，但会影响部分界面。")]
    public bool DialFull { get; set; } = true;

    [SynthesisSettingName("LSCR DESC — 载入画面说明")]
    public bool LscrDesc { get; set; } = true;

    [SynthesisSettingName("MGEF DNAM — 法术效果说明")]
    [SynthesisTooltip("注意是 DNAM 子记录，不是 DESC。拼错会被 DSD 静默丢弃。")]
    public bool MgefDnam { get; set; } = true;

    [SynthesisSettingName("NPC_ SHRT — NPC 短名")]
    public bool NpcShort { get; set; } = true;

    [SynthesisSettingName("REGN RDMP — 地图区域名")]
    public bool RegnRdmp { get; set; } = true;

    [SynthesisSettingName("WOOP TNAM — 龙语译名")]
    public bool WoopTnam { get; set; } = true;

    [SynthesisSettingName("ACTI RNAM — 激活器互动文字")]
    [SynthesisTooltip("准星指向激活器时显示的「使用」「搜索」之类文字。")]
    public bool ActiRnam { get; set; } = true;

    [SynthesisSettingName("FLOR RNAM — 植物互动文字")]
    public bool FlorRnam { get; set; } = true;

    [SynthesisSettingName("GMST DATA — 游戏设置文本")]
    [SynthesisTooltip("界面上的固定文字，如「已完成」「目前位置」。量很大且很显眼，建议保留。")]
    public bool GmstData { get; set; } = true;

    [SynthesisSettingName("REFR FULL — 地图标记名")]
    public bool RefrFull { get; set; } = true;

    [SynthesisSettingName("BOOK CNAM — 书籍正文")]
    [SynthesisTooltip("书籍/信件的全文。量很大，占体积。")]
    public bool BookCnam { get; set; } = true;

    [SynthesisSettingName("INFO RNAM — 对话提示文字")]
    public bool InfoRnam { get; set; } = true;

    // ══════════════════════════════════════════════════════════════
    // 需要 index 的类型（6 项）
    // ══════════════════════════════════════════════════════════════

    [SynthesisSettingName("MESG ITXT — 消息框按钮文字")]
    [SynthesisTooltip("index = 按钮在列表中的下标，从 0 开始。")]
    public bool MesgItxt { get; set; } = true;

    [SynthesisSettingName("QUST NNAM — 任务目标")]
    [SynthesisTooltip("index = 任务目标（QOBJ）的编号。")]
    public bool QustNnam { get; set; } = true;

    [SynthesisSettingName("QUST CNAM — 任务日志")]
    [SynthesisTooltip("index = 日志条目下标 + 阶段号（不是单纯的条目下标）。")]
    public bool QustCnam { get; set; } = true;

    [SynthesisSettingName("INFO NAM1 — 对话台词")]
    [SynthesisTooltip("index = TRDT 子记录里的 Response number（不是 Responses 列表下标）。量最大，约占 69%。")]
    public bool InfoNam1 { get; set; } = true;

    [SynthesisSettingName("PERK EPF2 — 天赋按钮文字")]
    [SynthesisTooltip("index = EPF3 里的 Fragment Index。")]
    public bool PerkEpf2 { get; set; } = true;

    [SynthesisSettingName("PERK EPFD — 天赋条目说明")]
    [SynthesisTooltip("index 是倒序计数：0 对应列表里最后一条 Text 型条目。")]
    public bool PerkEpfd { get; set; } = true;

    /// <summary>
    /// 把开关状态映射成 DSD 的 type 字符串集合。
    /// 每次访问都重新计算——设置项在运行中不会变，这点开销无所谓，
    /// 但不缓存可以避免用户改设置后读到旧值。
    /// </summary>
    public HashSet<string> EnabledTypes()
    {
        var set = new HashSet<string>(StringComparer.Ordinal);

        void Add(string type, bool on)
        {
            if (on) set.Add(type);
        }

        Add("ACTI FULL", ActiFull);
        Add("ALCH FULL", AlchFull);
        Add("AMMO FULL", AmmoFull);
        Add("APPA FULL", AppaFull);
        Add("ARMO FULL", ArmoFull);
        Add("AVIF FULL", AvifFull);
        Add("BOOK FULL", BookFull);
        Add("CELL FULL", CellFull);
        Add("CONT FULL", ContFull);
        Add("CLAS FULL", ClasFull);
        Add("DOOR FULL", DoorFull);
        Add("ENCH FULL", EnchFull);
        Add("EXPL FULL", ExplFull);
        Add("FLOR FULL", FlorFull);
        Add("FURN FULL", FurnFull);
        Add("HAZD FULL", HazdFull);
        Add("INGR FULL", IngrFull);
        Add("KEYM FULL", KeymFull);
        Add("LCTN FULL", LctnFull);
        Add("LIGH FULL", LighFull);
        Add("MESG FULL", MesgFull);
        Add("MGEF FULL", MgefFull);
        Add("MISC FULL", MiscFull);
        Add("PERK FULL", PerkFull);
        Add("PROJ FULL", ProjFull);
        Add("QUST FULL", QustFull);
        Add("RACE FULL", RaceFull);
        Add("SCRL FULL", ScrlFull);
        Add("SHOU FULL", ShouFull);
        Add("SLGM FULL", SlgmFull);
        Add("SPEL FULL", SpelFull);
        Add("TACT FULL", TactFull);
        Add("TREE FULL", TreeFull);
        Add("WATR FULL", WatrFull);
        Add("WEAP FULL", WeapFull);
        Add("WOOP FULL", WoopFull);
        Add("WRLD FULL", WrldFull);
        Add("NPC_ FULL", NpcFull);

        Add("AMMO DESC", AmmoDesc);
        Add("ARMO DESC", ArmoDesc);
        Add("AVIF DESC", AvifDesc);
        Add("BOOK DESC", BookDesc);
        Add("MESG DESC", MesgDesc);
        Add("PERK DESC", PerkDesc);
        Add("RACE DESC", RaceDesc);
        Add("SCRL DESC", ScrlDesc);
        Add("SHOU DESC", ShouDesc);
        Add("SPEL DESC", SpelDesc);
        Add("WEAP DESC", WeapDesc);

        Add("DIAL FULL", DialFull);
        Add("LSCR DESC", LscrDesc);
        Add("MGEF DNAM", MgefDnam);
        Add("NPC_ SHRT", NpcShort);
        Add("REGN RDMP", RegnRdmp);
        Add("WOOP TNAM", WoopTnam);
        Add("ACTI RNAM", ActiRnam);
        Add("FLOR RNAM", FlorRnam);
        Add("GMST DATA", GmstData);
        Add("REFR FULL", RefrFull);
        Add("BOOK CNAM", BookCnam);
        Add("INFO RNAM", InfoRnam);

        Add("MESG ITXT", MesgItxt);
        Add("QUST NNAM", QustNnam);
        Add("QUST CNAM", QustCnam);
        Add("INFO NAM1", InfoNam1);
        Add("PERK EPF2", PerkEpf2);
        Add("PERK EPFD", PerkEpfd);

        return set;
    }
}
