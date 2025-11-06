# LINE Bot 專案快速啟動

> 給 LLM 的精簡啟動文件 - 讓對話快速進入狀態

---

## 📊 當前狀態（一句話總結）

**Sprint 1 (100%) ✅ COMPLETED** - Domain Layer 完成，準備進入 Sprint 2 - Application Layer

---

## 🎯 下一步目標

**Sprint 2: Application Layer** - 實作 Use Cases 與 Application Services

---

## 🏗️ 已完成項目（簡要）

| 項目 | 類型 | 測試 | 狀態 |
|------|------|------|------|
| Temperature | Value Object | 5 | ✅ |
| TemperatureRange | Value Object | 17 | ✅ |
| Color | Value Object | 整合 | ✅ |
| Weather | Value Object | 整合 | ✅ |
| ClothingItem | Entity | 13 | ✅ |
| User | Entity | 13 | ✅ |
| Outfit | Entity | 整合 | ✅ |
| OutfitCoordinator | Domain Service | 11 | ✅ |

**總測試數**: 61 | **覆蓋率**: 100% | **代碼比**: 1.8:1

---

## 📋 Sprint 1 完成項目（全部完成 ✅）

- [x] **OutfitCoordinator** Domain Service ✅
- [x] **Weather** Value Object ✅
- [x] **Occasion** Enum ✅
- [x] **Color** Value Object ✅
- [x] **Outfit** Entity ✅

## 📋 Sprint 2 待完成項目

- [ ] Application Layer Interfaces (IRepository, IUnitOfWork)
- [ ] Use Case Handlers (GetRecommendationHandler)
- [ ] DTOs (RecommendationDto)
- [ ] MediatR Pipeline Behaviors

---

## 💡 最近學習重點（Top 3）

### 1️⃣ Aggregate Root 概念
- User 和 ClothingItem 是獨立聚合（單向關聯）
- 效能、並發、擴展性考量

### 2️⃣ Domain Service 設計
- Domain Service: 領域邏輯（業務規則）
- Application Service: 編排流程（協調）
- OutfitCoordinator 屬於 Domain Service

### 3️⃣ 批判性思考
- 質疑業務規則來源
- 理解「為什麼」，不只是「做什麼」
- 合理推測 + 標記 TODO

---

## 📂 詳細資訊（按需閱讀）

當您需要更多細節時，請閱讀：

| 需求 | 檔案 | 說明 |
|------|------|------|
| **當前 Sprint 詳情** | `PROGRESS.md` | 本 Sprint 完整記錄 |
| **完整歷史** | `PROGRESS-HISTORY.md` | 所有 Sprint 詳細記錄 |
| **品質標準** | `CHECKLIST.md` | 開發檢查清單 |
| **設計決策索引** | `DECISIONS.md` | 關鍵決策摘要 |
| **設計決策詳情** | `DECISIONS-DETAILED.md` | 完整決策討論 |
| **架構設計** | `LINEBOT-Architecture-Handover.md` | 系統架構文件 |

---

## 🔧 技術棧

- **語言**: C# / .NET 8.0
- **架構**: Clean Architecture + DDD
- **測試**: TDD (xUnit + FluentAssertions)
- **CI/CD**: GitHub Actions
- **版本控制**: Git + GitHub

---

## 📍 專案位置

- **本地**: `C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation`
- **文檔**: `C:\GitSource\linebot-clothing-recommendation`
- **GitHub**: https://github.com/pursky7468/LineBot.ClothingRecommendation

---

## 🏃 快速恢復
```bash
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation
git pull
dotnet test
```

---

## ⚠️ 開發原則（必須遵守）

### TDD 流程
🔴 紅燈 → 🟢 綠燈 → 🔵 重構

### 測試策略
- Domain Layer: **100%** 覆蓋率（強制）
- 使用 **ErrorCode** 驗證例外
- 包含**邊界值測試**
- 包含 **Null 防禦測試**

### 設計原則
- 封裝: `private set`
- 工廠方法: `private constructor` + `static Create`
- UTC 時間: `DateTime.UtcNow`
- 業務規則: 不明確時標記 `TODO`

---

## 🎓 Sprint 1 學習總結

### 完成的核心技能
✅ Value Object 設計與實作
✅ Entity 設計（含 Aggregate Root）
✅ Domain Service 實作
✅ 完整的 TDD 測試覆蓋
✅ 業務規則封裝

### 下一步學習重點
📚 Application Layer 架構
📚 CQRS 模式（Command/Query 分離）
📚 MediatR 使用
📚 DTO 設計與轉換

---

## 🚀 啟動檢查清單

開始新對話時，請 Claude：

- [ ] 讀取 `QUICK-START.md`（這個檔案）
- [ ] 理解當前進度（85%）
- [ ] 理解下一步目標（OutfitCoordinator）
- [ ] 確認理解程度（自評 1-10 分）
- [ ] 如果 < 8 分，先提問澄清

---

## 💬 給 Claude 的啟動訊息範本
```
你好！我正在開發 LINE Bot 衣物推薦系統。

請先閱讀：
C:\GitSource\linebot-clothing-recommendation\QUICK-START.md

當前狀態：Sprint 1 (85%)
這次目標：OutfitCoordinator Domain Service

請：
1. 確認您的理解程度（1-10 分）
2. 如果 < 8 分，提問澄清
3. 用 TDD 引導我實作（不要直接給答案）

開始吧！
```

---

## 🎯 Sprint 2 預告

**Application Layer 實作**

- 學習目標: Use Case 設計、CQRS 模式、MediatR 使用
- 預計時間: 2-3 小時
- 前置作業: Sprint 1 已完成 ✅

---

**最後更新**: 2025-11-06
**版本**: 2.0.0 (Sprint 1 Completed)
**文件管理**: 分層儲存（不刪除任何資訊）