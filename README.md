# BunnyLoader Server

A standalone, incremental server implementation for the Bunny Loader-modified Terraria mobile client. This repository contains independent server code and protocol observations; it does not include Terraria or Bunny Loader source code.

## Status

R5 connection and world-entry flow is regression-tested. The current R6 implementation includes an in-memory tile overlay, per-player SSC profile persistence and override, and world-file discovery. Item drops and NPC sync are under verification against the 1.4.5 / release 326 wire layout; projectiles, damage, buffs, and chests are **not implemented**.

## Use

Download `bunny-loader-server-panel.zip` from [GitHub Releases](https://github.com/lutqiu1121-cpu/BunnyLoader-Server/releases/tag/panel) and extract it to the server root. Put the world file at `world.wld`, `world/world.wld`, or as the only `.wld` file in `world/`; with no world file the server builds a flat world.

**启动命令：sh start.sh**

That single line is the whole panel command. `start.sh` adapts to the host: it pins .NET 8 when `mise` is present, verifies that `dotnet` is actually executable (an unbound mise shim is not), falls back to common absolute paths, enables roll-forward when only .NET 9/10 is installed, respects `SERVER_PORT` / `PORT`, and never forces a `WORLD_FILE` onto a deployment that does not have one. Experiment candidate frames and the offline dll probe are **off by default** in release deployments.

| Host | Startup command |
|---|---|
| Any Linux panel (recommended) | `sh start.sh` |
| Panel assigns the port | `SERVER_PORT=xxxxx sh start.sh` or `sh start.sh --port xxxxx` |
| Plain runtime container / no shell wrapper | `dotnet BunnyLoader.Server.dll --port 7777` |
| mise image without a global default | `mise exec dotnet@8 -- dotnet BunnyLoader.Server.dll --port 7777` |
| Windows | `dotnet BunnyLoader.Server.dll --port 7777` |
| Legacy 简幻云 AIO fallback | `mise use -g dotnet@8.0.408 && env WORLD_FILE=world.wld dotnet BunnyLoader.Server.dll --port 32054` |

Protocol取证 mode (internal use only): `EXPERIMENT_ENABLED=true ANALYSIS_ENABLED=true sh start.sh`. To accept a vanilla client instead of the Bunny Loader client, set `PROOF_MODE=off`.

Player profiles are stored under `Players/<player-name>.plr`. The archive includes a generated, synthetic default template. Back up `Players/` and the world file before testing. This is experimental server software, not a production Terraria server replacement.

## Build and tests

CI uses Docker to compile the .NET 8 service, run protocol/profile self-tests, and exercise the handshake/world-entry flow with a synthetic client. Local checks:

```bash
sh tools/check-startup-command.sh
docker build -t bunny-loader-server:ci ./server
docker run --rm bunny-loader-server:ci --selftest
docker run --rm bunny-loader-server:ci --plr-selftest
python3 tools/proto_ref.py selftest
```

## Protocol safety

The mobile client is modified. Preserve the tested R5 sequence (`7 -> 10×40 -> 49 -> 14 -> 12 -> 129`) and never parse id:13 coordinates. IDs whose payload layout has not been verified against this client are intentionally ignored; do not add guessed packet serializers.

## Candidate injection experiment (R6 evidence gathering)

`config/server.json` ships with `experiment.enabled: true`. On the `id:8` trigger the server starts an **independent** task (no longer waiting for the ~30s SSC coverage to finish), waits `initialDelayMs` (3s), then sends eight **unverified** candidate frames at 1-second intervals and stops. The first three are byte-identical to v1 for cross-run comparison; the remaining five sweep common payload widths for `id:21` / `id:23`. Field order is reconstructed from public protocol documentation only — no TShock / OTAPI / Terraria source is copied.

Each candidate logs `experiment.candidate` (full payload hex) → `experiment.candidate.sent` → `experiment.probe` (`deltaIn` plus any `21/23/24/44` frames seen back). Cancellation or I/O errors log `atIdx`, so the last attempted index is always identifiable. All frames also go through `frame.send` and the `s2c` capture.

These candidates are **not protocol conclusions**. They exist only to make the client render an item or NPC so it emits real `id:24` / `id:44` frames back. The injector is isolated in `Experiment/CandidateInjector.cs`, builds frames only, and sends through the normal `SendAsync` path. Nothing here is merged into the normal message-handling path until a real-device test confirms a layout. Set `experiment.enabled` to `false` to disable it entirely. In v1 all three candidates were silently ignored by the client (no crash, no reply, connection stayed alive), so a fully silent v2 run would point to a different root cause rather than a wrong length.

`mods.check` (R9) is a log-only comparison of the client's `bunnyloader-sync:` mod list against `config.mods`. A mismatch warns but never disconnects the client.

## Offline client-dll probe (no shell required)

Some panels expose only a process-stdin command box, not an OS shell — `python3`, `dotnet --list-sdks` and `ilspycmd` cannot run there. So the probe is compiled into the server itself. `config.analysis.enabled` defaults to `true`: on startup the server looks for `analysis/client.dll`, `analysis/BunnyLoader.dll`, `BunnyLoader.dll` or `client.dll` in the instance directory, parses its PE / CLI header / `#Strings` heap with plain BCL (no NuGet, no network, no external tools), and writes a text report to `analysis/proto_notes.txt`. Log lines `dll.probe.start` / `dll.probe.done` carry the summary. If no file is present it logs `dll.probe.skip` and serves normally.

Upload the client dll **after** replacing the zip, then restart — a full overwrite may clear the directory. The binary stays in your instance: it is never committed, never sent back, and no source is reproduced. The report lists only type/method names and fingerprint hits. This answers which ids and handlers exist; field order for `id:21/23/24/44` is IL-level and needs a targeted second round or real bidirectional hex. If the CLI header is empty the assembly is native/AOT and the managed layer holds no protocol info.

## License and upstream notice

This repository contains an independent implementation and protocol observations, not Terraria or Bunny Loader source code. See [LICENSE](LICENSE). Compatibility with third-party software is not an endorsement by its authors. Users are responsible for complying with applicable game, mod, and hosting terms.
