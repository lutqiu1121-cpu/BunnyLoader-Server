#!/bin/sh
# 发布版启动入口自检。
#
# R5～R9：验「面板启动命令逐字红线」——start.sh 当时还不能用，
#   所以 CI 强制三处活文档逐字抄同一条 mise+env 长命令（只适配简幻云 AIO）。
# R10（发布版）：start.sh 转正为唯一入口，自己适配多种宿主；
#   面板只填 `sh start.sh`。门禁随之改成验「入口自洽 + 无宿主硬假设 + 文档一致」。
#
# 退出码：0 = 通过；1 = 有违规。

set -e
cd "$(dirname "$0")/.."

REDLINE='mise use -g dotnet@8.0.408 && env WORLD_FILE=world.wld dotnet BunnyLoader.Server.dll --port 32054'
ENTRY='启动命令：sh start.sh'
fail=0

say() { printf '%s\n' "$*"; }
bad() { printf 'FAIL  %s\n' "$*"; fail=1; }
ok()  { printf 'PASS  %s\n' "$*"; }

S=server/start.sh

# 1) mise 版本绑定：精确 8.0.408 优先，且要有弹性回退（别的 8.0.x patch 也能跑）
grep -Fq 'mise use -g dotnet@8.0.408' "$S" \
  && ok 'start.sh 优先绑定 .NET 8.0.408' \
  || bad 'start.sh 缺少 8.0.408 精确绑定'
grep -Fq '|| mise use -g dotnet@8' "$S" \
  && ok 'start.sh 有 8.x 弹性回退（非简幻云镜像也能起）' \
  || bad 'start.sh 只认 8.0.408，换台服务端会挂'

# 2) 不能把空 shim 当可用 dotnet
grep -Fq -- '--version' "$S" \
  && ok 'start.sh 验证 dotnet 可执行（防空 shim）' \
  || bad 'start.sh 未验证 dotnet --version'

# 3) 高版本 runtime 兜底
grep -Fq 'DOTNET_ROLL_FORWARD' "$S" \
  && ok 'start.sh 支持 .NET 9/10 roll-forward' \
  || bad 'start.sh 缺高版本 runtime 兜底'

# 4) 世界文件不能硬设（不同服务端路径/命名不同，甚至没有 .wld）
grep -Fq 'WORLD_FILE:=world.wld' "$S" \
  && bad 'start.sh 仍强制 WORLD_FILE=world.wld（会盖掉别的部署）' \
  || ok 'start.sh 不强制覆盖 WORLD_FILE'
grep -Fq '[ -f world/world.wld ]' "$S" \
  && ok 'start.sh 兼容 world/ 子目录' \
  || bad 'start.sh 未兼容 world/ 子目录'

# 5) 端口优先级
grep -Fq 'SERVER_PORT' "$S" && grep -Fq -- '--port 32054' "$S" \
  && ok 'start.sh 端口优先级 --port > SERVER_PORT/PORT > 32054' \
  || bad 'start.sh 端口优先级不完整'

# 6) 发布默认：实验探针与 dll 扫描都关
grep -Fq 'EXPERIMENT_ENABLED:=false' "$S" && grep -Fq 'ANALYSIS_ENABLED:=false' "$S" \
  && ok 'start.sh 发布默认关闭实验帧与 dll 探针' \
  || bad 'start.sh 发布版仍默认发实验候选帧'
grep -Fq 'EXPERIMENT_ENABLED' server/src/BunnyLoader.Server/Config.cs \
  && ok 'Config.cs 支持 EXPERIMENT_ENABLED 覆盖（取证时打开）' \
  || bad 'Config.cs 未读取 EXPERIMENT_ENABLED，开关无效'

# 7) 三处活文档统一指向发布入口
for f in README.md docs/panel-deploy.md prebuilt/README.md; do
  if grep -Fq "$ENTRY" "$f"; then
    ok "$f 指向发布入口 sh start.sh"
  else
    bad "$f 缺少发布入口说明：$ENTRY"
  fi
done

# 8) 旧红线命令必须原样保留（简幻云 AIO 一键回退）
for f in "$S" README.md docs/panel-deploy.md; do
  if grep -Fq "$REDLINE" "$f"; then
    ok "$f 保留 R5～R9 fallback 原文"
  else
    bad "$f 丢了 fallback 命令：$REDLINE"
  fi
done

# 9) 脚本语法（CI 不真跑它，静态验）
if sh -n "$S"; then ok 'start.sh 语法通过'; else bad 'start.sh 语法错误'; fi

# 10) 发布 zip 必须真的带 start.sh
grep -Fq 'cp ../start.sh start.sh' .github/workflows/build.yml \
  && ok 'CI 把 start.sh 打进 panel zip' \
  || bad 'CI 未打包 start.sh'

if [ "$fail" -ne 0 ]; then
  say ""
  say "发布入口自检未通过。面板启动命令应只有一句：sh start.sh"
  exit 1
fi

say ""
say "发布入口自检通过：多宿主自适应，面板启动命令 = sh start.sh"
