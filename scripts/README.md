# 🚀 LINE Bot 部署腳本使用指南

此目錄包含自動化部署腳本，幫助您快速設定和啟動 LINE Bot 穿搭推薦系統。

## 📋 腳本列表

| 腳本檔案 | 用途 | 使用時機 |
|---------|------|---------|
| `setup-secrets.ps1` | 設定 API 憑證 (User Secrets) | 第一次部署或更新憑證 |
| `verify-environment.ps1` | 驗證開發環境 | 部署前環境檢查 |
| `start-app.ps1` | 啟動應用程式 | 每次啟動服務 |
| `test-health.ps1` | 測試 Health Check | 驗證應用程式運行狀態 |

---

## 🎯 快速開始（3 步驟）

### 步驟 1: 驗證環境

```powershell
cd C:\GitSource\linebot-clothing-recommendation
.\scripts\verify-environment.ps1
```

**這個腳本會檢查**:
- ✅ .NET SDK 版本
- ✅ 專案結構完整性
- ✅ NuGet 套件還原
- ✅ 專案編譯狀態
- ✅ 單元測試執行
- ✅ User Secrets 設定
- ✅ ngrok 安裝

---

### 步驟 2: 設定 API 憑證

```powershell
.\scripts\setup-secrets.ps1
```

**這個腳本會協助您**:
1. 初始化 .NET User Secrets
2. 引導您輸入 LINE Bot 憑證
   - Channel Access Token
   - Channel Secret
3. 引導您輸入 OpenWeatherMap API Key（可選）
4. 自動設定所有憑證

**執行畫面範例**:
```
===============================================
LINE Bot 穿搭推薦系統 - 憑證設定精靈
===============================================

📱 LINE Bot 設定
-------------------------------------------
請輸入 Channel Access Token: AbCdEf1234567890...
請輸入 Channel Secret: 1234567890abcdef...

🌤️  OpenWeatherMap 設定
-------------------------------------------
請輸入 OpenWeatherMap API Key: a1b2c3d4e5f6g7h8...

✅ 所有憑證已設定完成！
```

**如何取得憑證**:
- **LINE Bot**: https://developers.line.biz/console/
- **OpenWeatherMap**: https://openweathermap.org/api

---

### 步驟 3: 啟動應用程式

```powershell
.\scripts\start-app.ps1
```

**這個腳本會自動執行**:
1. 🧹 清理專案
2. 📦 還原 NuGet 套件
3. 🔨 編譯專案
4. 🧪 執行所有測試
5. 🚀 啟動應用程式

**成功啟動後會顯示**:
```
======================================
🚀 應用程式啟動成功！
======================================

📍 應用程式監聽在:
   • HTTPS: https://localhost:7XXX
   • HTTP:  http://localhost:5000

📖 API 文檔 (Swagger): https://localhost:7XXX/swagger
🏥 Health Check: http://localhost:5000/api/webhook/health

⚠️  下一步：
   1. 保持此視窗開啟
   2. 開啟新的終端機執行: ngrok http 5000
   3. 複製 ngrok 的 HTTPS URL 設定到 LINE Webhook
```

---

## 🧪 驗證應用程式狀態

### 測試 Health Check

**應用程式啟動後**，開啟新的終端機執行:

```powershell
.\scripts\test-health.ps1
```

**成功回應範例**:
```
✅ Health Check 成功！

📊 回應詳情：
  • 狀態碼: 200 OK
  • 內容類型: application/json

📄 回應內容：
  {
    "status": "healthy",
    "timestamp": "2025-11-08T10:27:18.1234567Z"
  }

✅ 應用程式狀態: 健康
```

---

## 🔄 完整部署流程

### 初次部署

```powershell
# 1. 驗證環境
.\scripts\verify-environment.ps1

# 2. 設定憑證
.\scripts\setup-secrets.ps1

# 3. 啟動應用程式（保持終端機開啟）
.\scripts\start-app.ps1
```

### 開啟新的終端機

```powershell
# 4. 測試 Health Check
.\scripts\test-health.ps1

# 5. 啟動 ngrok（保持終端機開啟）
ngrok http 5000
```

### 設定 LINE Webhook

