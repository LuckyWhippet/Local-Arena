# Local Arena v1.8.0.0

## 上游同步：增强人机 v1.4.10

把机器人栈整体对齐到上游 `ed0ard/CS2-Bot-Improver` 的 `v1.4.10`（2026-11-25 发布，针对 11/23 的 CS2 更新修了闪退）。

- **BotAI** 重写补丁层：签名与偏移改由 `gamedata.json` 驱动，删掉了硬编码的 Windows/Linux 补丁表；补丁写入前会校验原始字节，失败即回滚。
- **BotRandomizer** 更新饰品库（11917 张贴纸、82 个挂件位）与签名。
- **BotHider 0.7.2 / BotController 0.9.2 / BotVision 0.4.0** 一起升级：修掉 11/23 更新后的地图加载崩溃，BotHider 改用公开 CS2 SDK 接口。
- **BotController 0.9.2** 的 API 扩到 ABI 17：新增 usercmd 注入/抑制、输入历史、语音帧、买枪计划与 Bot profile 读写。
- 五种模式的 `gamemode_*.cfg` 采用上游新的热身参数（`mp_warmuptime_all_players_connected`、`mp_endwarmup_player_count`），本 fork 的 `mp_warmup_start` 与 F9/F10 暂停键保留。

## 移除 RayTrace

RayTrace 的原生模块已经不再对外发布 `CRayTraceInterface002`：`Load()` 在接口查询阶段就失败，`game/bin/win64/RayTrace.log` 停在 10 月 1 日。托管侧每次都会抛 `Nullable object must have a value`，依赖它的插件要么拿到 null 静默降级，要么让回调崩掉。

`BotAimImprover` 原来借 RayTrace 做视线检测。能力取到 null 时它把**每个**瞄准点都当成可见——这比报错更隐蔽，表现为隔墙瞄准。

现在两处都改用 CounterStrikeSharp 自带的 `Trace.TraceEndShape`（`BotState`、`NadeSystem` 本来就在用），视线检测不再依赖任何原生模块：

- `BotAimImprover` 的 `PointVisibleFromEye` 改为 `Trace.TraceEndShape(eye, end, null, opts)`
- `NadeSystem` 移除 `RayTraceApi` 引用（它的 Trace 早就是 CSS 版本）
- 构建不再需要 `RayTraceApiPath`，相应的下载与哈希逻辑一并删除
- 打包、安装、模式切换、安装检查里所有 RayTrace 条目移除；上游归档里遗留的 `RayTrace.vdf` 会在打包时删掉
- `verify-workspace` 新增断言：两个插件必须继续使用 CSS Trace，且不得再出现 `RayTraceAPI`

实测一局：`overrides=2492 head_points=2481 body_points=11 errors=0`，整份日志没有任何 RayTrace 条目。

## BotHider 身份数据换格式

BotHider 0.7 把 `bot_info.json` 从「以名字为键」改成「以 32 位账户 ID 为键、名字放在 `player_name` 里」。

- 旧格式会被自动识别，配置文件不需要手动迁移。
- 本 fork 的 1941 条身份全部迁移，并合并了上游新增的 3452 条，现在共 5379 条可用身份、515 条停用身份。
- 面板（Rust）、`MatchCore.BotIdentityCatalog`、`PlusMatchCoordinator` 三处读取逻辑都同时支持两种格式。
- 重名身份不再让面板报错，按首次出现的那条处理。

## 修复

- 战术板在 CS2 目录尚未解析完成时会拿空路径调后端，弹出「所选 CS2 目录无效或不可访问」；四个 effect 都加了 `!csgo` 守卫。
- 打包脚本现在会校验 BotController 与 BotVision 的原生 DLL 哈希，缺文件或版本不符直接失败。
- 预览模式（饰品预览）现在也会停用 `PlusTactics`、`BotVision.vdf` 与三个原生模块的 `config.json`。

## 已知问题

- 自定义行为树在完整竞技对局里仍未整场验证，默认保持引擎自己的树。
- 视线检测现在只认世界几何（`Masks.SolidBrushOnly`），与 `BotState` 的闪光视线判定一致；若要区分烟雾或可穿透材质需单独加掩码。

## 升级说明

覆盖安装即可。`bot_info.json` 会自动迁移，遥测库继续沿用；模式布局会在第一次切换模式时重写 `.csbip-disabled` 后缀。已安装 RayTrace 的机器可以在升级后手动删掉 `addons/RayTrace`、`addons/counterstrikesharp/plugins/RayTraceImpl` 与 `addons/metamod/RayTrace.vdf`，留着也不会再被加载。
