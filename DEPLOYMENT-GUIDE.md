# LINE Bot 穿搭推薦系統 - 部署指南

## 📋 部署前準備清單

### 1. LINE Developers 設定

#### 1.1 建立 LINE Messaging API Channel

1. **註冊 LINE Developers 帳號**
   - 前往 https://developers.line.biz/
   - 使用您的 LINE 帳號登入

2. **建立 Provider**
   - 點擊 "Create a new provider"
   - Provider name: `ClothingRecommendation` (或您喜歡的名稱)

3. **建立 Messaging API Channel**
   - 在 Provider 底下，點擊 "Create a new channel"
   - Channel type: 選擇 "Messaging API"
   - 填寫基本資訊：
     - Channel name: `穿搭推薦助手`
     - Channel description: `智慧穿搭推薦 LINE Bot`
     - Category: `Lifestyle`
     - Subcategory: `Fashion`
   - 上傳 Channel icon（可選）
   - 同意條款，點擊 "Create"

4. **取得 Channel Access Token**
   - 進入剛建立的 Channel
   - 切換到 "Messaging API" 標籤
   - 在 "Channel access token" 區域，點擊 "Issue"
   - **複製 Token** (格式類似: `AbCdEf1234567890...`)
   - ⚠️ **重要**: 這個 Token 只會顯示一次，請妥善保存

5. **取得 Channel Secret**
   - 在 "Basic settings" 標籤
   - 找到 "Channel secret"
   - **複製 Secret** (格式類似: `1234567890abcdef...`)

6. **啟用 Webhook**
   - 回到 "Messaging API" 標籤
   - 找到 "Webhook settings"
   - 將 "Use webhook" 設定為 **Enabled**
   - Webhook URL 稍後設定（需要先部署應用程式）

7. **關閉自動回覆**
   - 在 "Messaging API" 標籤
   - 找到 "Auto-reply messages"
   - 點擊 "Edit" → 設定為 **Disabled**
   - 找到 "Greeting messages"
   - 點擊 "Edit" → 設定為 **Disabled**

---

### 2. OpenWeatherMap API 設定

#### 2.1 申請 OpenWeatherMap API Key

1. **註冊帳號**
   - 前往 https://openweathermap.org/
   - 點擊右上角 "Sign In" → "Create an Account"
   - 填寫註冊資訊

2. **取得 API Key**
   - 登入後，點擊右上角帳號名稱 → "My API keys"
   - 會看到一組預設的 API key
   - **複製 API Key** (格式類似: `a1b2c3d4e5f6g7h8i9j0k1l2m3n4o5p6`)
   - 或點擊 "Generate" 建立新的 API Key

3. **驗證 API Key**
   - 複製以下網址，替換 `YOUR_API_KEY`：
   ```
   https://api.openweathermap.org/data/2.5/weather?q=Taipei&appid=YOUR_API_KEY&units=metric
   ```
   - 貼到瀏覽器，應該會看到 JSON 格式的天氣資料
   - ⚠️ 新申請的 API Key 可能需要等待 10-15 分鐘才能啟用

---

### 3. 本機測試環境設定

#### 3.1 安裝 ngrok（用於本機測試）

1. **下載 ngrok**
   - 前往 https://ngrok.com/
   - 註冊帳號（免費方案即可）
   - 下載適合您作業系統的版本 (Windows: `ngrok.exe`)

2. **設定 ngrok**
   - 登入 ngrok 網站
   - 複製您的 Authtoken (在 Dashboard 可以找到)
   - 執行設定指令：
   ```bash
   ngrok config add-authtoken YOUR_AUTHTOKEN
   ```

3. **啟動 ngrok tunnel**
   - 執行以下指令（假設您的應用程式跑在 port 5000）：
   ```bash
   ngrok http 5000
   ```
   - 會看到類似以下輸出：
   ```
   Forwarding  https://abc123.ngrok-free.app -> http://localhost:5000
   ```
   - **複製 HTTPS 網址** (例如: `https://abc123.ngrok-free.app`)

