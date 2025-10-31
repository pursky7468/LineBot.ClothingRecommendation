\# 技術決策記錄 (ADR - Architecture Decision Records)



\## ADR-001: 採用 Clean Architecture

\- \*\*日期\*\*: 2025-01-01

\- \*\*狀態\*\*: 已採納

\- \*\*理由\*\*: 業務邏輯獨立、可測試性高、未來可擴展

\- \*\*影響\*\*: 需要更多檔案和介面，但長期維護成本低



\## ADR-002: 使用 Entity Framework Core

\- \*\*日期\*\*: 2025-01-01

\- \*\*狀態\*\*: 計劃中

\- \*\*理由\*\*: 團隊熟悉、支援 Migration、與 .NET 整合好



\## ADR-003: Temperature 使用 int（整數）而非 decimal

\- \*\*日期\*\*: 2025-01-01

\- \*\*狀態\*\*: 已採納

\- \*\*理由\*\*: 溫度推薦不需要小數精度，整數足夠且更簡單

\- \*\*替代方案\*\*: decimal（被否決，過於複雜）



\## ADR-004: 使用 GitHub Actions 而非其他 CI

\- \*\*日期\*\*: 2025-01-01

\- \*\*狀態\*\*: 已採納

\- \*\*理由\*\*: 與 GitHub 整合、免費額度充足、設定簡單

\- \*\*替代方案\*\*: Jenkins（過於複雜）、GitLab CI（不用 GitLab）



---



\## 測試策略決策



\### 測試覆蓋率目標

\- Domain Layer: 100%（強制）

\- Application Layer: 80%+

\- Infrastructure Layer: 60%+（有外部依賴）



\### 測試工具選擇

\- xUnit: .NET 標準

\- FluentAssertions: 可讀性高

\- Fine Code Coverage: 即時回饋



---



\## 命名規範決策



\### 檔案命名

\- 英文（避免跨平台編碼問題）

\- PascalCase（符合 C# 慣例）



\### Commit Message 格式

```

<type>: <description>



type:

\- feat: 新功能

\- fix: 修正

\- docs: 文檔

\- test: 測試

\- refactor: 重構

```

