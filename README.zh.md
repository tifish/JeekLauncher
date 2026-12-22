# JeekLauncher

[English](README.md) | 简体中文

轻量、键盘优先的 **Windows 快速应用启动器**：常驻系统托盘，按下全局热键输入几个字母或中文拼音即可秒速定位并启动应用，越用越顺手。

**下载**：[Windows 一键安装 (install.cmd)](https://cnb.cool/tifish-dev/JeekLauncher/-/releases/download/latest/install.cmd) | [Windows 便携版 (zip)](https://cnb.cool/tifish-dev/JeekLauncher/-/releases/download/latest/JeekLauncher-win-x64.zip)

## 核心特色

### 极速键盘流与中英文智能匹配
- **一键呼出，用完即隐**：默认 `Alt+Space` 呼出搜索框（可自定义热键），方向键 / `Tab` 选择、`Enter` 启动、`Esc` 或失焦自动隐藏，不抢占任务栏。
- **拼音与首字母全覆盖**：同时支持应用名、英文首字母、中文拼音首字母与全拼，支持前缀、子串和子序列匹配（如 `vsc`、`bl`、`wangyi`），无需记完整名称。

### 越用越懂你的快捷词记忆
- **自动学习查询映射**：记住你每次“输入词 → 启动应用”的习惯，绑定后的快捷词始终排在首位，同等匹配下按使用频次排序，空输入直接展示最常用应用。
- **重装不丢习惯**：应用快捷方式临时消失时仍保留映射，重新安装后自动恢复；支持在托盘菜单随时管理快捷词。

### 自动发现与实时监控
- **全来源统一索引**：自动扫描所有用户/当前用户的开始菜单 `.lnk` / `.url` 与 Microsoft Store（MSIX）应用，自动合并重复条目并过滤不可启动杂项。
- **自定义目录实时跟踪**：支持添加绿色软件目录，通过文件系统监控自动增量响应增删和重命名，无需手动重建索引。

### 轻量、原生 AOT 与零负担维护
- **即开即用**：基于 Avalonia + Native AOT 编译，免装 .NET 运行时，安装脚本自动注册当前用户登录任务实现秒速自启（无 HKCU Run 排队延迟，不写卸载注册表）。
- **可漫游配置与自动更新**：可漫游偏好与本机目录/使用次数分离保存，支持便携模式、中英文、亮色/暗色主题、双源测速自动更新与原生 MCP 诊断接口。

## 开发与许可

需要 .NET 10 SDK，运行 `Run.cmd` 启动 Debug 版，需求与机制见 [docs/REQUIREMENTS.md](docs/REQUIREMENTS.md)。

许可证：[Apache-2.0](LICENSE)