#### 3.2 設定 LINE Webhook URL

1. 回到 LINE Developers Console
2. 進入您的 Channel → "Messaging API" 標籤
3. 在 "Webhook settings" 區域
4. Webhook URL 填入：
   ```
   https://abc123.ngrok-free.app/api/webhook
   ```
   (替換 `abc123.ngrok-free.app` 為您的 ngrok 網址)
5. 點擊 "Update"
6. 點擊 "Verify" 測試連線（需要確保應用程式正在運行）

---

### 4. 應用程式設定

#### 4.1 修改 appsettings.json

編輯檔案：`src/Presentation/appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": ""
  },
  "LineBot": {
    "ChannelAccessToken": "在此貼上您的 LINE Channel Access Token",
    "ChannelSecret": "在此貼上您的 LINE Channel Secret"
  },
  "OpenWeatherMap": {
    "ApiKey": "在此貼上您的 OpenWeatherMap API Key"
  }
}
```

⚠️ **安全提醒**:
- 絕對不要將 `appsettings.json` 提交到 Git（已在 `.gitignore` 中）
- 生產環境應使用 Azure Key Vault 或環境變數

#### 4.2 使用 User Secrets（推薦開發環境做法）

**替代方案**：使用 .NET User Secrets 管理敏感資訊

```bash
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation\src\Presentation

# 初始化 User Secrets
dotnet user-secrets init

# 設定 LINE Bot 憑證
dotnet user-secrets set "LineBot:ChannelAccessToken" "YOUR_CHANNEL_ACCESS_TOKEN"
dotnet user-secrets set "LineBot:ChannelSecret" "YOUR_CHANNEL_SECRET"

# 設定 OpenWeatherMap API Key
dotnet user-secrets set "OpenWeatherMap:ApiKey" "YOUR_API_KEY"
```

這樣 `appsettings.json` 就不需要填入真實憑證，保持乾淨。

---

### 5. 啟動應用程式

#### 5.1 編譯與運行

```bash
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation

# 1. 編譯專案
dotnet build

# 2. 執行所有測試
dotnet test

# 3. 啟動應用程式
dotnet run --project src/Presentation/Presentation.csproj
```

應該會看到類似以下輸出：
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:7XXX
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
```

#### 5.2 啟動 ngrok（另開終端機）

```bash
ngrok http 5000
```

複製顯示的 HTTPS URL，更新到 LINE Webhook 設定。

---

### 6. 加入 LINE Bot 好友

1. 回到 LINE Developers Console
2. 進入您的 Channel → "Messaging API" 標籤
3. 找到 "Bot basic ID" 或使用 QR Code
4. 使用手機 LINE 掃描 QR Code 加入好友
5. 或搜尋 Bot ID (格式: `@abc1234`)

---

## ✅ 完整驗證清單

### 🔧 環境驗證

- [ ] **1.1** .NET 8.0 SDK 已安裝
  ```bash
  dotnet --version  # 應顯示 8.0.x
  ```

- [ ] **1.2** 專案可成功編譯
  ```bash
  dotnet build  # 應無錯誤
  ```

- [ ] **1.3** 所有測試通過
  ```bash
  dotnet test  # 應顯示 132 tests passed
  ```

### 🔑 憑證驗證

- [ ] **2.1** LINE Channel Access Token 已取得並填入設定
- [ ] **2.2** LINE Channel Secret 已取得並填入設定
- [ ] **2.3** OpenWeatherMap API Key 已取得並填入設定
- [ ] **2.4** OpenWeatherMap API Key 可正常呼叫
  - 測試 URL: `https://api.openweathermap.org/data/2.5/weather?q=Taipei&appid=YOUR_API_KEY&units=metric`
  - 應回傳 JSON 天氣資料

### 🌐 網路連線驗證

- [ ] **3.1** 應用程式成功啟動
  ```bash
  dotnet run --project src/Presentation/Presentation.csproj
  ```
  - 應監聽在 `https://localhost:7XXX` 和 `http://localhost:5000`

