# 历史剪贴板项目 - 工作指引

## 项目概述
一款 Windows 11 风格的历史剪贴板管理软件，用于记录和管理用户复制的文字和图片内容。

## 文档结构

### 📋 需求文档
- **路径**: [docs/requirements.md](docs/requirements.md)
- **内容**: 项目需求、功能清单、验收标准
- **用途**: 理解项目目标和功能范围

### 🔧 技术规范
- **路径**: [docs/technical-spec.md](docs/technical-spec.md)
- **内容**: 技术栈、项目结构、核心实现
- **用途**: 开发实现的技术指导

### 🎨 设计规范
- **路径**: [docs/design-spec.md](docs/design-spec.md)
- **内容**: 颜色、字体、间距、组件规范
- **用途**: UI 设计和实现的参考

### 📅 开发计划
- **路径**: [docs/development-plan.md](docs/development-plan.md)
- **内容**: 开发阶段、时间线、规范
- **用途**: 项目管理和进度跟踪

### 📝 开发日志
- **路径**: [dev-logs/](dev-logs/)
- **内容**: 每日开发记录、完成事项、待办事项
- **用途**: 跟踪开发进度和问题

---

## 工作流程

### 1. 开发前
- 阅读相关文档，理解需求和技术方案
- 确认当前阶段的任务清单
- 检查开发环境是否就绪

### 2. 开发中
- 按照开发计划执行任务
- 遵循代码规范和设计规范
- 及时记录问题和解决方案

### 3. 开发后
- 更新开发日志，记录完成事项
- 更新待办事项，规划下一步
- 提交代码，更新文档

---

## 开发规范

### 代码规范
- 使用 C# 12 + .NET 8.0 + WPF
- 遵循 MVVM 架构模式
- 命名规范：PascalCase（类、方法）、camelCase（变量）
- 注释使用中文，便于理解
- 每个类文件不超过 300 行

### 提交规范
```
<类型>(<范围>): <描述>

类型: feat, fix, docs, style, refactor, test, chore
范围: 模块或功能名称
描述: 简明扼要的说明
```

### 分支策略
- `main`: 主分支，稳定版本
- `develop`: 开发分支
- `feature/*`: 功能分支
- `hotfix/*`: 紧急修复分支

---

## 当前进度

### 已完成
- [x] 需求分析和整理
- [x] 创建项目文档结构
- [x] 制定开发计划

### 进行中
- [ ] 第一阶段：基础框架搭建

### 待办事项
- [ ] 创建 .NET 8 WPF 项目
- [ ] 配置项目依赖
- [ ] 实现基础窗口和托盘图标

---

## 注意事项

### 开发原则
1. **稳定优先**: 不急于求成，确保每一步都稳定可靠
2. **文档驱动**: 先理解文档，再进行开发
3. **持续记录**: 及时更新开发日志和文档
4. **用户视角**: 始终从用户体验角度考虑问题

### 常见问题
1. **剪贴板监听**: 使用 Win32 API，注意兼容性
2. **毛玻璃效果**: WPF 原生支持，注意性能优化
3. **数据存储**: SQLite 轻量级，适合本地存储
4. **全局快捷键**: 需要注册系统热键，注意冲突处理

### 资源参考
- [WPF 官方文档](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [.NET 8 文档](https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-8)
- [Windows 11 设计指南](https://learn.microsoft.com/en-us/windows/apps/design/)
- [Segoe Fluent Icons](https://learn.microsoft.com/en-us/windows/apps/design/style/segoe-fluent-icons-font)

---

## 联系方式
如有问题，请在开发日志中记录，或直接沟通确认。
