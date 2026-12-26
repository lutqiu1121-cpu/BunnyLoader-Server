# BunnyLoader-Server

> 面向柠版泰拉启动器（BunnyLoader 修改版）的 Terraria 1.4.6.2.1 面板服

[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Status: v0.0.1-beta](https://img.shields.io/badge/Status-v0.0.2--beta-orange.svg)](https://github.com/lutqiu1121-cpu/BunnyLoader-Server/releases/tag/v0.0.2-beta)
[![Runtime: .NET 10](https://img.shields.io/badge/Runtime-.NET%2010-lightgrey.svg)](https://dotnet.microsoft.com/)

**当前版本：v0.0.2-beta（早期测试版，内置灾厄模组测试包）· 2026-12-26**

这是一个基于 **Terraria 1.4.6.2 官方服务端** 与 **tModLoader 1.4.6 服务端代码** 构建的柠版（BunnyLoader）模组服务端项目。项目加入了柠版协议兼容层、模组清单校验与 `.bl` 兼容门面，目标是在服务端真实加载经过转换的 C# `.bl` 模组，并让服务端与客户端的模组列表/版本保持一致。

> **版本线说明**：本仓库原有 `v0.9` 独立实现已归档至 [`legacy-v0.9`](https://github.com/lutqiu1121-cpu/BunnyLoader-Server/tree/legacy-v0.9) 分支和历史 Releases；`main` 上的新架构版本号自 `v0.0.1-beta` 起重新计算。

## 下载

运行包可直接从 Releases 获取：

- [v0.0.1-beta](https://github.com/lutqiu1121-cpu/BunnyLoader-Server/releases/tag/v0.0.2-beta)
  - 文件：`bunny-loader-server-tmodloader-v0.0.1-beta-20261226.zip`
  - SHA-256：`f29b6ccf5fae780520c4cd7d24c0ddf048a7ec57d0d9653784a1d2f15fdb1da8`
- 包内**不含模组和世界存档**，解压后的根目录即包含 `start.sh`、`server/`、`server-data/`、`docs/` 和 `source/`。

## 快速开始

1. 确认环境为 Linux + **.NET 10** 运行时（`Microsoft.NETCore.App 10.x`）。
2. 将 v0.0.2-beta 压缩包**解压到面板服务端目录，解压后的内容直接放在根目录**，不要再包一层目录。
3. 通过面板或环境变量启动：

```sh
# start.sh 支持 SERVER_PORT 或 PORT；不会写死端口
SERVER_PORT=<面板分配的端口> ./start.sh

# 首次启动会在 server-data/Worlds/ 自动生成 World.wld（可用 WORLD_NAME、WORLD_SIZE 调整）
```

4. 包内已带世界 `server-data/Worlds/CalamityTest.wld`，启动后直接加载；若世界目录为空会自动创建。日志位于 `server/bin/tModLoader-Logs/server.log`。
5. 当前配置 `mods` 为 CalamityMod 2.2.4-r.29、`enforceBunnyMods: false`；普通 `tModLoader` 的 `.tmod` 会在启动前被 `start.sh` 拒绝。

配置方式、协议细节、模拟测试结果和已知限制见 [`docs/README.md`](docs/README.md)，主要文件：

- [`docs/协议与校验.md`](docs/协议与校验.md)：柠版 proof、68 号消息模组清单、`NingServerCompat.json` 字段、普通 tModLoader 模组拒绝规则。
- [`docs/版本说明.md`](docs/版本说明.md)：v0.0.1-beta 发行范围与验证摘要。
- [`docs/免责声明.md`](docs/免责声明.md)：完整免责声明与使用限制。
- [`docs/验证记录-20261226.txt`](docs/验证记录-20261226.txt)：本机测试记录及未验证项。

## 仓库结构

```text
README.md                  项目说明（本文件）
LICENSE                    本项目 MIT 许可
THIRD_PARTY_NOTICE.md      第三方内容与许可说明
start.sh                   面板环境启动脚本
docs/                      协议、版本、免责声明和验证记录
source/                    兼容层源码、tModLoader 改动文件、配置副本
source/build-tools/        开发期维护工具与模拟客户端（非运行必需）
```

本仓库是源码与文档仓库，**不存放** Terraria 服务端二进制、tModLoader 二进制、模组或世界存档；这些运行文件由 Releases 压缩包提供。运行包与源代码的关系见 [`source/README.md`](source/README.md)。

## 功能概览

- **柠版协议兼容**：支持协议 1/2 服务端证明帧、客户端 proof 校验与 68 号消息 `bunnyloader-sync:` 模组清单。
- **模组一致性校验**：服务端可配置 `mods` 列表，按顺序比较数量、`uid` 与 `version`；不一致时下发 `sync-plan` 并拒绝加入。
- **`.bl` 兼容门面**：用 `BunnyLoader` 兼容程序集承接 `.bl` 转换包的 API 引用；当前仅验证过 C# 模组的静态加载流程，不代表完整玩法兼容。
- **面板服适配**：`start.sh` 使用环境变量传入端口、支持首次自动建世界，解压后的根目录直接作为服务端目录。
- **内置灾厄测试包**：v0.0.2-beta 发行包内置灾厄模组与预置世界；源码仓库本身不存放模组或世界二进制。

## 验证与已知限制

截至 v0.0.2-beta，已完成的验证是**本机 Linux arm64 + .NET 10** 环境下的模拟客户端测试：握手、welcome、物品 8867/8868 同步、世界数据、PlayerInfo 以及 60 秒稳定在线（无踢出、无 Watchdog 卡死）。**没有**在真实柠版启动器客户端或真机游戏上验证，也没有在 x86_64 面板主机上实测。其他模组、`.bl` 转换包的完整兼容性和玩法表现未逐个验证。

完整说明请以 [`docs/免责声明.md`](docs/免责声明.md) 和 [`docs/版本说明.md`](docs/版本说明.md) 为准。

## 源码与重建

- `source/README.md` 说明如何从 tModLoader 1.4.6 服务端源码和本仓库的兼容层重新生成服务端。
- `source/build-tools/` 保留了开发期的 `facadegen`、`facadecomplete`、`staticfix`、`modfix`、打包脚本和 `ning_*.py` 模拟客户端；详见其中的 `README.md`。这些工具不是运行服务端所必需的。

## 许可

本项目自己编写的源码、脚本和文档采用 [MIT License](LICENSE) 开源。

本源码仓库**不包含** Terraria、官方服务端、tModLoader 官方发行物、BunnyLoader/柠版启动器或模组二进制；v0.0.2-beta 发行包按测试用途内置了用户提供的灾厄 `.bl` 转换得到的 `CalamityMod.tmod`。这些内容的版权归各自权利人所有。发布压缩包中附带的第三方运行文件以及本项目对 tModLoader 的改动的许可情况，见 [`THIRD_PARTY_NOTICE.md`](THIRD_PARTY_NOTICE.md)。

本项目是社区适配项目，与 Re-Logic、505 Games、tModLoader Team 或柠版启动器作者没有隶属关系，也不代表其官方认可。
