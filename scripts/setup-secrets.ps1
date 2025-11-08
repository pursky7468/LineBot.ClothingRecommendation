# LINE Bot 穿搭推薦系統 - User Secrets 設定腳本
# 此腳本協助您快速設定 .NET User Secrets

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "LINE Bot 穿搭推薦系統 - 憑證設定精靈" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# 切換到 Presentation 專案目錄
$projectPath = "C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation\src\Presentation"
Set-Location $projectPath

Write-Host "📂 目前目錄: $projectPath" -ForegroundColor Green
Write-Host ""

# 檢查是否已初始化 User Secrets
Write-Host "🔍 檢查 User Secrets 初始化狀態..." -ForegroundColor Yellow
$csprojContent = Get-Content "Presentation.csproj" -Raw

if ($csprojContent -notmatch "<UserSecretsId>") {
    Write-Host "⚙️  初始化 User Secrets..." -ForegroundColor Yellow
    dotnet user-secrets init
    Write-Host "✅ User Secrets 初始化完成" -ForegroundColor Green
} else {
    Write-Host "✅ User Secrets 已經初始化" -ForegroundColor Green
}
Write-Host ""

# 輸入憑證
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "請輸入您的 API 憑證" -ForegroundColor Cyan
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host ""

# LINE Bot Channel Access Token
Write-Host "📱 LINE Bot 設定" -ForegroundColor Magenta
Write-Host "-------------------------------------------"
Write-Host "請前往 LINE Developers Console 取得憑證："
Write-Host "https://developers.line.biz/console/" -ForegroundColor Blue
Write-Host ""

$lineToken = Read-Host "請輸入 Channel Access Token"
while ([string]::IsNullOrWhiteSpace($lineToken)) {
    Write-Host "❌ Token 不可為空，請重新輸入" -ForegroundColor Red
    $lineToken = Read-Host "請輸入 Channel Access Token"
}

$lineSecret = Read-Host "請輸入 Channel Secret"
while ([string]::IsNullOrWhiteSpace($lineSecret)) {
    Write-Host "❌ Secret 不可為空，請重新輸入" -ForegroundColor Red
    $lineSecret = Read-Host "請輸入 Channel Secret"
}

Write-Host ""

# OpenWeatherMap API Key
Write-Host "🌤️  OpenWeatherMap 設定" -ForegroundColor Magenta
Write-Host "-------------------------------------------"
Write-Host "請前往 OpenWeatherMap 取得 API Key："
Write-Host "https://openweathermap.org/api" -ForegroundColor Blue
Write-Host ""
Write-Host "提示：如果暫時沒有 API Key，可以按 Enter 跳過" -ForegroundColor Yellow
Write-Host "      系統會使用預設溫度 25°C (Mock 模式)" -ForegroundColor Yellow
Write-Host ""

$weatherKey = Read-Host "請輸入 OpenWeatherMap API Key (可選，按 Enter 跳過)"

Write-Host ""
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "⚙️  設定 User Secrets..." -ForegroundColor Yellow

# 設定 LINE Bot 憑證
dotnet user-secrets set "LineBot:ChannelAccessToken" "$lineToken"
dotnet user-secrets set "LineBot:ChannelSecret" "$lineSecret"

# 設定 OpenWeatherMap API Key
if (![string]::IsNullOrWhiteSpace($weatherKey)) {
    dotnet user-secrets set "OpenWeatherMap:ApiKey" "$weatherKey"
    Write-Host "✅ OpenWeatherMap API Key 已設定" -ForegroundColor Green
} else {
    dotnet user-secrets set "OpenWeatherMap:ApiKey" ""
    Write-Host "⚠️  OpenWeatherMap API Key 未設定 (將使用 Mock 模式)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "✅ 所有憑證已設定完成！" -ForegroundColor Green
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host ""

# 顯示已設定的 secrets
Write-Host "📋 已設定的 Secrets:" -ForegroundColor Cyan
dotnet user-secrets list

Write-Host ""
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "🎯 下一步：" -ForegroundColor Magenta
Write-Host "===============================================" -ForegroundColor Cyan
Write-Host "1️⃣  執行啟動腳本：.\scripts\start-app.ps1" -ForegroundColor White
Write-Host "2️⃣  或手動啟動：dotnet run --project src\Presentation\Presentation.csproj" -ForegroundColor White
Write-Host "3️⃣  在另一個終端機啟動 ngrok：ngrok http 5000" -ForegroundColor White
Write-Host ""
Write-Host "📖 詳細說明請參考 DEPLOYMENT-GUIDE.md" -ForegroundColor Yellow
Write-Host ""

# 詢問是否要立即啟動應用程式
$start = Read-Host "是否要立即啟動應用程式？ (Y/N)"
if ($start -eq "Y" -or $start -eq "y") {
    Write-Host ""
    Write-Host "🚀 啟動應用程式..." -ForegroundColor Green
    Set-Location "C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation"
    dotnet run --project src\Presentation\Presentation.csproj
} else {
    Write-Host ""
    Write-Host "👋 設定完成！稍後可執行啟動腳本。" -ForegroundColor Green
}
