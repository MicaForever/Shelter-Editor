# Shelter Editor

Sheltered 1 的存档编辑器，WinUI 3 重写版。界面采用瑞士国际风格：左对齐栅格、无圆角、无阴影，只用黑/白与红黄两色作强调。

读取 `savedata_0n.dat`（整份文件按 17 字节密钥异或），解密后以 XML 编辑，保存时重新异或写回，字节格式与游戏原始存档一致。

## 功能

| 页面 | 说明 |
|---|---|
| 信息与保存 | 使用说明、存档位置、打开/保存 |
| 存档信息 | 版本、家庭名称、生存天数、四类难度、水/食物/氧气/辐射等世界参数 |
| 物品编辑 | 293 个物品槽位，支持按名称/编号/说明搜索，直接改数量 |
| 设施 | 初始设施与玩家建造的设施，可改启用状态、完好度、升级等级 |
| 角色编辑 | 家庭成员的名、姓、健康、情绪、属性、疾病，外观颜色分量 |
| 存档树 | 完整 XML 结构，懒加载，任意节点属性与文本可编辑 |

保存时会覆盖原文件，并在同目录自动生成 `*.bak-时间戳` 备份；也可「另存为」。

## 技术栈

- **UI**：WinUI 3（Windows App SDK 2.7.0）
- **运行时**：.NET 10（`net10.0-windows10.0.19041.0`）
- **字体**：HarmonyOS Sans SC（随包附带，无需安装）
- **部署**：非打包、WinAppSDK 自包含，双击即可运行

## 构建

需要 .NET SDK 10 与 Windows 10 1809 以上：

```bash
dotnet build ShelteredSE.WinUI.csproj -c Release
```

产物在 `bin/Release/net10.0-windows10.0.19041.0/win-x64/`，整个目录即可运行。

> 注意：请用 `dotnet build`，不要用 `dotnet publish`。当前 WinAppSDK 自包含配置下 publish 产物会在启动时抛 `STATUS_STOWED_EXCEPTION`。

## 命令行

```bash
ShelteredSE_WinUI.exe "D:\...\savedata_01.dat"          # 直接打开存档
ShelteredSE_WinUI.exe "存档.dat" --page facility         # 打开并跳到设施页
```

可用的 page 值：`info` / `saveinfo` / `inventory` / `facility` / `character` / `tree`

## 目录结构

```
Core/          存档加解密、XML 会话、物品表、字段模型
Controls/      动态字段编辑器
Pages/         六个页面
Assets/Fonts/  HarmonyOS Sans SC
```

## 注意事项

- 只支持 Sheltered 1，不支持 Sheltered 2。
- 改档有风险，请先手动备份原存档。
- 字符颜色、疾病、升级等级等字段与游戏内表现并非一一对应，修改后建议进游戏确认。
- 存档树的节点名是游戏内部字段名，仅做显示翻译，读写始终依据原始 XML 节点引用。

## 字体授权

`Assets/Fonts/` 下的 HarmonyOS Sans SC 版权归华为所有，按其自带许可使用，详见同目录 `LICENSE.txt`。

## 免责声明

本工具与 Ground Shatter / Team17 无关，仅供单人游戏存档修改使用。

## 致谢与许可

本项目的存档读写逻辑与编辑思路来自 **ShelteredSE**（作者 **Emre Cebeci**，GPLv3）。原项目是 WinForms 实现，本项目在其基础上重写：

- 界面由 WinForms 迁移到 **WinUI 3**，布局、配色与字体全部重做（瑞士国际风格）
- 新增「设施」页，支持设施启用状态、完好度与升级等级修改
- 文件对话框由 WinRT Picker 改为 Win32 通用对话框，解决非打包应用下静默失败的问题
- 存档树改为懒加载，并补充了常见节点的中文标注
- 所有页面按存档实际结构重新实现，不再是动态创建控件的方式

依据 GPLv3，本项目同样以 **GPLv3** 发布，完整条款见 [LICENSE](LICENSE)。

字体 HarmonyOS Sans SC 版权归华为所有，按其自带许可使用，见 `Assets/Fonts/LICENSE.txt`。
