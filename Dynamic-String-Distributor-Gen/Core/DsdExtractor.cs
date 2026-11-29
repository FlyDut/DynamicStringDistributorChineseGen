using System;
using System.Collections.Generic;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Strings;

namespace DynamicStringDistributorGen.Core;

/// <summary>
/// 从单个插件里抽出所有 DSD 支持的文本。
///
/// <para>
/// 返回的每个 <see cref="ExtractedEntry"/> 只描述「这个插件自己声明的值」。
/// 上古卷轴的记录覆盖（override）是**按子记录**合并的：后加载的插件若只改了
/// DATA 而不带 FULL 子记录，游戏里显示的仍然是前面插件的名字。
/// 所以这里对「没值」一律跳过，由上层的 <see cref="LoadOrderMerger"/> 保留旧值，
/// 而不是把旧值抹成空。
/// </para>
///
/// <para>
/// 用实例而非静态类：<c>_enabled</c> 是用户勾选的 type 集合，
/// 这样 <see cref="Full"/> 的 60 多处调用点一个都不用改签名，
/// 而被关掉的 type 连字符串都不去查 —— 只勾「名称」时能省掉大量 strings 解析。
/// </para>
/// </summary>
public sealed class DsdExtractor
{
    private readonly IReadOnlySet<string>? _enabled;

    /// <param name="enabledTypes">
    /// 用户勾选的 type 集合；null 或空集合之外的情形都按「全开」处理。
    /// 传 null 表示产出全部 67 项。
    /// </param>
    public DsdExtractor(IReadOnlySet<string>? enabledTypes = null)
    {
        _enabled = enabledTypes;
    }

    /// <summary>一条抽出来的文本及其在 DSD 侧的坐标。</summary>
    /// <param name="FormKey">记录标识，其 <see cref="FormKey.ModKey"/> 必须是该记录的**起源**插件。</param>
    /// <param name="Type">DSD 的 <c>type</c>，保证属于 <see cref="DsdTypes"/> 白名单。</param>
    /// <param name="Index">DSD 的 <c>index</c>，仅 <see cref="DsdTypes.IndexedTypes"/> 里那 6 个 type 有值。</param>
    /// <param name="EditorId">仅 <c>GMST DATA</c> 需要，其它 type 为 null。</param>
    /// <param name="Chinese">中文文本（已非空）。</param>
    /// <param name="English">英文文本，可能为 null（源插件没提供英文 strings 时）。</param>
    public readonly record struct ExtractedEntry(
        FormKey FormKey,
        string Type,
        int? Index,
        string? EditorId,
        string Chinese,
        string? English);

