# 🤖 LineBot 衣物推薦系統

[![.NET CI](https://github.com/pursky7468/LineBot.ClothingRecommendation/actions/workflows/dotnet.yml/badge.svg)](https://github.com/pursky7468/LineBot.ClothingRecommendation/actions/workflows/dotnet.yml)
[![Coverage](https://img.shields.io/badge/Coverage-100%25-brightgreen)](https://github.com/pursky7468/LineBot.ClothingRecommendation/actions)

基於 Clean Architecture 與 Domain-Driven Design 的 LINE Bot 衣物推薦系統。

---

## ✨ 功能特色

- ✅ **Temperature Value Object**（100% 測試覆蓋率）
- ✅ **TDD 開發流程**（測試先行）
- ✅ **自動化 CI/CD**（GitHub Actions）
- ✅ **完整的測試套件**（xUnit + FluentAssertions）
- 🚧 **進行中**：更多 Domain 實體與業務邏輯

---

## 🏗️ 架構設計

採用 Clean Architecture 四層架構：
```
📦 LineBot.ClothingRecommendation
│
├── 📁 Domain (領域層)
│   ├── Entities/          # 實體
│   ├── ValueObjects/      # 值物件
│   │   └── Temperature.cs ✅
│   ├── DomainServices/    # 領域服務
│   └── Common/            # 基礎類別
│
├── 📁 Application (應用層)
│   ├── UseCases/          # 使用案例
│   ├── DTOs/              # 資料傳輸物件
│   └── Interfaces/        # 介面定義
│
├── 📁 Infrastructure (基礎設施層)
│   ├── Persistence/       # 資料持久化
│   └── ExternalServices/  # 外部服務
│
└── 📁 WebApi (呈現層)
    └── Controllers/       # API 控制器
```

---

## 🛠️ 技術棧

- **語言**: C# 12
- **框架**: .NET 8.0
- **測試**: xUnit + FluentAssertions
- **CI/CD**: GitHub Actions
- **架構**: Clean Architecture + DDD

---

## 🚀 快速開始

### 前置需求

- .NET 8.0 SDK
- Visual Studio 2022 或 Rider

### 執行測試
```bash
dotnet test
```

### 查看測試覆蓋率
```bash
dotnet test --collect:"XPlat Code Coverage"
```

---

## 📊 開發進度

### Sprint 1: 基礎架構與領域層 ✅

- [x] 建立專案結構
- [x] 實作 Temperature Value Object
- [x] 撰寫完整測試（100% 覆蓋率）
- [x] 設定 CI/CD Pipeline

### Sprint 2: 領域模型擴展 🚧

- [ ] 實作 TemperatureRange Value Object
- [ ] 實作 Color Value Object
- [ ] 實作 ClothingItem Entity
- [ ] 實作 User Entity

### Sprint 3: 應用層與業務邏輯 📋

- [ ] 實作 Use Cases
- [ ] 實作 Repository Interfaces
- [ ] 實作 Domain Services

---

## 📈 測試覆蓋率

當前覆蓋率：**100%** (Temperature Value Object)

查看詳細報告：[GitHub Actions](https://github.com/pursky7468/LineBot.ClothingRecommendation/actions)

---

## 👤 作者

**pursky7468**

---

## 📝 授權

本專案採用 MIT 授權。

---

## 🙏 致謝

- Clean Architecture 設計模式
- Domain-Driven Design 實踐
- TDD 開發方法論