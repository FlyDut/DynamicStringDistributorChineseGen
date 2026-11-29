# DSD 自动汉化 patcher

给 [Dynamic String Distributor](https://www.nexusmods.com/skyrimspecialedition/mods/107676) 自动生成中文替换配置的 Synthesis patcher。

从加载列表里读出每个插件的**中英双语**文本，自动写成 DSD 要的 JSON，省掉手写几十万条配置的工作。

## 环境要求

| 项目 | 要求 |
|---|---|
| 游戏 | Skyrim Special Edition（含 GOG 版） |
| Synthesis | 0.36.x |
| .NET 运行时 | **.NET 10**（必需） |
| 前置模组 | [Dynamic String Distributor](https://www.nexusmods.com/skyrimspecialedition/mods/107676) |

### 关于 .NET 10

必须是 .NET 10，不能是 .NET 8。原因：本项目依赖的 Mutagen 0.54.4 与 Synthesis 0.36.6
从 0.36.0 起就不再提供 net8.0 资产，只有 `net9.0` / `net10.0`。
用 net8.0 会因为包不兼容而还原失败。

Synthesis 0.36.6 自身是 .NET 10 自包含发布，安装它一般就已经具备运行时。

## 用法

1. 在 Synthesis GUI 里添加本项目（选 `Dynamic-String-Distributor-Gen.sln`）。
2. 设置里按需调整。
3. 运行。产物在补丁输出目录下的 `SKSE\Plugins\DynamicStringDistributor\`。
4. 把这个 `SKSE` 文件夹连同 Synthesis 产出的 mod 一起装上。

设置项里唯一需要注意的：**「DSD 配置根目录」要填到 `DynamicStringDistributor` 这一层**，
不是它的父目录。留空则自动落在补丁 esp 旁边。

## 许可

GPL-3.0，见 [LICENSE](LICENSE)。
