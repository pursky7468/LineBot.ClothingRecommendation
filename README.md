# 👔 LINE Bot 穿搭推薦系統

智慧型穿搭推薦 LINE Bot，根據即時天氣和個人衣櫃提供穿搭建議。

[![.NET](https://img.shields.io/badge/.NET-8.0-blue)](https://dotnet.microsoft.com/)
[![Tests](https://img.shields.io/badge/tests-132%20passing-brightgreen)](https://github.com/pursky7468/LineBot.ClothingRecommendation)
[![Coverage](https://img.shields.io/badge/Coverage-100%25-brightgreen)](https://github.com/pursky7468/LineBot.ClothingRecommendation/actions)
[![License](https://img.shields.io/badge/license-MIT-green)](LICENSE)

---

## ✨ 功能特色

### 🤖 LINE Bot 互動
- ✅ 使用者註冊與管理
- ✅ 穿搭推薦（根據天氣與場合）
- ✅ 個人衣櫃管理
- ✅ 即時天氣整合（OpenWeatherMap API）

### 🏗️ 技術架構
- ✅ **Clean Architecture** - 4 層架構（Domain, Application, Infrastructure, Presentation）
- ✅ **Domain-Driven Design (DDD)** - Entities, Value Objects, Domain Services
- ✅ **CQRS Pattern** - MediatR 實作
- ✅ **Repository Pattern** - EF Core + Unit of Work
- ✅ **Test-Driven Development** - 132 單元測試（100% Domain 覆蓋率）

### 🧪 測試覆蓋率
| Layer | Tests | Coverage |
|-------|-------|----------|
| Domain | 127 | 100% ✅ |
| Application | 5 | 80%+ ✅ |
| **Total** | **132** | **高覆蓋率** |

---

## 🚀 快速開始（3 分鐘部署）

### 前置需求

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) 或更新版本
- [ngrok](https://ngrok.com/) - 用於本機測試
- [LINE Developers](https://developers.line.biz/) 帳號
- [OpenWeatherMap](https://openweathermap.org/) API Key（可選）

### 自動化部署（推薦）

```powershell
# 1. Clone 專案
git clone https://github.com/pursky7468/LineBot.ClothingRecommendation.git
cd LineBot.ClothingRecommendation

# 2. 驗證環境
.\scripts\verify-environment.ps1

# 3. 設定 API 憑證（互動式精靈）
.\scripts\setup-secrets.ps1

# 4. 啟動應用程式
.\scripts\start-app.ps1
```

---

## 📚 完整文檔

| 文檔 | 說明 | 連結 |
|------|------|------|
| 🚀 **部署指南** | 完整的部署步驟與設定說明 | [DEPLOYMENT-GUIDE.md](DEPLOYMENT-GUIDE.md) |
| ✅ **驗證清單** | 逐步驗證清單（可打印） | [VERIFICATION-CHECKLIST.md](VERIFICATION-CHECKLIST.md) |
| 🛠️ **腳本說明** | 自動化腳本使用指南 | [scripts/README.md](scripts/README.md) |
| ⚡ **快速啟動** | 5 分鐘快速入門 | [QUICK-START.md](QUICK-START.md) |
| 📖 **進度記錄** | 專案開發進度 | [PROGRESS.md](PROGRESS.md) |
| 🎯 **技術決策** | ADR 技術決策記錄 | [DECISIONS.md](DECISIONS.md) |

---

## 🎯 使用範例

### LINE Bot 指令

| 指令 | 功能 | 範例回應 |
|------|------|---------|
| `註冊` / `開始` / `hello` | 使用者註冊 | 歡迎訊息 |
| `推薦` / `穿搭` / `今天穿什麼` | 取得穿搭建議 | 上衣、下著、溫度資訊 |
| `新增衣物` | 新增衣物到衣櫃 | 衣物新增成功 |

---

## 📊 開發進度

| Sprint | 內容 | 狀態 | 測試 |
|--------|------|------|------|
| Sprint 1 | Domain Layer | ✅ 100% | 127 tests |
| Sprint 2 | Application Layer | ✅ 100% | 5 tests |
| Sprint 3 | Infrastructure Layer | ✅ 100% | - |
| Sprint 4 | Presentation Layer | ✅ 100% | - |
| Sprint 5 | Core Features | ✅ 100% | - |

**詳細進度**: [PROGRESS.md](PROGRESS.md)

---

## 🛠️ 技術棧

### Backend
- **.NET 8.0** / **.NET 9.0**
- **ASP.NET Core** - Web API
- **Entity Framework Core 8.0** - ORM
- **MediatR 13.1.0** - CQRS Pattern
- **FluentValidation 12.1.0** - 驗證

### LINE Bot SDK
- **LineBotSDK 2.18.40** (isRock.LineBot)

### External Services
- **OpenWeatherMap API** - 即時天氣資料

### Testing
- **xUnit** - 測試框架
- **FluentAssertions** - 斷言庫
- **Moq** - Mock 框架

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

<div align="center">

**⭐ 如果這個專案對您有幫助，請給個 Star！⭐**

Made with ❤️ using Clean Architecture & DDD

🤖 Generated with [Claude Code](https://claude.com/claude-code)

</div>