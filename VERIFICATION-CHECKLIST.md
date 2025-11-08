# ✅ LINE Bot 部署驗證清單

> 建議您依序完成以下檢查項目，並在完成後打勾 ✓

## 🔧 階段 1: 環境準備

### 1-1. 開發環境
- [ ] .NET 8.0 SDK 已安裝 (`dotnet --version`)
- [ ] 專案可成功編譯 (`dotnet build`)
- [ ] 所有測試通過 (`dotnet test` → 132 tests passed)

### 1-2. 工具安裝
- [ ] ngrok 已下載並設定 (https://ngrok.com/)
- [ ] ngrok authtoken 已設定

---

## 🔑 階段 2: API 憑證申請

### 2-1. LINE Developers
- [ ] 已註冊 LINE Developers 帳號
- [ ] 已建立 Provider
- [ ] 已建立 Messaging API Channel
- [ ] 已取得 **Channel Access Token**: `____________________`
- [ ] 已取得 **Channel Secret**: `____________________`
- [ ] 已關閉 Auto-reply messages
- [ ] 已關閉 Greeting messages
- [ ] 已啟用 Use webhook

### 2-2. OpenWeatherMap
- [ ] 已註冊 OpenWeatherMap 帳號
- [ ] 已取得 **API Key**: `____________________`
- [ ] 已驗證 API Key 可正常呼叫
  - 測試 URL: `https://api.openweathermap.org/data/2.5/weather?q=Taipei&appid=YOUR_KEY&units=metric`
  - ⚠️ 新 API Key 需等待 10-15 分鐘

---

## ⚙️ 階段 3: 應用程式設定

### 3-1. 設定檔填寫

**選項 A: 使用 User Secrets（推薦）**
```bash
cd src/Presentation
dotnet user-secrets init
dotnet user-secrets set "LineBot:ChannelAccessToken" "YOUR_TOKEN"
dotnet user-secrets set "LineBot:ChannelSecret" "YOUR_SECRET"
dotnet user-secrets set "OpenWeatherMap:ApiKey" "YOUR_KEY"
```

**選項 B: 直接修改 appsettings.json**
- [ ] 已填入 LINE ChannelAccessToken
- [ ] 已填入 LINE ChannelSecret
- [ ] 已填入 OpenWeatherMap ApiKey
- [ ] ⚠️ 確認不會提交到 Git

### 3-2. 編譯與測試
- [ ] 清理專案: `dotnet clean`
- [ ] 還原套件: `dotnet restore`
- [ ] 編譯成功: `dotnet build` (0 errors)
- [ ] 測試通過: `dotnet test` (132 passed)

---

## 🚀 階段 4: 啟動服務

### 4-1. 啟動應用程式
- [ ] 執行: `dotnet run --project src/Presentation/Presentation.csproj`
- [ ] 應用程式監聽在: `http://localhost:5000`
- [ ] Health Check 正常: `http://localhost:5000/api/webhook/health`
  - 預期回應: `{"status":"healthy","timestamp":"..."}`
- [ ] Swagger UI 可訪問: `https://localhost:7XXX/swagger`

### 4-2. 啟動 ngrok
- [ ] 另開終端機執行: `ngrok http 5000`
- [ ] 複製 HTTPS URL: `https://__________.ngrok-free.app`

### 4-3. 設定 LINE Webhook
- [ ] 進入 LINE Developers Console
- [ ] 設定 Webhook URL: `https://__________.ngrok-free.app/api/webhook`
- [ ] 點擊 "Update"
- [ ] 點擊 "Verify" → 顯示 "Success"

---

## 🤖 階段 5: 功能驗證

### 5-1. 加入 Bot 好友
- [ ] 使用 LINE 手機 App
- [ ] 掃描 QR Code 或搜尋 Bot ID
- [ ] 成功加入好友

### 5-2. 基本功能測試

#### Test 1: 預設回覆
- [ ] 傳送: `hi`
- [ ] 預期回應:
  ```
  您好！我是穿搭推薦助手 👔

  請使用以下指令：
  • 輸入「註冊」開始使用
  • 輸入「推薦」取得穿搭建議
  • 輸入「新增衣物」管理衣櫃
  ```

#### Test 2: 使用者註冊
- [ ] 傳送: `註冊`
- [ ] 預期回應（第一次）:
  ```
  👋 歡迎使用穿搭推薦助手！

  您已成功註冊
  請使用以下指令：
  • 輸入「推薦」取得穿搭建議
  • 輸入「新增衣物」管理衣櫃
  ```
- [ ] 預期回應（第二次）: `歡迎回來！您已經註冊過了 😊`

#### Test 3: 穿搭推薦
- [ ] 傳送: `推薦`
- [ ] 預期回應:
  ```
  今天建議穿搭：
  👕 上衣：[衣物名稱]
  👖 下著：[衣物名稱]
  🌡️ 目前溫度：XX°C
  📍 場合：Casual
  ```
- [ ] 溫度應為 Taipei 的實際溫度（如 API Key 正確）

#### Test 4: 新增衣物
- [ ] 傳送: `新增衣物`
- [ ] 預期回應:
  ```
  ✅ 衣物已新增：白色T恤
  類別：Top
  適合溫度：20°C - 35°C
  ```

---

## 📊 階段 6: Log 驗證

### 6-1. 應用程式 Log 檢查
在應用程式終端機查看 Log，確認以下訊息：

- [ ] 使用者註冊時:
  ```
  [Information] Received message from U1234567...: 註冊
  [Information] Replied to U1234567...
  ```

- [ ] 穿搭推薦時:
  ```
  [Information] Fetching weather for location: Taipei
  [Information] Weather fetched successfully: XX°C
  ```

- [ ] 新增衣物時:
  ```
  [Information] Received message from U1234567...: 新增衣物
  ```

### 6-2. ngrok Log 檢查
在 ngrok 終端機確認有收到請求：

- [ ] 每次傳送訊息都有 POST 請求
  ```
  POST /api/webhook   200 OK
  ```

---

## 🔒 階段 7: 安全性檢查

- [ ] appsettings.json 未包含真實憑證（如使用 User Secrets）
- [ ] .gitignore 包含敏感檔案
  - `appsettings.json`
  - `appsettings.*.json`
  - `*.user`
  - `secrets.json`
- [ ] 未將憑證提交到 Git
  ```bash
  git status  # 確認 appsettings.json 顯示為 ignored
  ```

---

## 🐛 故障排除檢查

如果功能異常，依序檢查：

### Bot 沒有回應
- [ ] 應用程式正在運行
- [ ] ngrok 正在運行
- [ ] Webhook URL 正確（包含 `/api/webhook`）
- [ ] Webhook 驗證成功
- [ ] Auto-reply 已關閉
- [ ] ChannelAccessToken 正確

### 溫度顯示固定 25°C
- [ ] OpenWeatherMap API Key 正確
- [ ] API Key 已啟用（等待 10-15 分鐘）
- [ ] 查看 Log 是否有 API 錯誤訊息

### 編譯錯誤
- [ ] 執行 `dotnet clean`
- [ ] 執行 `dotnet restore`
- [ ] 執行 `dotnet build`
- [ ] 檢查 NuGet 套件版本

---

## ✅ 完成確認

當您完成所有上述檢查項目後，恭喜您！🎉

您的 LINE Bot 穿搭推薦系統已成功部署並可正常運作！

### 下一步建議

1. **測試更多場景**
   - 連續測試多次確認穩定性
   - 測試錯誤輸入處理
   - 多個使用者同時測試

2. **資料庫遷移**
   - 從 InMemory Database 改為 SQL Server（生產環境）
   - 設定 ConnectionString
   - 執行 Migration: `dotnet ef database update`

3. **部署到正式環境**
   - Azure App Service
   - Docker Container
   - 其他雲端平台

4. **功能強化**
   - 自然語言解析（解析衣物資訊）
   - Flex Message 豐富訊息格式
   - Rich Menu 選單

---

**驗證完成日期**: _______________
**驗證人員**: _______________
**備註**: _______________________________________________

---

**文件版本**: 1.0
**最後更新**: 2025-11-08
