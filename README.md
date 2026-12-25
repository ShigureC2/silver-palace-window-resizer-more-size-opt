# silver-palace-window-resizer

A community window resizer for Silver Palace (白银之城窗口大小修改器)。

自动识别 `SilverPalace` 标题、`UnrealWindow` 类名的游戏窗口，一键把客户区切换到目标分辨率。

## 功能

- 自动查找游戏窗口句柄，实时显示句柄、标题/类名和当前客户区尺寸
- 分辨率：720p–4K 共 16 款主流预设，按 16:9、16:10、21:9、4:3 分组；每项独立「应用」按钮
- 应用后窗口居中于当前显示器工作区，不置顶；支持「恢复原尺寸」
- 像素级校验：调整后重新读取客户区，只有实测宽高都等于所选分辨率才显示成功；被系统或游戏限制时尝试回滚到操作前的尺寸，并说明实际只达到多少
- WPF 界面：深色紫蓝青风格，启动居中，按住 Alt + 左键可在任意位置拖动窗口
- C++ Win32 动态库负责窗口枚举、句柄获取与分辨率调整；WPF 通过 P/Invoke 调用

## 目录结构

```
native/                     C++ 窗口模块（MinGW 编译）
  SilverPalaceWindow.h/.cpp
  build.bat
src/SilverPalaceTool/       WPF 应用（.NET 8）
Assets/ico/                 logo 资源
build-all.bat               构建 C++ 模块 + WPF 应用
publish.bat                 发布自包含单文件 exe 到 publish/
```

## 构建

需要 MinGW-w64（`g++` 可在 `PATH` 中找到；也可用环境变量 `MINGW_BIN` 指定其 `bin` 目录）与 .NET SDK 8.0+。

`native\build.bat` 会依次检查 `MINGW_BIN`、`PATH` 和常见安装目录。若使用 Visual Studio 的 Developer Command Prompt，请先确保 `g++` 在 `PATH` 中，或先执行 `set MINGW_BIN=你的\mingw64\bin`。

```
build-all.bat     # 普通构建，输出 bin/Release/net8.0-windows/
publish.bat       # 自包含单文件发布，输出 publish/SilverPalaceTool.exe
```

publish.bat 生成的是约 69 MB 的单文件 exe，内含 .NET 8 运行时、logo 和 C++ 模块，无需在目标机器安装 .NET。

## 使用

1. 启动游戏，进入窗口化或无边框窗口模式（独占全屏无法调整）
3. 以管理员权限运行 SilverPalaceTool.exe，确认状态显示「已连接窗口」（若弹出Microsoft Defender SmartScreen的提示，选择more info后点击“run anyway”即可）
4. 点击目标分辨率右侧的「应用」；如要还原，点「恢复原尺寸」

### 内置预设

| 画面比例 | 分辨率（客户区像素） |
| --- | --- |
| 16:9 | 1280×720、1366×768、1600×900、1920×1080、2560×1440、3840×2160 |
| 16:10 | 1280×800、1440×900、1680×1050、1920×1200、2560×1600 |
| 21:9 | 2560×1080、3440×1440、3840×1600 |
| 4:3 | 1280×960、1600×1200 |

所有尺寸都是**游戏客户区**（不含标题栏和边框）的像素值，并不代表画质设置。预设只改变窗口大小，不会修改游戏配置文件、渲染分辨率或画质档位。

预设尺寸可以大于当前桌面工作区（例如在 1440p 显示器上选择 4K）：工具会尝试按目标像素继续扩展，此时窗口可能超出屏幕可见范围，可随时点「恢复原尺寸」。如果 Windows 或游戏仍拒绝调整，工具不会把未生效的请求标为成功，而是尽量还原到本次操作前的尺寸，并在状态栏说明实际只达到多大。

## 实现要点

- `native/SilverPalaceWindow.cpp`：EnumWindows 按标题/类名匹配窗口；AdjustWindowRectExForDpi + 客户区二次校准；标准窗口被最大跟踪尺寸截断时，短暂切换为 `WS_POPUP` 调整外框，再恢复原样式并按实际客户区复核；失败则回滚；SWP_NOZORDER 保持原有 Z 顺序
- WPF 端把 C++ DLL 作为嵌入资源，运行时用 DllImportResolver 动态提取加载，解决单文件发布下原生库冲突问题

## License

MIT

版本变化见 [CHANGELOG.md](CHANGELOG.md)。
