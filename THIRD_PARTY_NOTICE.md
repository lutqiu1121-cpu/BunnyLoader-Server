# 第三方内容说明

本仓库和本项目发布包（Release）按 **MIT License** 分发本项目自己编写的源码、脚本和文档。该许可**不覆盖**下列第三方内容；第三方内容归其原权利人所有，并按各自的许可或协议使用。

## 1. Terraria 与官方服务端

Terraria、TerrariaServer 及相关商标、游戏资源归 Re-Logic / 505 Games 等原权利人所有。

v0.0.2-beta 运行包（Release 压缩包）附带 Terraria 1.4.6.2 官方服务端文件，仅用于实现与柠版客户端的联机兼容。本项目不主张这些文件的所有权，也不对其重新授权；使用它们需要遵守 Terraria 的最终用户协议和其他适用条款。

## 2. tModLoader

tModLoader 的版权归 tModLoader Team 所有，采用 MIT License。本项目的服务端基于 tModLoader 1.4.6 服务端代码（对应仓库 commit `b181078`）构建，并包含本项目为柠版兼容而做的修改（见 `source/tModLoader-overrides/`）；这些修改同样以 MIT License 提供。

tModLoader 的许可原文：

```text
Copyright 2019 tModLoader Team

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
```

## 3. 柠版泰拉启动器（BunnyLoader 修改版）与 .bl 模组

柠版泰拉启动器、BunnyLoader 启动器及其相关文件归各自作者所有；本项目没有打包或分发启动器 APK、`libbunny.so`、`BunnyLoader.dll` 等文件，也不对其重新授权。

`.bl` 模组（包括灾厄及其附属内容）归各模组作者所有。v0.0.2-beta 测试包内置了由用户提供的 `CalamityMod-2.2.4-r.29.bl` 转换得到的 `CalamityMod.tmod`（含 14 个 DLL 与资源），仅用于本次兼容测试，不代表模组作者的官方实现，也不构成对模组内容的重新授权。`source/compat/` 下的兼容程序集源码和生成代码，是为在服务端运行此类模组而编写的兼容层，不代表启动器作者或模组作者的官方实现。

## 4. 运行时与依赖

v0.0.2-beta 运行包中包含 .NET 10 运行时之外的服务端运行文件（例如 FNA、ReLogic、MonoMod、Steamworks.NET、log4net 等第三方组件）及其配置。这些组件归各自权利人所有，按各自许可使用；本项目的 MIT 许可不适用于它们。

## 5. 历史版本

`legacy-v0.9` 分支和历史 Releases 中的旧版内容保留其原有说明与许可条件；其中涉及的官方服务端、模组等第三方内容同样不适用本项目的 MIT 许可。

---

如你是上述内容的权利人，认为此处说明或引用方式需要调整，欢迎在本仓库提交 Issue 联系。
