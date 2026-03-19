# 百度网盘桌面客户端

一个基于 Avalonia UI 和 .NET 开发的百度网盘桌面客户端，支持文件浏览、上传下载、目录管理等功能。

![License](https://img.shields.io/badge/license-MIT-blue.svg)
![.NET](https://img.shields.io/badge/.NET-10.0-purple.svg)
![Avalonia](https://img.shields.io/badge/Avalonia-11.0-green.svg)

## 功能特性

### 核心功能
- 📁 **文件管理** - 浏览、创建、重命名、删除网盘文件和目录
- ⬆️ **文件上传** - 支持单个文件和整个目录上传
- ⬇️ **文件下载** - 支持单个文件和整个目录下载
- 🔍 **文件搜索** - 快速搜索网盘中的文件
- 📂 **目录导航** - 面包屑导航，快速切换目录

### 界面特性
- 🎨 **现代化 UI** - 采用 Material Design 设计风格
- 🌙 **深色侧边栏** - 美观的导航界面
- 📊 **存储空间可视化** - 直观显示网盘容量使用情况
- 🔄 **传输列表** - 实时查看上传下载进度
- 📱 **响应式布局** - 适配不同窗口尺寸

### 账号管理
- 🔐 **OAuth2.0 登录** - 安全的百度开放平台授权
- 👤 **账号信息** - 显示用户名、VIP 状态、存储配额
- ⚙️ **目录设置** - 自定义默认下载和上传目录
- 🚪 **退出登录** - 安全退出并清除登录状态

## 技术栈

- **框架**: .NET 10.0
- **UI 框架**: Avalonia UI 11.0
- **MVVM 框架**: CommunityToolkit.Mvvm
- **HTTP 客户端**: HttpClient
- **JSON 序列化**: System.Text.Json

## 项目结构

```
BaiduPanClient/
├── BaiduPanClient.Core/          # 核心库
│   ├── Helpers/                  # 工具类
│   ├── Models/                   # 数据模型
│   └── Services/                 # 业务服务
│       ├── BaiduPanService.cs    # 百度网盘 API 服务
│       ├── DownloadService.cs    # 下载服务
│       ├── UploadService.cs      # 上传服务
│       └── TransferManager.cs    # 传输管理器
├── BaiduPanClient.Desktop/       # 桌面应用程序
│   ├── Assets/                   # 资源文件
│   ├── Styles/                   # 样式定义
│   │   └── AppStyles.axaml       # 全局样式
│   ├── ViewModels/               # 视图模型
│   │   ├── MainWindowViewModel.cs
│   │   ├── FileListViewModel.cs
│   │   ├── TransferViewModel.cs
│   │   └── UserViewModel.cs
│   ├── Views/                    # 视图
│   │   ├── MainWindow.axaml      # 主窗口
│   │   ├── LoginView.axaml       # 登录界面
│   │   ├── FileListView.axaml    # 文件列表
│   │   ├── TransferView.axaml    # 传输列表
│   │   ├── UserView.axaml        # 账号信息
│   │   └── *.axaml               # 对话框
│   └── App.axaml                 # 应用程序入口
└── BaiduPanClient.slnx           # 解决方案文件
```

## 安装说明

### 环境要求
- Windows 10/11、macOS 或 Linux
- .NET 10.0 SDK 或运行时

### 从源码构建

1. 克隆仓库
```bash
git clone https://github.com/yourusername/baidupan-client.git
cd baidupan-client/BaiduPanClient
```

2. 还原依赖并构建
```bash
dotnet restore
dotnet build BaiduPanClient.Desktop/BaiduPanClient.Desktop.csproj -c Release
```

3. 运行应用程序
```bash
dotnet run --project BaiduPanClient.Desktop/BaiduPanClient.Desktop.csproj
```

### 发布可执行文件

```bash
# Windows
dotnet publish BaiduPanClient.Desktop -c Release -r win-x64 --self-contained true

# macOS
dotnet publish BaiduPanClient.Desktop -c Release -r osx-x64 --self-contained true

# Linux
dotnet publish BaiduPanClient.Desktop -c Release -r linux-x64 --self-contained true
```

## 使用指南

### 首次使用

1. **注册百度开放平台应用**
   - 访问 [百度开放平台](https://pan.baidu.com/union)
   - 注册开发者账号并创建应用
   - 获取 App ID、App Key 和 Secret Key

2. **登录客户端**
   - 启动应用程序
   - 在登录页面填写应用配置信息
   - 点击"在浏览器中打开授权页"
   - 完成百度账号授权后，复制重定向 URL 中的 `access_token`
   - 粘贴 Access Token 并点击登录

### 文件管理

- **浏览文件**: 双击文件夹进入，点击面包屑返回上级
- **上传文件**: 点击"上传文件"按钮选择本地文件
- **上传目录**: 点击"上传目录"按钮选择本地目录
- **下载**: 点击文件/文件夹行的下载图标，选择保存位置
- **新建文件夹**: 点击"新建"按钮创建文件夹
- **重命名**: 点击文件/文件夹行的编辑图标
- **删除**: 点击文件/文件夹行的删除图标

### 传输管理

- 点击左侧导航"传输列表"查看上传下载任务
- 实时查看传输进度和速度
- 支持取消正在进行的传输任务
- 传输完成后自动清除记录

### 目录设置

- 点击左侧导航"账号"
- 在"目录设置"卡片中
- 点击"更改"按钮设置默认下载/上传目录
- 点击"打开"按钮快速打开对应目录

## API 限制说明

由于百度网盘开放平台的限制：

- **文件访问限制**: 应用只能访问 `/apps/{appname}/` 目录下的文件
- **存储空间**: 受限于百度账号的网盘容量
- **API 频率**: 遵守百度开放平台的调用频率限制

## 配置说明

配置文件存储在用户目录下：

- **Windows**: `%APPDATA%\BaiduPanClient\settings.json`
- **macOS**: `~/Library/Application Support/BaiduPanClient/settings.json`
- **Linux**: `~/.config/BaiduPanClient/settings.json`

配置项：
```json
{
  "AppId": "your-app-id",
  "AppKey": "your-app-key",
  "SecretKey": "your-secret-key",
  "AppName": "your-app-name",
  "AccessToken": "your-access-token",
  "RefreshToken": "your-refresh-token",
  "TokenExpireTime": "2024-01-01T00:00:00",
  "DefaultDownloadPath": "C:\\Users\\Username\\Documents\\BaiduPanDownloads",
  "DefaultUploadPath": "C:\\Users\\Username\\Documents"
}
```

## 贡献指南

欢迎提交 Issue 和 Pull Request！

1. Fork 本仓库
2. 创建你的特性分支 (`git checkout -b feature/AmazingFeature`)
3. 提交更改 (`git commit -m 'Add some AmazingFeature'`)
4. 推送到分支 (`git push origin feature/AmazingFeature`)
5. 打开 Pull Request

## 许可证

本项目采用 MIT 许可证 - 详情请参阅 [LICENSE](LICENSE) 文件

## 免责声明

本项目为第三方开源客户端，非百度官方产品。使用本项目需遵守百度网盘开放平台的相关协议和条款。开发者不对因使用本软件导致的任何损失负责。

## 致谢

- [Avalonia UI](https://avaloniaui.net/) - 跨平台 UI 框架
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/windows/communitytoolkit/mvvm/) - MVVM 工具包
- [百度网盘开放平台](https://pan.baidu.com/union) - 提供 API 支持

## 联系方式

- 项目主页: https://github.com/yourusername/baidupan-client
- 问题反馈: https://github.com/yourusername/baidupan-client/issues
