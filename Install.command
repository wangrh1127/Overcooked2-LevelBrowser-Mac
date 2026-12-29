#!/bin/zsh -f
# Overcooked! 2 LevelBrowser Mac · 0.9.0-beta.7-mac.1
emulate -LR zsh
set -euo pipefail
export PATH=/usr/bin:/bin:/usr/sbin:/sbin
umask 077
root="${0:A:h}"
url="https://github.com/kfyangc/Overcooked2-LevelBrowser/releases/download/v0.9.0-beta.7/LevelBrowser.dll"
original=7532f2167d1070f700ce7e2525e6eb81d41c3e07d1fa97f44822703a7594c6a1
patchsum=ec78331a75aa9af27e85f49c0adf2c107d39a34ed162a1e179bbe50bc66695d9
result=2b1d6af3f9b6d89bd26c203116aad0030aa6070d3d90b6508db885e20a63d489
die() { print -ru2 -- "安装已停止：$*"; exit 1; }
digest() { shasum -a 256 < "$1" | cut -d ' ' -f 1; }
closed() { if pgrep -ix Overcooked2 >/dev/null; then die "请完全退出胡闹厨房 2 再安装。"; else [[ $? == 1 ]] || die "无法检查游戏是否运行。"; fi; }
check_be() { [[ -e "$1/core/BepInEx.dll" && -e "$1/core/0Harmony.dll" && -d "$1/plugins" ]]; }
print '厨房速选 · Mac 版  |  Overcooked! 2'
[[ -x /usr/bin/bspatch ]] || die '系统缺少 bspatch。'
[[ -f "$root/LevelBrowser.bsdiff" && "$(digest "$root/LevelBrowser.bsdiff")" == "$patchsum" ]] || die '差分文件缺失或损坏，请完整解压安装包。'
closed
game="${OC2_GAME_DIR:-$HOME/Library/Application Support/Steam/steamapps/common/Overcooked! 2}"
be="${OC2_BEPINEX:-}"
if [[ -z "$be" ]]; then
  for candidate in "$game/OC2-Mods/BepInEx" "$game/BepInEx"; do
    if check_be "$candidate"; then be="$candidate"; break; fi
  done
fi
if [[ -z "$be" ]]; then
  print '默认位置未找到 BepInEx 5。请将胡闹厨房 2 的 BepInEx 文件夹拖到本窗口，按回车。'
  IFS= read -r folder || exit 1
  folder="${folder% }"
  be="${(Q)folder}"
fi
[[ "$be" == /* ]] && check_be "$be" || die '未找到 BepInEx 的 core 和 plugins 目录。请先安装并运行 BepInEx 5。'
be="${be:A}"
plugins="$be/plugins"
target="$plugins/LevelBrowser.dll"
[[ -w "$plugins" && ! -L "$target" ]] || die '插件目录不可写或目标是符号链接，请检查路径。'
for item in "$plugins"/**/*.dll(ND.); do
  name="${item:t:l}"
  [[ "$name" != *experienceoptimization* && "$name" != *体验优化* ]] || die "请先将冲突插件移出 plugins 目录：$item"
  if [[ "$name" == levelbrowser.dll && "$item" != "$target" ]]; then
    die "发现另一份厨房速选，请先将它移出 plugins 目录：$item"
  fi
done
previous=none
if [[ -e "$target" ]]; then
  [[ -f "$target" ]] || die '目标不是普通文件。'
  previous=$(digest "$target")
  if [[ "$previous" == "$result" ]]; then print '已经安装了此版本，无需更新。'; exit 0; fi
fi
print -r -- "将安装到 $target"
if [[ "$previous" != none ]]; then print '会先将现有 DLL 备份到插件目录之外。'; fi
print '按回车确认安装，输入其他字符后回车取消。'
IFS= read -r answer || exit 1
[[ -z "$answer" ]] || { print '已取消。'; exit 0; }
work=$(mktemp -d "$be/.levelbrowser.XXXXXXXX") || die '无法创建临时目录。'
cleanup() { rm -f "$work/base" "$work/new"; rmdir "$work" 2>/dev/null || true; }
trap cleanup EXIT
trap 'exit 1' HUP INT TERM
if [[ -f "$root/LevelBrowser.dll" ]]; then
  cp "$root/LevelBrowser.dll" "$work/base"
elif [[ "$previous" == "$original" ]]; then
  cp "$target" "$work/base"
else
  print '正在从 kfyangc/Overcooked2-LevelBrowser 下载原版插件…'
  curl -q --proto '=https' --proto-redir '=https' -fLsS --retry 2 --connect-timeout 15 --max-time 100 --max-filesize 1048576 "$url" -o "$work/base" || die "下载失败。可将下方原版 DLL 放在 Install.command 旁再运行：$url"
fi
[[ "$(digest "$work/base")" == "$original" ]] || die '原版 DLL 校验不通过，需要原作者发布的 v0.9.0-beta.7。'
/usr/bin/bspatch "$work/base" "$work/new" "$root/LevelBrowser.bsdiff" || die '无法应用差分。'
[[ "$(digest "$work/new")" == "$result" ]] || die '生成的 DLL 校验不通过。'
closed
[[ ! -L "$target" ]] || die '目标路径已变化。'
if [[ "$previous" != none ]]; then
  [[ -f "$target" && "$(digest "$target")" == "$previous" ]] || die '安装期间插件发生了变化。'
  mkdir -p "$be/LevelBrowser-backups"
  backup=$(mktemp -d "$be/LevelBrowser-backups/$(date +%Y%m%d-%H%M%S).XXXXXXXX")
  cp -p "$target" "$backup/LevelBrowser.dll"
  cmp -s "$target" "$backup/LevelBrowser.dll" || die '备份校验失败。'
  print -r -- "已备份到 $backup"
else
  [[ ! -e "$target" ]] || die '安装期间检测到新的 DLL。'
fi
mv -f "$work/new" "$target"
print '安装完成。请从 Steam 启动游戏，进入故事模式的厨房速选。'