    /// <summary>
    /// 遍历一个插件的全部顶层记录，产出 DSD 可用的条目。
    /// </summary>
    /// <param name="mod">必须是**单个插件的 overlay**，不能是合并后的 LoadOrder。</param>
    /// <param name="cancellationToken">Synthesis 提供的取消令牌。</param>
    public IEnumerable<ExtractedEntry> Extract(
        ISkyrimModGetter mod,
        CancellationToken cancellationToken = default)
    {
        foreach (var record in mod.EnumerateMajorRecords())
        {
            cancellationToken.ThrowIfCancellationRequested();

            // switch 是「首次匹配」语义。Skyrim 的记录类型互不重叠，
            // 所以一条记录只会命中一个分支。但 TalkingActivator 在 C# 类型上
            // 与 Activator 有层次关系，故 TACT 放在前面显式优先。
            switch (record)
            {
                case ITalkingActivatorGetter x:
                    // TACT 在游戏里也是 TESFullName，但 DSD 的白名单里
                    // 只有 TACT FULL，不复用 ACTI FULL，所以单独成支。
                    foreach (var e in Full("TACT FULL", x.Name, record)) yield return e;
                    break;

                case IActivatorGetter x:
                    foreach (var e in Full("ACTI FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("ACTI RNAM", x.ActivateTextOverride, record)) yield return e;
                    break;

                case IFloraGetter x:
                    foreach (var e in Full("FLOR FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("FLOR RNAM", x.ActivateTextOverride, record)) yield return e;
                    break;

                case INpcGetter x:
                    foreach (var e in Full("NPC_ FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("NPC_ SHRT", x.ShortName, record)) yield return e;
                    break;

                case IBookGetter x:
                    foreach (var e in Full("BOOK FULL", x.Name, record)) yield return e;
                    // BOOK 有两个长文本子记录：CNAM 是正文，DESC 是简短说明。
                    // 两者都在 DLSTRINGS 里，DSD 分别用 BOOK CNAM / BOOK DESC 定位。
                    foreach (var e in Full("BOOK CNAM", x.BookText, record)) yield return e;
                    foreach (var e in Full("BOOK DESC", x.Description, record)) yield return e;
                    break;

                case IMessageGetter x:
                    foreach (var e in Full("MESG FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("MESG DESC", x.Description, record)) yield return e;
                    for (var i = 0; i < x.MenuButtons.Count; i++)
                    {
                        // DSD 按 menuButtons 列表下标匹配（StrHelper.cpp:71-80 用 pos == index 遍历）。
                        foreach (var e in Full("MESG ITXT", x.MenuButtons[i].Text, record, index: i)) yield return e;
                    }
                    break;

                case IQuestGetter x:
                    foreach (var e in Full("QUST FULL", x.Name, record)) yield return e;
                    foreach (var stage in x.Stages)
                    {
                        for (var i = 0; i < stage.LogEntries.Count; i++)
                        {
                            // 关键陷阱：DSD 的 index 不是「第几条日志」，
                            // 而是「条目下标 + 阶段号」（Hooks.cpp:15 的 item->index + ownerQuest->currentStage，
                            // 对应 xEdit 脚本里 i2 + iNum 的写法）。
                            foreach (var e in Full("QUST CNAM", stage.LogEntries[i].Entry, record, index: i + stage.Index))
                                yield return e;
                        }
                    }
                    foreach (var objective in x.Objectives)
                    {
                        // QUST NNAM 的 index 就是 QOBJ 值本身。
                        foreach (var e in Full("QUST NNAM", objective.DisplayText, record, index: objective.Index))
                            yield return e;
                    }
                    break;

                case IPerkGetter x:
                    foreach (var e in Full("PERK FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("PERK DESC", x.Description, record)) yield return e;
                    foreach (var e in ExtractPerkEffects(x, record)) yield return e;
                    break;

                case IDialogTopicGetter x:
                    foreach (var e in Full("DIAL FULL", x.Name, record)) yield return e;
                    break;

                case IDialogResponsesGetter x:
                    // INFO RNAM 是 INFO 上的 Prompt（对话选项的提示文字）。
                    foreach (var e in Full("INFO RNAM", x.Prompt, record)) yield return e;
                    foreach (var response in x.Responses)
                    {
                        // 关键陷阱：index 是 TRDT 子记录里的 Response number（Hooks.cpp:94），
                        // 不是 Responses 列表下标。两者常常不同。
                        foreach (var e in Full("INFO NAM1", response.Text, record, index: response.ResponseNumber))
                            yield return e;
                    }
                    break;

                case IMagicEffectGetter x:
                    foreach (var e in Full("MGEF FULL", x.Name, record)) yield return e;
                    // 关键陷阱：MGEF 的描述子记录叫 DNAM，不是 DESC。
                    // Mutagen 把它映射成 Description 属性。
                    foreach (var e in Full("MGEF DNAM", x.Description, record)) yield return e;
                    break;

                case IWordOfPowerGetter x:
                    foreach (var e in Full("WOOP FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("WOOP TNAM", x.Translation, record)) yield return e;
                    break;

                case ILoadScreenGetter x:
                    foreach (var e in Full("LSCR DESC", x.Description, record)) yield return e;
                    break;

                case IGameSettingStringGetter x:
                    // GMST 的 editor_id 是设置项名字（如 sHUDCompleted），
                    // 运行时靠它去 GameSettingCollection 查（StrHelper.cpp:41），
                    // 所以必须有 EDID，没有就跳过。
                    foreach (var e in Full("GMST DATA", x.Data, record, requireEditorId: true)) yield return e;
                    break;

                case IRegionGetter x:
                    // REGN RDMP 是地图区域的名字（RegionDataMap.mapName）。
                    // 注意 DSD 实现里对所有 Map 型 data entry 都写同一个名字（StrHelper.cpp:132-142），
                    // 所以这里取第一个 Map 就够。
                    foreach (var e in Full("REGN RDMP", x.Map?.Name, record)) yield return e;
                    break;

                case IPlacedObjectGetter x:
                    // REFR FULL 是地图标记的名字（ExtraMapMarker.mapData.locationName）。
                    foreach (var e in Full("REFR FULL", x.MapMarker?.Name, record)) yield return e;
                    break;

                case IAlchemicalApparatusGetter x:
                    foreach (var e in Full("APPA FULL", x.Name, record)) yield return e;
                    break;

                case IIngestibleGetter x:
                    foreach (var e in Full("ALCH FULL", x.Name, record)) yield return e;
                    break;

                case IAmmunitionGetter x:
                    foreach (var e in Full("AMMO FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("AMMO DESC", x.Description, record)) yield return e;
                    break;

                case IArmorGetter x:
                    foreach (var e in Full("ARMO FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("ARMO DESC", x.Description, record)) yield return e;
                    break;

                case IActorValueInformationGetter x:
                    foreach (var e in Full("AVIF FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("AVIF DESC", x.Description, record)) yield return e;
                    break;

                case ICellGetter x:
                    foreach (var e in Full("CELL FULL", x.Name, record)) yield return e;
                    break;

                case IContainerGetter x:
                    foreach (var e in Full("CONT FULL", x.Name, record)) yield return e;
                    break;

                case IClassGetter x:
                    foreach (var e in Full("CLAS FULL", x.Name, record)) yield return e;
                    break;

                case IDoorGetter x:
                    foreach (var e in Full("DOOR FULL", x.Name, record)) yield return e;
                    break;

                case IObjectEffectGetter x:
                    foreach (var e in Full("ENCH FULL", x.Name, record)) yield return e;
                    break;

                case IExplosionGetter x:
                    foreach (var e in Full("EXPL FULL", x.Name, record)) yield return e;
                    break;

                case IFurnitureGetter x:
                    foreach (var e in Full("FURN FULL", x.Name, record)) yield return e;
                    break;

                case IHazardGetter x:
                    foreach (var e in Full("HAZD FULL", x.Name, record)) yield return e;
                    break;

                case IIngredientGetter x:
                    foreach (var e in Full("INGR FULL", x.Name, record)) yield return e;
                    break;

                case IKeyGetter x:
                    foreach (var e in Full("KEYM FULL", x.Name, record)) yield return e;
                    break;

                case ILightGetter x:
                    foreach (var e in Full("LIGH FULL", x.Name, record)) yield return e;
                    break;

                case ILocationGetter x:
                    foreach (var e in Full("LCTN FULL", x.Name, record)) yield return e;
                    break;

                case IMiscItemGetter x:
                    foreach (var e in Full("MISC FULL", x.Name, record)) yield return e;
                    break;

                case IProjectileGetter x:
                    foreach (var e in Full("PROJ FULL", x.Name, record)) yield return e;
                    break;

                case IRaceGetter x:
                    foreach (var e in Full("RACE FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("RACE DESC", x.Description, record)) yield return e;
                    break;

                case IScrollGetter x:
                    foreach (var e in Full("SCRL FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("SCRL DESC", x.Description, record)) yield return e;
                    break;

                case IShoutGetter x:
                    foreach (var e in Full("SHOU FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("SHOU DESC", x.Description, record)) yield return e;
                    break;

                case ISoulGemGetter x:
                    foreach (var e in Full("SLGM FULL", x.Name, record)) yield return e;
                    break;

                case ISpellGetter x:
                    foreach (var e in Full("SPEL FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("SPEL DESC", x.Description, record)) yield return e;
                    break;

                case ITreeGetter x:
                    foreach (var e in Full("TREE FULL", x.Name, record)) yield return e;
                    break;

                case IWaterGetter x:
                    foreach (var e in Full("WATR FULL", x.Name, record)) yield return e;
                    break;

                case IWeaponGetter x:
                    foreach (var e in Full("WEAP FULL", x.Name, record)) yield return e;
                    foreach (var e in Full("WEAP DESC", x.Description, record)) yield return e;
                    break;

                case IWorldspaceGetter x:
                    foreach (var e in Full("WRLD FULL", x.Name, record)) yield return e;
                    break;
            }
        }
    }

    /// <summary>
    /// PERK 的两个特殊 type。
    ///
    /// <list type="bullet">
    /// <item>
    /// <c>PERK EPF2</c>：某个 perk entry 的按钮文字，index 取 EPF3 里的 Fragment Index
    /// （Mutagen 暴露为 <c>IAPerkEffectGetter.Flags.FragmentIndex</c>）。
    /// </item>
    /// <item>
    /// <c>PERK EPFD</c>：某个 perk entry 的说明文字，**index 是倒序计数**——
    /// DSD 的 StrHelper.cpp:165 从 <c>entryCount - 1</c> 往前遍历，只数 Text 型 entry，
    /// 所以 index 0 对应列表里**最后**一条 Text 型 entry。这里刻意倒着算，别改成正序。
    /// </item>
    /// </list>
    /// </summary>
    private IEnumerable<ExtractedEntry> ExtractPerkEffects(IPerkGetter perk, IMajorRecordGetter record)
    {
        // 先按列表顺序收集，最后倒着编号。
        var textEntries = new List<IPerkEntryPointSetTextGetter>();

        foreach (var effect in perk.Effects)
        {
            if (effect is IAPerkEffectGetter apEffect)
            {
                if (apEffect.ButtonLabel is not null && apEffect.Flags is not null)
                {
                    foreach (var e in Full("PERK EPF2", apEffect.ButtonLabel, record, index: apEffect.Flags.FragmentIndex))
                        yield return e;
                }
            }

            if (effect is IPerkEntryPointSetTextGetter setText)
            {
                textEntries.Add(setText);
            }
        }

        // 倒序：最后一条 Text 型 entry 的 DSD index 是 0。
        // 即使 EPFD 被关掉也要照常数，保证 index 与 DSD 的遍历顺序一致。
        var dsdIndex = 0;
        for (var i = textEntries.Count - 1; i >= 0; i--)
        {
            foreach (var e in Full("PERK EPFD", textEntries[i].Text, record, index: dsdIndex))
                yield return e;
            dsdIndex++;
        }
    }

    /// <summary>
    /// 单段文本的统一出口：查开关、查中英、过滤空值、组装 <see cref="ExtractedEntry"/>。
    /// </summary>
    /// <param name="type">DSD 的 type，必须先过白名单。</param>
    /// <param name="text">Mutagen 的字符串对象；null 或空字符串都会被跳过。</param>
    /// <param name="record">用于取 FormKey 与 EditorID 的记录。</param>
    /// <param name="index">DSD 的 index；不需要 index 的 type 传 null。</param>
    /// <param name="requireEditorId">GMST DATA 传 true：没有 EditorID 就没法定位设置项。</param>
    private IEnumerable<ExtractedEntry> Full(
        string type,
        ITranslatedStringGetter? text,
        IMajorRecordGetter record,
        int? index = null,
        bool requireEditorId = false)
    {
        // 白名单守卫：宁可少产一条，也不能产出 DSD 会静默丢弃的垃圾配置。
        if (!DsdTypes.IsValid(type)) yield break;

        // 用户在 GUI 里关掉了这个 type。
        if (_enabled is not null && !_enabled.Contains(type)) yield break;

        if (text is null) yield break;

        // 关键：必须用 TryLookup 取中文。ITranslatedStringGetter.String 只返回
        // TargetLanguage（Synthesis 默认填 English），拿不到中文。
        if (!text.TryLookup(Language.Chinese, out var chinese)) yield break;
        if (string.IsNullOrWhiteSpace(chinese)) yield break;

        // 英文只是「是否和原文相同」的参考值，缺失不算错误。
        text.TryLookup(Language.English, out var english);

        var editorId = requireEditorId ? record.EditorID : null;
        if (requireEditorId && string.IsNullOrWhiteSpace(editorId)) yield break;

        yield return new ExtractedEntry(
            record.FormKey,
            type,
            index,
            editorId,
            chinese!,
            string.IsNullOrWhiteSpace(english) ? null : english);
    }
}