- [ ] **3.2** Health Check 端點正常
  - 瀏覽器開啟: `https://localhost:7XXX/api/webhook/health`
  - 應回傳: `{"status":"healthy","timestamp":"..."}`

- [ ] **3.3** Swagger UI 可正常訪問（開發環境）
  - 瀏覽器開啟: `https://localhost:7XXX/swagger`
  - 應顯示 API 文檔

- [ ] **3.4** ngrok tunnel 成功建立
  ```bash
  ngrok http 5000
  ```
  - 應顯示 HTTPS forwarding URL

- [ ] **3.5** LINE Webhook URL 已設定並驗證成功
  - LINE Developers Console → Webhook URL → 點擊 "Verify"
  - 應顯示 "Success"

### 🤖 LINE Bot 功能驗證

- [ ] **4.1** 成功加入 LINE Bot 好友
  - 使用 QR Code 或搜尋 Bot ID

- [ ] **4.2** 測試預設回覆
  - 傳送任意訊息（例如：`hi`）
  - 應收到使用說明訊息

- [ ] **4.3** 測試使用者註冊
  - 傳送：`註冊`
  - 應收到歡迎訊息（新使用者）或「歡迎回來」（既有使用者）

- [ ] **4.4** 測試穿搭推薦
  - 傳送：`推薦`
  - 應收到穿搭建議（含上衣、下著、溫度、場合）

- [ ] **4.5** 測試新增衣物
  - 傳送：`新增衣物`
  - 應收到衣物新增成功訊息

### 📊 資料庫驗證

- [ ] **5.1** 確認使用 InMemory Database（開發環境）
  - 查看 `appsettings.json` → `ConnectionStrings:DefaultConnection` 為空字串
  - 應用程式啟動時應看到 "Using InMemory Database" 相關 Log

- [ ] **5.2** 資料正確儲存（InMemory）
  - 註冊使用者後，再次「註冊」應顯示「歡迎回來」
  - 表示資料有正確儲存（在應用程式運行期間）

### 🌤️ 天氣 API 驗證

- [ ] **6.1** OpenWeatherMap API 正常運作
  - 查看應用程式 Log
  - 執行「推薦」指令時應看到：
    ```
    Fetching weather for location: Taipei
    Weather fetched successfully: XX°C
    ```

- [ ] **6.2** 天氣 API 降級機制測試（可選）
  - 暫時移除 API Key 或填入錯誤的 Key
  - 執行「推薦」指令
  - 應看到 Log：`Using fallback weather data (25°C)`
  - 推薦功能仍可正常運作

### 🔒 安全性驗證

- [ ] **7.1** appsettings.json 不包含真實憑證（如使用 User Secrets）
- [ ] **7.2** .gitignore 包含敏感檔案（`appsettings.json`, `*.user`, `secrets.json`）
- [ ] **7.3** HTTPS 正常運作（憑證可能需信任）

---

## 🐛 常見問題排除

### 問題 1: ngrok 連線失敗

**症狀**: LINE Webhook 驗證失敗

**解決方案**:
1. 確認應用程式正在運行（`dotnet run`）
2. 確認 ngrok 正在運行（`ngrok http 5000`）
3. 確認 Webhook URL 正確（包含 `/api/webhook` 路徑）
4. 檢查防火牆設定

### 問題 2: LINE Bot 沒有回應

**症狀**: 傳送訊息後沒有任何回應

**可能原因與解決方案**:

1. **Webhook 未正確設定**
   - 檢查 LINE Developers Console → Webhook URL 是否正確
   - 點擊 "Verify" 確認連線成功

2. **Auto-reply 仍然啟用**
   - LINE Developers Console → Messaging API 標籤
   - 關閉 "Auto-reply messages"
   - 關閉 "Greeting messages"

