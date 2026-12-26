#!/bin/sh
set -eu

BASE=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
BIN="$BASE/server/bin"
DATA="$BASE/server-data"
MODS_DIR="$DATA/tModLoader-dev/Mods"

# 面板端口：SERVER_PORT 优先，其次 PORT；都没有时不传 -port，由 tModLoader 自行决定。
PORT_VALUE="${SERVER_PORT:-${PORT:-}}"

# 只接受柠版 .bl 转换出来的服务端包；普通 tModLoader 模组（缺少同名 .blmeta.json）拒绝启动。
if [ -d "$MODS_DIR" ]; then
  BAD_MOD=$(find "$MODS_DIR" -type f -name '*.tmod' -print 2>/dev/null | while IFS= read -r modfile; do
    if [ ! -f "${modfile%.tmod}.blmeta.json" ]; then
      printf '%s\n' "$modfile"
      break
    fi
  done)
  if [ -n "$BAD_MOD" ]; then
    echo "启动失败：发现普通 tModLoader 模组 ${BAD_MOD##*/}，缺少同名 .blmeta.json。" >&2
    echo "本服务端只接受从柠版 .bl 转换并带 .blmeta.json 标记的模组包；普通 tModLoader 模组不受支持。" >&2
    exit 1
  fi
fi

DOTNET_BIN="${DOTNET:-}"
if [ -z "$DOTNET_BIN" ] && command -v dotnet >/dev/null 2>&1; then
  DOTNET_BIN=$(command -v dotnet)
fi
if [ -z "$DOTNET_BIN" ]; then
  echo "启动失败：未找到 dotnet，需要 .NET 10 运行时（Microsoft.NETCore.App 10.x）。" >&2
  exit 1
fi
if ! "$DOTNET_BIN" --list-runtimes 2>/dev/null | grep -qE 'Microsoft\.NETCore\.App 10\.'; then
  echo "启动失败：需要 .NET 10 运行时（未找到 Microsoft.NETCore.App 10.x）。" >&2
  exit 1
fi
if [ ! -f "$BIN/tModLoader.dll" ]; then
  echo "启动失败：缺少 $BIN/tModLoader.dll，请确认压缩包已完整解压。" >&2
  exit 1
fi

export LD_LIBRARY_PATH="$BIN${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"

mkdir -p "$DATA/Worlds"
WORLD_NAME="${WORLD_NAME:-}"
if [ -z "$WORLD_NAME" ]; then
  for f in "$DATA/Worlds"/*.wld; do
    [ -f "$f" ] || continue
    WORLD_NAME="${f##*/}"
    WORLD_NAME="${WORLD_NAME%.wld}"
    break
  done
fi
WORLD_NAME="${WORLD_NAME:-World}"
WORLD_FILE="$DATA/Worlds/$WORLD_NAME.wld"

cd "$BIN"
if [ -f "$WORLD_FILE" ]; then
  if [ -n "$PORT_VALUE" ]; then
    exec "$DOTNET_BIN" tModLoader.dll -server -savedirectory "$DATA" -world "$WORLD_FILE" -port "$PORT_VALUE" -noupnp "$@"
  else
    exec "$DOTNET_BIN" tModLoader.dll -server -savedirectory "$DATA" -world "$WORLD_FILE" -noupnp "$@"
  fi
else
  if [ -n "$PORT_VALUE" ]; then
    exec "$DOTNET_BIN" tModLoader.dll -server -savedirectory "$DATA" -world "$WORLD_FILE" -port "$PORT_VALUE" -noupnp -autocreate "${WORLD_SIZE:-1}" -worldname "$WORLD_NAME" "$@"
  else
    exec "$DOTNET_BIN" tModLoader.dll -server -savedirectory "$DATA" -world "$WORLD_FILE" -noupnp -autocreate "${WORLD_SIZE:-1}" -worldname "$WORLD_NAME" "$@"
  fi
fi
