# R10 发布版启动入口补丁（多宿主适配）

## 为什么改

R5～R9 那条「逐字红线」是为**简幻云 AIO** 定制的：靠人把
`mise use -g dotnet@8.0.408 &&` 粘在面板启动命令里。面板「自动更新服务器端口等信息」
一冲就丢前缀，PATH 上的 `dotnet` 是没绑版本的空 shim，直接
`No version is set for shim: dotnet` 退出。

发布包要给别人用，不能假设别人也是简幻云、也是 32054、也把世界叫 `world.wld`。

## 这次覆盖的宿主差异

| 维度 | 旧版 | 发布版 |
|---|---|---|
| .NET 版本 | 硬写 8.0.408，缺这个 patch 就挂 | 8.0.408 → 8.0 → 8 逐级退；无 mise 直接跳过 |
| 空 shim | 当成可用 dotnet 直接 exec | `--version` 实跑校验，不通过就换路径 |
| 只有 .NET 9/10 | 起不来 | 自动 `DOTNET_ROLL_FORWARD=Major` |
| dotnet 位置 | 只信 PATH | PATH → `mise which` → 6 个常见绝对路径 |
| 端口 | 写死 32054 | `--port` > `SERVER_PORT`/`PORT` > 32054 |
| 世界文件 | 强行 `WORLD_FILE=world.wld` | 调用方给了就尊重；否则只在文件真实存在时补；都没有交给程序内置平坦世界 |
| 实验候选帧 | 默认开（发布会乱发 21/23 探针） | 默认关，`EXPERIMENT_ENABLED=true` 才开 |
| dll 扫描 | 默认开 | 默认关，`ANALYSIS_ENABLED=true` 才开 |
| 客户端类型 | 只能 BL | `PROOF_MODE=off` 接原版客户端 |
| Windows / 纯 runtime 容器 | 不支持 | 文档给裸 `dotnet ...` 命令 |

## 面板怎么填（以后固定下来）

```
sh start.sh
```

就这一句，保存在面板「启动命令」设置里，不是控制台敲一次。

- 分配端口：环境变量 `SERVER_PORT=xxxxx`，或 `sh start.sh --port xxxxx`
- `ID5_QUIET=true` 放面板「环境变量」栏（降噪，别塞进启动命令）
- **内部验 21/23 必须加** `EXPERIMENT_ENABLED=true`（发布默认关了探针）
- 启动后会打一行 `entrypoint: ...`，列出实际 dotnet / 世界文件 / 实验开关

## 给落地 agent 的指令（可直接复制）

```
任务：落地 R10 发布版启动入口补丁（多宿主适配），触发 CI 重新出 panel zip。
附件：r6_release_entrypoint.zip（完整文件覆盖包，禁止 git apply / patch -p1）

1. 解压，按同名覆盖，只动这 6 个仓库路径 + 1 个说明文件：
     server/start.sh
     server/src/BunnyLoader.Server/Config.cs
     tools/check-startup-command.sh
     README.md
     docs/panel-deploy.md
     prebuilt/README.md
     UPDATE_NOTES.md            （仓库根目录，新增，可选提交）
2. 自检：sh tools/check-startup-command.sh → 必须全 PASS（零依赖，不用 dotnet）
3. git add 只加上述路径 → commit → push main
4. 等 panel package job 全绿，取 Releases tag=panel 的
   bunny-loader-server-panel.zip
5. 不要改 .github/workflows/build.yml；不要动
   CandidateInjector.cs / Session.cs / tools/check_vanilla_layout.py；
   不要跑 dotnet build/restore；不要用 git add -A

注意：build.yml 的 id:5 ≥97 门禁不受影响 —— CI 里容器直接跑
`dotnet BunnyLoader.Server.dll`，不走 start.sh，ID5_QUIET 默认 false。
```

## 不变的东西

- 字段表 / 5 个 vanilla 候选 / `inIds` 判据：`CandidateInjector.cs` 一字未动
- `EXPERIMENT_LAYOUT=legacy` 回退 v2 八帧仍可用
- 旧红线命令逐字保留在 start.sh / README / panel-deploy，简幻云 AIO 可一键回退
- `build.yml` 未改：CI 打包仍 `cp ../start.sh start.sh`，release notes 本来已写 `sh start.sh`

## 已知边界

- `config/server.json` 未改（沙盒工作区里该文件为空）。实验开关靠
  `EXPERIMENT_ENABLED` 环境变量在 start.sh 层兜住；若仓库里该文件确实写了
  `experiment.enabled: true`，走 start.sh 仍会被脚本导出的 false 覆盖，安全。
- 走裸 `dotnet BunnyLoader.Server.dll`（Windows / 纯 runtime 容器）时，
  start.sh 的发布默认值不生效，实验帧仍是 config 默认值。那条入口只给部署用，
  取证一律走 `sh start.sh`。
