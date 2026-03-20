# DaLang.ReportDesigner

#### 1. 项目介绍
基于 .NET 的实验室信息管理系统（LIMS）报告生成解决方案，支持 WPF 和 Avalonia 跨平台桌面应用，具备报告模板设计、报告生成、存储管理等功能。

### 2. 项目架构
```
DaLang.Lims/dalang.reportdesigner/
├── DaLang.Report.Entity          # 实体模型与数据传输对象
├── DaLang.Report.IService        # 服务接口定义
├── DaLang.Report.Service         # 服务实现
├── DaLang.Report.Utils           # 工具类库
├── DaLang.ViewModel.Shared       # 共享 ViewModel（公共逻辑）
├── DaLang.ReportCreate.Wpf       # WPF 客户端应用
├── DaLang.ReportCreate.Avalonia  # Avalonia 跨平台客户端
└── DaLang.ReportDesigner         # 报告设计器客户端
```

### 3.注意事项
**报告生成器依赖oss，运行前请先配置ossconfig.json，支持minio及各大厂商oss**
