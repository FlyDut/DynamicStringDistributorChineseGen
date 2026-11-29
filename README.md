# DSD 自动汉化 patcher

给 [Dynamic String Distributor](https://www.nexusmods.com/skyrimspecialedition/mods/107676) 自动生成中文替换配置的 Synthesis patcher。

DSD 可以在运行时替换游戏文本，但配置要手写 JSON，几十万条文本没法手工做。这个 patcher 从加载列表里把每个插件的**中英双语**文本读出来，自动写成 DSD 要的 JSON。

## 它做什么

1. 遍历加载列表，只处理**使用了本地化**的插件（TES4 头带 `0x80` 标志）。
   这些插件的文本存在 `Data\Strings\<插件>_English.STRINGS` 和 `_Chinese.STRINGS` 里（也可能打包在 .bsa 内）。
2. 对每条记录，用 Mutagen 的 `TryLookup` 同时取出英文和中文。
3. 按 DSD 的 67 项 `type` 白名单输出，写到：

   ```
   <补丁输出目录>\SKSE\Plugins\DynamicStringDistributor\<插件文件名>\AutoChinese.json
   ```

补丁 esp 本身是空的 —— 它只用来承载这次运行（Synthesis 要求必须产出 esp，否则整次运行判失败）。

实测官方 10 个插件产出 85987 条，约 12 MB，耗时约 5 秒。

## 用法

1. 在 Synthesis GUI 里添加本项目（选 `Dynamic-String-Distributor-Gen.sln`）。
2. 设置里按需调整（见下）。
3. 运行。产物在补丁输出目录下的 `SKSE\Plugins\DynamicStringDistributor\`。
4. 把这个 `SKSE` 文件夹连同 Synthesis 产出的 mod 一起装上（或直接指向你自己的模组目录）。

**务必确认 DSD 能读到这些 JSON**：DSD 只认 `Data/SKSE/Plugins/DynamicStringDistributor/<插件名>/*.json`，只扫一层子目录，
且目录名必须在加载列表里，否则整个文件夹被静默忽略。

## 设置项

| 设置 | 默认 | 说明 |
|---|---|---|
| DSD 配置根目录 | 空 | 留空 = 补丁 esp 旁边的 `SKSE\Plugins\DynamicStringDistributor`。填绝对路径可直接写进你的 MO2 模组目录。**注意这里要填到 `DynamicStringDistributor` 这一层，不是它的父目录。** |
| 跳过没有本地化的插件 | 开 | 非本地化插件的文本内联在 esp 里、只有一种语言，做不出中英对照。 |
| 只处理这些插件 | 空 | 留空 = 全加载列表。 |
| 排除这些插件 | 空 | |
| 跳过中英相同的条目 | 开 | 中英一模一样时替换没意义，还能减小体积（实测约占 2.5%）。 |
| 生成的文件名 | `AutoChinese.json` | DSD 在同一文件夹内按文件名 **Z→A** 处理、先处理的优先级更高，所以故意用 `A` 开头：你手写的 `Z_Manual.json` 会盖过自动生成的。 |
| 带缩进输出 | 关 | 便于人工检查，文件会大不少。 |

### 文本类型开关（67 项 checkbox）

DSD 的白名单一共 67 种文本类型，设置里逐项都能勾。全部默认开启，等于「能翻的都翻」。

分组是按 DSD 自己的 `TranslationType` 来的（`src/Manager.cpp:135-262`）：

| 组 | 项数 | 内容 |
|---|---|---|
| 名称类（FULL） | 38 | 物品、法术、任务、NPC 等的名字 |
| 说明类（DESC） | 11 | 武器/护甲/法术/书籍等的说明文字 |
| 单项类型 | 12 | 对话话题名、载入画面、书籍正文、地图标记等 |
| 需要 index | 6 | 对话台词、任务日志、任务目标、消息框按钮、天赋相关 |

实际用途举例：

- **嫌文件太大** → 关掉 `INFO NAM1`（对话台词，占 69%）和 `BOOK CNAM`（书籍正文）。
  实测这两个关掉后条目从 85987 降到 41144，体积减半。
- **只要物品和界面汉化** → 只留 FULL 组（38 项），关掉所有 DESC 和单项。
- **想保留英文专有名词** → 单独关掉 `NPC_ FULL`、`CELL FULL`、`LCTN FULL`。

被关掉的类型在提取阶段就跳过了 —— 连 strings 都不用去查，所以关得越多跑得越快。

## 实现上踩过的坑（改代码前请先读）

这些都是在 DSD 源码和 Mutagen 源码里核实过的，不是猜的。

### 67 项 type 与 67 个开关必须一一对应

改 `DsdTypes.cs` 时**必须同步改 `DsdTypeToggles.cs`**，反之亦然。
两边任何一边漏项都不会报错，只会在运行时悄悄少翻几类文本。

`DsdTypeToggles.EnabledTypes()` 用一串 `Add("XXXX FULL", SomeFlag)` 做映射，
这是唯一需要手写的地方 —— 因为 type 字符串里带空格和下划线（`NPC_ FULL`、`QUST NNAM`），
没法用属性名自动转换。

### 取中文必须用 `TryLookup`

```csharp
// 对
text.TryLookup(Language.Chinese, out var chinese);
// 错 —— .String 只返回 TargetLanguage，Synthesis 默认填 English
var wrong = text.String;
```

### 语言必须是 `Language.Chinese`，不是 `ChineseSimplified`

Skyrim SE 的 strings 文件名是 `X_Chinese.STRINGS`（`Language.Chinese` → `"cn"`）。
`ChineseSimplified`（`"zhhans"`）是 Fallout 4 / Starfield 的，在 Skyrim 下永远匹配不到。

### 三个 `index` 违反直觉

| type | index 是什么 | 容易误写成 |
|---|---|---|
| `QUST CNAM` | 日志条目下标 **+ 阶段号** | 条目下标 |
| `INFO NAM1` | TRDT 里的 **Response number** | `Responses` 列表下标 |
| `PERK EPFD` | **倒序**计数（0 = 最后一条 Text 型 entry） | 正序 |

依据：DSD `src/Hooks.cpp:15`、`src/Hooks.cpp:94`、`src/StrHelper.cpp:165`，
以及 `docs/modules/ROOT/pages/index.adoc:136-142`。

其中 `PERK EPFD` 的倒序最容易写错，DSD 的实现是从 `perkEntries.Count - 1` 往前遍历、
只数 `kText` 型 entry 并递增计数，所以 index 0 对应列表里**最后**那条。
`DsdExtractor.ExtractPerkEffects` 里刻意倒着编号，别"顺手改成正序"。

### `MGEF DNAM` 不是 DESC

MGEF 的描述子记录叫 `DNAM`，Mutagen 把它映射成 `IMagicEffectGetter.Description`
（`参考\Mutagen\...\MagicEffect_Generated.cs:4816, 5283, 5142`）。
DSD 白名单里 `MGEF DESC` 不存在，写成 `MGEF DESC` 会被静默丢弃。

### `type` 是精确白名单，没有通配符

DSD 用 `switch (string::const_hash(formType))` 做匹配（`src/Manager.cpp:135-262`），
`NPC_ FULL` 有下划线、`GMST DATA` 用空格、`REGN RDMP` 是三字母缩写。
拼错一个字符这条配置就消失，而且**没有任何日志**。
`Core/DsdTypes.cs` 是唯一真源，`DsdWriter` 会做产出前自检。

### `GMST DATA` 必须带 `editor_id`

`editor_id` 是设置项的**名字**（如 `sHUDCompleted`），不是 FormID。
DSD 拿它去 `GameSettingCollection::GetSetting()` 查（`src/StrHelper.cpp:41`）。

### 空字符串会变成单个空格

`StrHelper.h:6` 里 `EMPTY = " "`。所以空值必须过滤掉，不能写进 JSON。

### 必须输出合法 UTF-8 无 BOM

DSD 用 glaze 解析，带 BOM 会导致整个文件解析失败（且只留一行 error 日志）。
`DsdWriter` 显式用 `UTF8Encoding(false)`。

### `form_id` 与 ESL

格式固定 `0x{局部ID:X6}|{插件完整文件名}`。ESL 的 ID 天然不超过 0xFFF，
DSD 读入后会自己 `& 0xFFF`（`src/Utils.cpp:48-53`），所以 6 位写法对 ESL 也对，
和官方 xEdit 脚本 `IntToHex(iLocalID, 6)` 一致。

### 插件名大小写不敏感

DSD 的哈希表用 `string_hash`（逐字符 `tolower`）+ `string::iequals`（`include\PCH.h:122-144`），
所以 `Skyrim.esm` / `skyrim.esm` 都能匹配。

### 覆盖语义

游戏是**按子记录**覆盖的：高优先级插件只改 DATA 却不带 FULL 时，显示的还是低优先级插件的名字。
所以 `DsdExtractor` 对没有值的字段返回 null，`LoadOrderMerger` 只在有值时才覆盖 ——
这样合并结果和游戏里实际显示的一致。

另外 Mutagen 的 override 记录，其 `FormKey.ModKey` 已经是**起源插件**
（实测 Update.esm 里 1058 条 override 报的是 `Skyrim.esm`），
所以条目会自动归到正确的插件文件夹。

## 项目结构

```
Dynamic-String-Distributor-Gen/
├── Program.cs              Synthesis 入口 + 主流程
├── Settings.cs             GUI 设置项
├── DsdTypeToggles.cs       67 个文本类型开关
├── SynthesisMeta.json      Synthesis 元数据
└── Core/
    ├── DsdTypes.cs         67 项 type 白名单 + index/conditions 规则
    ├── DsdEntry.cs         单条 JSON 对象（字段与 DSD 的 ParseData 一一对应）
    ├── EntryKey.cs         (form, type, index) 主键 + form_id 序列化
    ├── DsdExtractor.cs     从单个插件抽文本（含三个 index 陷阱）
    ├── LoadOrderMerger.cs  按覆盖规则合并
    ├── PluginScanner.cs    按加载顺序枚举待处理插件
    └── DsdWriter.cs        落盘 + 产出前自检
```

## 环境要求

- .NET 10 运行时（Mutagen 0.54.4 与 Synthesis 0.36.6 都只有 `net9.0`/`net10.0` 资产，**没有 net8.0**）
- Synthesis 0.36.x

## 已知限制

- 中文来自游戏自带的 strings，是**繁体**。要做简体需要另外接简繁转换。
- 首版不产出 `conditions` 字段（DSD 只对 9 个 type 评估条件）。
- `REFR FULL` / `REGN RDMP` / `WOOP TNAM` 已实现，但官方插件里数量很少（分别 471 / 7 / 88 条）。
- DSD 没有语言分支：一套 JSON 只能表达一种语言，中英切换要靠两套互斥的 JSON。
