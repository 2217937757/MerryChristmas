# 星夜 · 圣诞快乐（H5 版）

由 C# / WPF 桌面小程序 `MerryChristmas-Source`（星夜圣诞树 2.0）移植而来的单文件 H5 页面。图形、配色、动画与交互逻辑均按原源码逐项复刻，**零外部素材、零依赖、离线可用**。

## 打开方式

直接用浏览器打开 `index.html`，或部署到任意静态站点 / GitHub Pages。

## 功能

- 纯 Canvas 绘制：渐变圣诞树、积雪层、彩灯串、彩球、星星、礼物盒、星夜飘雪、标题「圣诞快乐」
- **单击 / 点击 / 空格 / 回车**：开关彩灯（含切换时的星芒爆发效果）
- **拖动 / 方向键**：移动圣诞树位置，自动限制在视口内
- **右键 / 长按 / 菜单键**：设置菜单（小号 / 中号 / 大号、始终置顶、飘雪、彩灯闪烁、退出圣诞树）
- 底部快捷栏：灯光开关、飘雪、闪烁、尺寸循环、导出 PNG（对应原版 `preview` 的 `Merry.png` / `Off.png`）、复位
- 帧率无关的动画循环：按原版 40ms 步进换算，60Hz 与 120Hz 屏幕速度一致
- 移动端点按与长按适配、键盘可访问

## 文件

| 文件 | 说明 |
| --- | --- |
| `index.html` | 完整 H5 页面（内联 CSS / JS） |
| `preview.png` | 页面渲染预览图 |
| `Merry.cs` | 原始 C# / WPF 源码，供对照 |
| `build.cmd` | 原版 Windows 编译脚本 |
| `说明.txt` | 原版说明 |

## 移植对照

| 原版（WPF） | H5 |
| --- | --- |
| `DrawingContext` / `Geometry.Parse` | Canvas 2D + 内置 M/L/Q/Z 路径解析器 |
| `LinearGradientBrush` / `RadialGradientBrush` | `createLinearGradient` / `createRadialGradient` |
| `DispatcherTimer` 40ms | `requestAnimationFrame` + 时间步长换算 |
| `RenderTargetBitmap` 导出 PNG | `canvas.toDataURL('image/png')` |
| 右键 `ContextMenu` | 自定义右键菜单 + 移动端长按 |
| `Window.DragMove` | Pointer Events 拖动 |
