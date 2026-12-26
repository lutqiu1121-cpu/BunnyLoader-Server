# 维护工具

本目录保留服务端开发期间使用的维护工具，**不是运行服务端所必需**。这些工具在原开发环境中位于 `/root/work`，脚本和源码中有一些制作机绝对路径、`dotnet` 工具路径和示例配置，直接复用时请先按你的环境修改路径。

| 工具 | 用途 |
| --- | --- |
| `facadegen/` | 根据柠版启动器的 `BunnyLoader.dll`、tModLoader 与模组 DLL 生成 `compat/facade_out/` 下的兼容门面 C# 源码 |
| `facadecomplete/` | 扫描模组 DLL 的成员引用，为门面程序集补上缺失方法/字段/构造器 |
| `staticfix/` | 将门面中的静态 getter/setter 转发到 tModLoader 对应的静态字段或属性 |
| `modfix/` | 将模组中无法匹配的显式 override / call 目标修复到门面类型（开发灾厄兼容时使用） |
| `scripts/post_facade.py` | 对刚生成的 `facade_out` 应用手工补丁（单例、配置类、数组桥接等） |
| `scripts/patch_compat_item.py` | 给兼容门面中的 `BunnyLoader.Compatibility.Items.Item` 桥接实现打补丁 |
| `scripts/pack_tmod.py`、`scripts/pack_calamity.py` | 将目录/`.bl` 内容打包成 `.tmod` |
| `scripts/ning_tml_mock.py` | 发送柠版 proof/68 号模组清单并进行加入门禁测试的模拟客户端 |
| `scripts/ning_protocol_tests.py`、`scripts/ning_nomod_tests.py` | 模拟客户端与协议回归脚本 |
| `scripts/find_xrefs.py` | 扫描 .NET DLL 中类型/成员引用的小工具 |
| `il2cpp_stub/stub.c` | 提供 `il2cpp_thread_current` 的兼容桩源码（运行包内的 `server/bin/libil2cpp.so` 为对应架构构建产物） |

## 开发顺序（原制作环境）

1. 用 `facadegen` 从启动器 `BunnyLoader.dll`、tModLoader 和模组目录生成 `facade_out`；
2. 运行 `scripts/post_facade.py` 给门面源码打手工补丁；
3. 编译 `compat/facade` 下的 `BunnyLoader.csproj`；
4. 用 `facadecomplete` 补全缺失成员，再用 `staticfix` 转发静态成员；
5. 将最终 `BunnyLoader.dll` 放入服务端 `server/bin/`，按 `source/README.md` 的方式打包并测试。

以上流程依赖具体的模组 DLL 和服务端目录布局；仓库中的源码是记录制作结果与维护入口，不保证在任意环境下无需修改即可执行。