1. 複製 ngrok 顯示的 HTTPS URL (例如: `https://abc123.ngrok-free.app`)
2. 前往 [LINE Developers Console](https://developers.line.biz/console/)
3. 進入您的 Channel → Messaging API 標籤
4. Webhook URL 填入: `https://abc123.ngrok-free.app/api/webhook`
5. 點擊 "Update" 然後 "Verify"
6. 應顯示 "Success" ✅

---

## 🌐 瀏覽器測試端點

應用程式啟動後，可以在瀏覽器測試以下端點：

| 端點 | URL | 用途 |
|------|-----|------|
| Swagger UI | `https://localhost:7XXX/swagger` | API 文檔 |
| Health Check | `http://localhost:5000/api/webhook/health` | 健康檢查 |

---

## 🐛 常見問題

### Q1: 執行腳本時顯示「無法載入」錯誤

**錯誤訊息**:
```
無法載入檔案，因為這個系統上已停用指令碼執行
```

**解決方式**:
```powershell
# 以系統管理員身分開啟 PowerShell，執行：
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

# 然後重新執行腳本
```

---

### Q2: Health Check 測試失敗

**可能原因**:
- 應用程式尚未完全啟動（需等待 2-5 秒）
- 應用程式監聽在不同的 Port
- 防火牆阻擋連線

**解決方式**:
```powershell
# 1. 確認應用程式正在運行
.\scripts\start-app.ps1

# 2. 等待幾秒後，重新測試
.\scripts\test-health.ps1

# 3. 如果監聽不同 Port，指定 URL
.\scripts\test-health.ps1 -Url "http://localhost:5001"
```

---

### Q3: 如何更新憑證？

直接重新執行設定腳本即可：

```powershell
.\scripts\setup-secrets.ps1
```

或使用 `dotnet user-secrets` 指令手動更新：

```powershell
cd ..\LineBot.ClothingRecommendation\src\Presentation

# 更新個別憑證
dotnet user-secrets set "LineBot:ChannelAccessToken" "新的Token"
dotnet user-secrets set "OpenWeatherMap:ApiKey" "新的API Key"

# 查看所有憑證
dotnet user-secrets list
```

---

### Q4: 如何清除所有憑證？

```powershell
cd ..\LineBot.ClothingRecommendation\src\Presentation

# 清除所有 User Secrets
dotnet user-secrets clear
```

---

### Q5: 環境驗證失敗怎麼辦？

**依據驗證項目排除**:

| 驗證項目 | 失敗原因 | 解決方式 |
|---------|---------|---------|
| .NET SDK | 未安裝或版本過舊 | 下載安裝 .NET 8.0 SDK |
| 專案結構 | 檔案缺失 | 重新 clone repository |
| NuGet 套件 | 網路問題或套件損壞 | 執行 `dotnet restore` |
| 專案編譯 | 程式碼錯誤 | 檢查編譯錯誤訊息 |
| 單元測試 | 測試失敗 | 檢查測試錯誤訊息 |
| User Secrets | 未設定 | 執行 `setup-secrets.ps1` |
| ngrok | 未安裝 | 前往 https://ngrok.com/ 下載 |

---

## 📝 手動設定（不使用腳本）

如果您想手動設定，可以參考以下步驟：

### 手動設定 User Secrets

```powershell
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation\src\Presentation

# 初始化
dotnet user-secrets init

# 設定憑證
dotnet user-secrets set "LineBot:ChannelAccessToken" "YOUR_TOKEN"
dotnet user-secrets set "LineBot:ChannelSecret" "YOUR_SECRET"
dotnet user-secrets set "OpenWeatherMap:ApiKey" "YOUR_KEY"

# 驗證設定
dotnet user-secrets list
```

### 手動啟動應用程式

```powershell
cd C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation

# 清理、還原、編譯
dotnet clean
dotnet restore
dotnet build

# 執行測試
dotnet test

# 啟動應用程式
dotnet run --project src\Presentation\Presentation.csproj
```

---

## 🎯 進階使用

### 指定不同的 Port

修改 `src/Presentation/Properties/launchSettings.json`:

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5000",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

---

## 📚 相關文件

- [DEPLOYMENT-GUIDE.md](../DEPLOYMENT-GUIDE.md) - 完整部署指南
- [VERIFICATION-CHECKLIST.md](../VERIFICATION-CHECKLIST.md) - 驗證清單
- [QUICK-START.md](../QUICK-START.md) - 快速啟動指南

---

## 💡 提示

1. **保持終端機開啟**: 啟動應用程式和 ngrok 的終端機需要保持開啟
2. **定期更新 ngrok URL**: 免費版 ngrok 每次重啟會更換 URL，需要更新 LINE Webhook 設定
3. **使用 User Secrets**: 不要將憑證寫入 appsettings.json 並提交到 Git
4. **檢查 Log**: 應用程式會輸出詳細的 Log，有助於除錯

---

**文件版本**: 1.0
**最後更新**: 2025-11-08
