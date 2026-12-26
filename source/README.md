# 兼容层与重建说明

本目录**不是完整的 tModLoader 源码树**，只保存这个服务端用到的兼容层、改过的服务端源文件和配置副本，方便以后维护。运行服务端不需要本目录。

## 内容

- `tModLoader-overrides/`：改过的 tModLoader 1.4.6 服务端源文件（按原相对路径放置）：
  - `Net/NingCompat.cs`：柠版协议 1/2 proof、68 号消息 `bunnyloader-sync:` 模组清单校验、`sync-plan` 下发、加入门禁；
  - `Netplay.cs`：在发送 163（ServerInfo）前下发 RGN 服务端证明；
  - `MessageBuffer.cs`：拦截 proof 帧；请求世界数据前检查加入门禁；68 号消息调用 `HandleBunnyHello`；
  - `ModLoader/ModNet.cs`：版本检查接受 `Terraria<curRelease>` 形式的原版版本串；
  - `RemoteClient.cs`：记录 proof/hello 状态，断开复位时清零；
  - `ModLoader/Mod.cs`：为 facade `ModConfig` 设置静态 `Instance`；
  - `ModLoader/ModContent.cs`：把 mod JIT 改为同步执行，避免与内容加载竞争；
  - `Recipe.TML.cs`：`SetupModdedTileInheritance` 跳过 `AdjTiles == null` 的 ModTile。
- `compat/facade_out/`：服务端兼容门面的 C# 生成源码（包含手工补丁）。直接重建时以这里为准。
- `compat/facade/BunnyLoader.csproj`：兼容门面工程文件，引用制作机上的 tModLoader/FNA/ReLogic 路径，迁移时需按新环境修改。
- `server-config.NingServerCompat.json`：`server/bin/NingServerCompat.json` 的副本。

## 重建要点

1. 以 tModLoader 1.4.6 仓库（commit `b181078`）的 `setup-cli.sh decompile --server-only` 生成 1.4.6.2 服务端源码；
2. 将 `tModLoader-overrides` 中的文件按相对路径覆盖到 `src/tModLoader/Terraria/`，然后执行：

```bash
cd src/tModLoader
dotnet build Terraria/Terraria.csproj -c Release --no-restore
```

3. 用 `compat/facade_out` 和 `compat/facade/BunnyLoader.csproj` 生成兼容门面程序集 `server/bin/BunnyLoader.dll`；
4. 启动脚本和配置按根目录 `README.md` 的说明放置。

## 维护工具

本仓库另外在 `build-tools/` 下保留了制作时使用的门面生成、成员补全、静态转发、打包和模拟客户端工具，以及 `libil2cpp` 桩源码；它们不属于运行所必需，详见 `build-tools/README.md`。

## 注意

- tModLoader 构建为开发版本，显示版本为 `9999.0`，依赖 .NET 10。
- `server/bin/libil2cpp.so` 是兼容层需要的桩库（提供 `il2cpp_thread_current`），不要删除。
- 服务端不写死任何模组；模组清单来自 `NingServerCompat.json` 和模组目录中的 `.blmeta.json`。
