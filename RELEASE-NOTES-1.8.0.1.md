# Local Arena v1.8.0.1

## 修复：bot 会隔着烟雾瞄准

`BotAimImprover` 的视线检测换成 CounterStrikeSharp 的 `Trace.TraceEndShape` 之后只认**世界几何**（墙、地板、箱子），而 CS2 的烟雾是粒子体积、不是 brush，所以整片烟对射线是透明的——bot 会直接隔烟锁定并开枪。

现在每次瞄准点都会额外做一次烟雾判定：

- 每 0.5 秒枚举一次 `smokegrenade_projectile`，只保留 `DidSmokeEffect` 为真、且距引爆 tick 未超过 18 秒的云
- 以引爆点为中心、半径 144 单位建一个球，计算「bot 眼睛 → 瞄准点」线段到球心的最短距离
- 线段穿球即判定被遮挡，该瞄准点直接跳过，改试下一个部位

实测一局（Dust II，双方都在投烟）：烟雾期间日志记录 `entities=5 deployed=3 blocking=3`，瞄准统计 `overrides=1358 errors=0`，没有任何异常。

## 顺带修复

- 移除 RayTrace：原生模块已不再发布 `CRayTraceInterface002`，托管侧每次都抛异常，依赖它的插件要么静默降级要么让回调崩掉。视线检测现在完全走 CounterStrikeSharp 自带实现，构建也不再需要 `RayTraceApi.dll`。

## 已知限制

- 烟雾半径按 144 世界单位估算（CS2 烟雾的实际可视半径会随视角和烟内位置略有变化），边缘处可能误判。
- 只按球体近似判断，没有考虑烟雾被墙切开的情况；贴墙的烟仍会挡住墙后一小段。
- 闪光弹的视线判定（`BotState`）本来就由引擎处理，本次未改动。

## 升级说明

只替换插件即可，无需改配置。
