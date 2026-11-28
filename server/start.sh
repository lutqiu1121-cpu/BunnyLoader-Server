#!/bin/sh
# BunnyLoader Server —— 发布版启动入口。
#
# 面板「启动命令」只填一句：sh start.sh
# 显式端口：sh start.sh --port 32054，或环境变量 SERVER_PORT / PORT。
#
# 设计前提：发布包要能跑在不同宿主上，不能假设「简幻云 AIO + mise + 8.0.408 + 32054」。
#   A. 简幻云 AIO / 任何 mise 镜像：PATH 上的 dotnet 常是没绑版本的空 shim，
#      直接 exec 会报 "No version is set for shim: dotnet" 并退出。
#   B. 纯 .NET runtime 容器 / 自带 dotnet 的面板：没有 mise，dotnet 在 PATH 或常见路径。
#   C. 只装了 .NET 9/10 的宿主：框架依赖的 net8 需要 roll-forward 才能起来。
#   D. 面板分配端口、世界文件放在 world/ 子目录、或根本没有 .wld（用内置平坦世界）。
#   E. 发布部署默认不发实验候选帧、不扫 dll；内部取证时显式打开。
#
# 旧 R5～R9 红线命令保留为 fallback，原样可用（简幻云 AIO 专用）：
#   mise use -g dotnet@8.0.408 && env WORLD_FILE=world.wld dotnet BunnyLoader.Server.dll --port 32054

set -e
DIR=$(cd "$(dirname "$0")" && pwd)
cd "$DIR"

# ---- 1) 固定 .NET 版本（仅当宿主有 mise）----
# 优先精确 8.0.408；镜像只装了别的 8.0.x patch 时逐级退让。
# 全部失败也不致命：下面还有 PATH / 绝对路径 / mise exec 三条兜底。
if command -v mise >/dev/null 2>&1; then
  mise use -g dotnet@8.0.408 >/dev/null 2>&1 \
    || mise use -g dotnet@8.0     >/dev/null 2>&1 \
    || mise use -g dotnet@8       >/dev/null 2>&1 \
    || true
fi

# ---- 2) 找真正能跑的 dotnet ----
# 空 shim 也是 -x，所以必须再验一次 --version；验不过就当没找到。
D=""
cand=$(command -v dotnet 2>/dev/null || true)
if [ -n "$cand" ] && "$cand" --version >/dev/null 2>&1; then
  D=$cand
fi
if [ -z "$D" ] && command -v mise >/dev/null 2>&1; then
  cand=$(mise which dotnet 2>/dev/null || true)
  if [ -n "$cand" ] && [ -x "$cand" ] && "$cand" --version >/dev/null 2>&1; then
    D=$cand
  fi
fi
if [ -z "$D" ]; then
  for c in /usr/bin/dotnet /usr/local/bin/dotnet /usr/share/dotnet/dotnet \
           /opt/dotnet/dotnet "$HOME/.dotnet/dotnet" \
           "$HOME/.local/share/mise/installs/dotnet/8.0.408/dotnet" \
           "$HOME/.local/share/mise/installs/dotnet/8/dotnet"; do
    if [ -x "$c" ] && "$c" --version >/dev/null 2>&1; then D=$c; break; fi
  done
fi
if [ -z "$D" ]; then
  echo "找不到可用的 dotnet：请确认镜像自带 .NET 8（或 9/10 + roll-forward）" >&2
  echo "mise 镜像也可试：mise exec dotnet@8 -- dotnet BunnyLoader.Server.dll --port 32054" >&2
  exit 127
fi

# 只装了高版本 runtime 时，让 net8 程序滚上去。
# 已设过的不覆盖；8.x 存在时保持默认（不跨主版本，最稳）。
case "$("$D" --version 2>/dev/null || true)" in
  8.*) ;;
  *) : "${DOTNET_ROLL_FORWARD:=Major}"; export DOTNET_ROLL_FORWARD ;;
esac

# ---- 3) 世界文件：不硬设，交给程序自己发现 ----
# 调用方显式给 WORLD_FILE 就完全尊重；否则只在文件确实存在时补一个，
# 没有 .wld 时留空，让 Program.ResolveWorldPath 用内置平坦世界。
if [ -z "${WORLD_FILE:-}" ]; then
  if [ -f world.wld ]; then
    WORLD_FILE=world.wld; export WORLD_FILE
  elif [ -f world/world.wld ]; then
    WORLD_FILE=world/world.wld; export WORLD_FILE
  fi
fi

# ---- 4) 端口：显式 --port > SERVER_PORT/PORT > 默认 32054 ----
# 自检类参数不需要监听端口，别硬塞 --port。
case " $* " in
  *" --port "*|*" --port="*) ;;
  *" --selftest "*|*" --plr-selftest "*|*" --print-config "*|*" --world-info "*|*" --parse-plr "*|*" --write-builtin-plr "*) ;;
  *)
    if [ -z "${SERVER_PORT:-}" ] && [ -z "${PORT:-}" ]; then
      set -- "$@" --port 32054
    fi
    ;;
esac

# ---- 5) 发布默认值（取证时显式打开）----
: "${EXPERIMENT_ENABLED:=false}"; export EXPERIMENT_ENABLED
: "${ANALYSIS_ENABLED:=false}";  export ANALYSIS_ENABLED
# PROOF_MODE 不在这里设：BL 客户端需要默认 on；接原版客户端时设 PROOF_MODE=off。

echo "entrypoint: sh start.sh | dotnet=$D ($("$D" --version 2>/dev/null || echo '?')) | WORLD_FILE=${WORLD_FILE:-<auto>} | EXPERIMENT_ENABLED=$EXPERIMENT_ENABLED | args=$*"
exec "$D" BunnyLoader.Server.dll "$@"
