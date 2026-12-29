# 厨房速选 · macOS 补丁

适用于 Steam macOS 版《胡闹厨房 2》的社区补丁。感谢阿哲的 [kfyangc/Overcooked2-LevelBrowser](https://github.com/kfyangc/Overcooked2-LevelBrowser) 提供厨房速选、存档对比和关卡浏览功能。本补丁基于 [0.9.0-beta.7 对应源码 d441172](https://github.com/kfyangc/Overcooked2-LevelBrowser/tree/d4411725d38e4e08b34b6748742574b114853cd2)，由社区独立维护。

## 玩起来有什么变化

- **上次位置**　停在关卡上约半秒后，正常退出再打开厨房速选即可回到该关。通过关卡标识定位，关卡被移除后回到默认列表。不会自动开局或替你选择存档。
- **关卡预览**　卡片带不规则纸边、折角和阴影。选中时轻轻放大再回弹，收藏后右上角变成红心。
- **进度筛选**　可选全部、未通关或未满星。预览和详情里的第四颗星优先使用游戏运行时提供的白色星星。
- **结算后继续**　在支持的战役关卡结算并返回选关时，房主可以选下一关。最后一关不循环，直接退出也不会触发。

保留 Steam 启动方式和现有输入设置。游戏关闭后，可以在 `BepInEx/config/oc2.levelbrowser.cfg` 中把 `RememberKitchen` 设为 `false` 来关闭记忆功能。

## 本地构建

需要已经能正常启动的 Steam Mac 版游戏、BepInEx 5、Git、Python 3.9+ 和 .NET SDK。玩自制图还需要 [gua248/Overcooked2-LevelEditor 提供的 OC2DIYLevel](https://github.com/gua248/Overcooked2-LevelEditor) 及关卡集。请按[原项目说明](https://github.com/kfyangc/Overcooked2-LevelBrowser/blob/d4411725d38e4e08b34b6748742574b114853cd2/README_CN.md)停用与厨房速选冲突的「体验优化」插件。

下载并解压本仓库，在仓库根目录打开终端。首次构建时运行以下命令。

```sh
git -c core.autocrlf=false clone --no-checkout https://github.com/kfyangc/Overcooked2-LevelBrowser.git upstream
git -C upstream -c core.autocrlf=false checkout --detach d4411725d38e4e08b34b6748742574b114853cd2
zsh build-macos.zsh upstream/src
```

也可以直接下载[指定版本的 ZIP](https://github.com/kfyangc/Overcooked2-LevelBrowser/archive/d4411725d38e4e08b34b6748742574b114853cd2.zip)，解压后把最后一条命令中的 `upstream/src` 换成对应的 `src` 路径。

默认游戏目录为 `~/Library/Application Support/Steam/steamapps/common/Overcooked! 2`，默认 BepInEx 目录为游戏目录下的 `OC2-Mods/BepInEx`。若位置不同，先在终端设置 `OC2_GAME_DIR` 或 `OC2_BEPINEX` 为实际绝对路径。也可以用 `OC2_CSC` 指向 Roslyn 的 `csc.dll`。

## 安装与还原

1. 完全退出游戏。将原来的 `LevelBrowser.dll` 备份到 `BepInEx/plugins` 之外。
2. 将构建出的 `bin/LevelBrowser.dll` 放到 `BepInEx/plugins`，确保只加载一个版本。
3. 从 Steam 进入游戏，在故事模式中打开厨房速选。选中关卡后正常退出，再次进入厨房速选即可检查位置记忆。
4. 如需还原，退出游戏并换回备份的 DLL。请保留原有配置、收藏和存档。

## 补丁内容与验证范围

根目录的 `.cs` 文件提供新增功能和编译信息，`manifest.json` 记录基于原文件的零起始行号、删除行数和新增内容。`apply.py` 按 `manifest.json` 检查原文件和结果的 SHA-256，写入独立目录。源码不匹配时请核对提交和换行符。构建脚本不会改写游戏安装目录。

本仓库仅提供增量修改和构建工具。上游完整源码、编译好的插件、游戏资源、地图和存档均未随附。上游项目及游戏的权利归各自作者和权利人所有。

在一台 Mac 上实测了自制关卡预览、收藏切换与重启定位。尚未验证跨平台联机或其他游戏版本。
