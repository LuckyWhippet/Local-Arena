# Local Arena v1.8.0.0

## 上游同步：增强人机 v1.4.10

把机器人栈整体对齐到上游 `ed0ard/CS2-Bot-Improver` 的 `v1.4.10`（2026-11-25 发布，针对 23 号 CS2 更新修的闪退）。

- **BotAI** 重写补丁层：签名与偏移改由 `gamedata.json` 驱动，删掉了硬编码的 Windows/Linux 补丁表；补丁写入现在会校验原始字节并在失败时回滚。
- **BotRandomizer** 更新饰品库（11917 张贴纸、82 个挂件位）与签名。
- **BotHider 0.7.2 / BotController 0.9.2 / BotVision 0.4.0** 一起升级：修掉了十一月 23 号更新后的地图加载崩溃，BotHider 改用公开 CS2 SDK 接口。
- **BotController 0.9.2** 的 API 扩充到 ABI 17：新增 usercmd 注入/抑制、输入历史、语音帧、买枪计划与 Bot profile 读写。
- 五种模式的 `gamemode_*.cfg` 采用上游新的热身参数（`mp_warmuptime_all_players_connected`、`mp_endwarmup_player_count`），本 fork 的 `mp_warmup_start` 与 F9/F10 暂停键保持不变。

## BotHider 身份数据换格式

BotHider 0.7 把 `bot_info.json` 从「以名字为键」改成「以 32 位账户 ID 为键、名字放在 `player_name` 里」。

- 旧格式会被自动识别，配置文件不需要手动迁移。
- 本 fork 的 1941 条身份全部迁移，并合并了上游新增的 3452 条，现在共 5379 条可用身份、515 条停用身份。
- 面板（Rust）、`MatchCore.BotIdentityCatalog`、`PlusMatchCoordinator` 三处读取逻辑都同时支持两种格式。
- 重名身份不再让面板报错，按首次出现的那条处理。

## 修复

- `BotAimImprover` 之前因为 `RayTraceApi.dll` 只装在 `plugins/RayTraceImpl` 里而无法解析程序集，托管瞄准覆盖会连续失败后自动关闭；现在它同时装进 `counterstrikesharp/shared/RayTraceApi`，与 RayTrace 官方包的布局一致。
- 打包脚本现在会校验 BotController 与 BotVision 的原生 DLL 哈希，缺文件或版本不符会直接失败。
- 预览模式（饰品预览）现在也会停用 `PlusTactics`、`BotVision.vdf` 与三个原生模块的 `config.json`。

## 已知问题

- `RayTraceImpl` 在部分机器上仍会报 `NativeBridge.Initialize: Nullable object must have a value`，这是 RayTrace 自己找不到原生导出导致的，不影响 BotHider、BotController 与瞄准覆盖。
- 自定义行为树在完整竞技对局里仍未整场验证，默认保持引擎自己的树。

## 升级说明

覆盖安装即可。`bot_info.json` 会自动迁移，遥测库继续沿用；模式布局会在第一次切换模式时重写 `.csbip-disabled` 后缀。
