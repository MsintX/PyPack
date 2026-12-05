> 注意：本README由AI编写，你们开发者叔叔实在是太懒了懒得写README
# PyPack

一个简单的 Windows 桌面工具，用来把 Python 脚本打包成独立的 `.exe` 文件。

PyPack 使用 Windows Forms 编写，并通过调用 PyInstaller 完成实际构建。目标是把常用的打包流程放进一个简单的图形界面里，不必每次都手动输入命令行参数。

## 功能

- 通过文件选择器选择要打包的 Python 源文件（`.py`）
- 通过文件夹选择器指定构建产物的输出位置
- 自动查找本机 Python 环境
- 检查找到的 Python 环境是否能够运行 PyInstaller
- 调用 PyInstaller 执行打包
- 根据构建进程的退出码提示成功或失败

## 运行要求

- Windows
- 可用的 Python 环境
- 在 PyPack 能找到的 Python 环境中安装 PyInstaller

安装 PyInstaller：

```powershell
python -m pip install pyinstaller
```

如果电脑上有多个 Python 环境，请确保 PyInstaller 安装在 PyPack 实际检测到的那个环境中。

## 使用方法

1. 启动 PyPack。
2. 在首页点击「下一步」。
3. 阅读构建类型页面的提示。
4. 选择要打包的 Python 源文件。
5. 选择构建产物的输出文件夹。
6. 点击「开始构建」并确认构建信息。
7. 等待构建结束，根据提示前往输出目录查看产物。

## 当前构建方式

目前 PyPack 使用固定的 PyInstaller 参数：

```powershell
python -m PyInstaller -F -w "脚本路径" --distpath "输出目录" --workpath "输出目录/build" --specpath "输出目录"
```

其中：

- `-F`：生成单文件可执行程序（One File）。
- `-w`：不显示控制台窗口，适合图形界面程序。
- `--distpath`：指定最终产物目录。
- `--workpath`：指定构建过程中的工作目录。
- `--specpath`：指定 Spec 文件目录。

因此，当前版本生成的是 Windows `.exe` 文件，暂不提供单文件/目录模式、控制台模式等参数的自定义选项。

## Python 环境检测

PyPack 会先尝试通过 `where python.exe` 查找 Python，并跳过 WindowsApps 中的执行别名路径；随后还会检查一些常见安装目录。

找到候选解释器后，PyPack 会执行：

```powershell
python -m PyInstaller --version
```

只有能够成功运行 PyInstaller 的解释器才会被采用。

如果 PyPack 提示找不到 Python 或 PyInstaller，请检查 Python 是否已安装，以及 PyInstaller 是否安装在对应环境中。

## 从源码构建

PyPack 使用 VB.NET 和 Windows Forms 开发。

需要：

- Windows
- .NET 9 SDK
- Visual Studio 或其他支持 .NET 9 Windows Forms 项目的开发环境

使用 Visual Studio 打开 `PyPack.vbproj`，还原项目依赖后即可生成项目。

## 技术栈

- Visual Basic .NET
- Windows Forms
- .NET 9
- PyInstaller

## 当前限制

- PyPack 本身是 Windows Forms 应用程序，因此只能在 Windows 上运行。
- 当前构建流程固定生成单文件、无控制台窗口的 `.exe`。
- 目前需要本机已有 Python 环境和 PyInstaller，不会自动安装它们。
- 当前界面只选择单个入口 `.py` 文件；项目中额外的数据文件、资源文件等仍需根据 PyInstaller 的规则处理。

## 许可证

本项目基于 [MIT License](LICENSE) 开源。