3. **ChannelAccessToken 錯誤**
   - 檢查 `appsettings.json` 或 User Secrets 的 Token 是否正確
   - 重新從 LINE Developers Console 複製 Token

4. **應用程式未運行或崩潰**
   - 檢查終端機是否有錯誤訊息
   - 查看應用程式 Log

### 問題 3: OpenWeatherMap API 錯誤

**症狀**: 推薦功能顯示固定溫度 25°C

**解決方案**:
1. 確認 API Key 正確填入
2. 新申請的 API Key 需等待 10-15 分鐘啟用
3. 檢查是否超過免費額度（60 calls/minute, 1,000,000 calls/month）
4. 系統有降級機制，API 失敗時會自動使用預設溫度

### 問題 4: 編譯錯誤

**症狀**: `dotnet build` 失敗

**解決方案**:
```bash
# 清理並重新建置
dotnet clean
dotnet restore
dotnet build
```

### 問題 5: 測試失敗

**症狀**: `dotnet test` 顯示失敗

**解決方案**:
1. 檢查錯誤訊息
2. 確認所有 NuGet 套件已正確還原
3. 執行 `dotnet restore`

---

## 📝 驗證步驟執行記錄

建議您按照以下順序執行驗證，並記錄結果：

| 項目 | 驗證內容 | 狀態 | 備註 |
|------|---------|------|------|
| 1.1 | .NET SDK 版本檢查 | ⬜ |  |
| 1.2 | 專案編譯成功 | ⬜ |  |
| 1.3 | 所有測試通過 | ⬜ |  |
| 2.1 | LINE Token 已取得 | ⬜ |  |
| 2.2 | LINE Secret 已取得 | ⬜ |  |
| 2.3 | Weather API Key 已取得 | ⬜ |  |
| 2.4 | Weather API 測試成功 | ⬜ |  |
| 3.1 | 應用程式啟動 | ⬜ | 監聽 Port: _____ |
| 3.2 | Health Check 正常 | ⬜ |  |
| 3.3 | Swagger UI 可訪問 | ⬜ |  |
| 3.4 | ngrok tunnel 建立 | ⬜ | URL: ____________ |
| 3.5 | LINE Webhook 驗證成功 | ⬜ |  |
| 4.1 | 加入 Bot 好友 | ⬜ |  |
| 4.2 | 預設回覆測試 | ⬜ |  |
| 4.3 | 使用者註冊測試 | ⬜ |  |
| 4.4 | 穿搭推薦測試 | ⬜ |  |
| 4.5 | 新增衣物測試 | ⬜ |  |
| 5.1 | InMemory DB 運作 | ⬜ |  |
| 5.2 | 資料正確儲存 | ⬜ |  |
| 6.1 | Weather API 正常 | ⬜ |  |
| 6.2 | 降級機制測試（可選） | ⬜ |  |
| 7.1 | 憑證安全管理 | ⬜ |  |
| 7.2 | .gitignore 設定 | ⬜ |  |
| 7.3 | HTTPS 正常運作 | ⬜ |  |

---

## 🎯 快速驗證腳本

複製以下指令快速驗證基本功能：

```bash
# 1. 檢查 .NET 版本
dotnet --version

# 2. 編譯專案
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation
dotnet build

# 3. 執行測試
dotnet test

# 4. 啟動應用程式（保持終端機開啟）
dotnet run --project src/Presentation/Presentation.csproj
```

在另一個終端機：
```bash
# 5. 啟動 ngrok（保持終端機開啟）
ngrok http 5000
```

---

## 📞 後續支援

如果遇到問題：

1. **檢查 Log**: 應用程式會輸出詳細的 Log，注意 Warning 和 Error 訊息
2. **檢查文檔**:
   - LINE Messaging API: https://developers.line.biz/en/docs/messaging-api/
   - OpenWeatherMap API: https://openweathermap.org/api
3. **提交 Issue**: 前往專案 GitHub Issues 頁面

---

**文件版本**: 1.0
**最後更新**: 2025-11-08
**適用專案版本**: Sprint 5
