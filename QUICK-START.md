# LINE Bot 專案快速啟動

> 給 LLM 的精簡啟動文件 - 讓對話快速進入狀態

---

## 📊 當前狀態（一句話總結）

**Sprint 1 (85%)** - 已完成 User Entity，下一步實作 OutfitCoordinator Domain Service

---

## 🎯 這次目標

實作 **OutfitCoordinator Domain Service**（核心穿搭推薦邏輯）

---

## 🏗️ 已完成項目（簡要）

| 項目 | 類型 | 測試 | 狀態 |
|------|------|------|------|
| Temperature | Value Object | 5 | ✅ |
| TemperatureRange | Value Object | 17 | ✅ |
| ClothingItem | Entity | 12 | ✅ |
| User | Entity | 13 | ✅ |

**總測試數**: 47 | **覆蓋率**: 100% | **代碼比**: 2.3:1

---

## 📋 待完成項目

- [ ] **OutfitCoordinator** Domain Service
- [ ] Weather Value Object（如需要）
- [ ] Occasion Enum（如需要）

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

## 🎓 與 Claude 的互動方式

✅ **好的互動**（引導式）:
```
Claude: "看第一個測試，它期望什麼？"
您: [思考並回答]
Claude: "對！那請實作..."
您: [動手寫]
```

❌ **不好的互動**（直接給答案）:
```
Claude: [貼上完整程式碼]
您: [複製貼上]
→ 沒有學習效果
```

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

## 🎯 下次課程預告

**OutfitCoordinator Domain Service**

- 學習目標: Domain Service 實作、複雜業務規則封裝
- 預計時間: 1 小時
- 前置作業: 無（已完成 User Entity）

---

**最後更新**: 2025-11-03  
**版本**: 1.0.0  
**文件管理**: 分層儲存（不刪除任何資訊）