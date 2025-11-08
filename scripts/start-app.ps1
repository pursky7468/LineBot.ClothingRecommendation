# LINE Bot 穿搭推薦系統 - 啟動腳本

Write-Host "======================================" -ForegroundColor Cyan
Write-Host "LINE Bot 穿搭推薦系統 - 啟動中..." -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""

# 切換到專案根目錄
$projectRoot = "C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation"
Set-Location $projectRoot

Write-Host "📂 目前目錄: $projectRoot" -ForegroundColor Green
Write-Host ""

# 步驟 1: 清理專案
Write-Host "🧹 步驟 1/5: 清理專案..." -ForegroundColor Yellow
dotnet clean --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ 清理完成" -ForegroundColor Green
} else {
    Write-Host "❌ 清理失敗" -ForegroundColor Red
    exit 1
}
Write-Host ""

# 步驟 2: 還原套件
Write-Host "📦 步驟 2/5: 還原 NuGet 套件..." -ForegroundColor Yellow
dotnet restore --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ 套件還原完成" -ForegroundColor Green
} else {
    Write-Host "❌ 套件還原失敗" -ForegroundColor Red
    exit 1
}
Write-Host ""

# 步驟 3: 編譯專案
Write-Host "🔨 步驟 3/5: 編譯專案..." -ForegroundColor Yellow
dotnet build --no-restore --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ 編譯成功 (0 errors)" -ForegroundColor Green
} else {
    Write-Host "❌ 編譯失敗，請檢查錯誤訊息" -ForegroundColor Red
    exit 1
}
Write-Host ""

# 步驟 4: 執行測試
Write-Host "🧪 步驟 4/5: 執行測試..." -ForegroundColor Yellow
$testResult = dotnet test --no-build --verbosity quiet 2>&1
if ($LASTEXITCODE -eq 0) {
    # 解析測試結果
    $passedMatch = $testResult | Select-String "通過:\s+(\d+)"
    if ($passedMatch) {
        $passedCount = $passedMatch.Matches[0].Groups[1].Value
        Write-Host "✅ 所有測試通過 ($passedCount tests)" -ForegroundColor Green
    } else {
        Write-Host "✅ 測試完成" -ForegroundColor Green
    }
} else {
    Write-Host "❌ 測試失敗" -ForegroundColor Red
    Write-Host $testResult
    exit 1
}
Write-Host ""

# 步驟 5: 啟動應用程式
Write-Host "======================================" -ForegroundColor Cyan
Write-Host "🚀 步驟 5/5: 啟動應用程式..." -ForegroundColor Yellow
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "📍 應用程式將監聽在以下位址：" -ForegroundColor Magenta
Write-Host "   • HTTPS: https://localhost:7XXX" -ForegroundColor White
Write-Host "   • HTTP:  http://localhost:5000" -ForegroundColor White
Write-Host ""
Write-Host "📖 API 文檔 (Swagger): https://localhost:7XXX/swagger" -ForegroundColor Magenta
Write-Host "🏥 Health Check: http://localhost:5000/api/webhook/health" -ForegroundColor Magenta
Write-Host ""
Write-Host "⚠️  下一步：" -ForegroundColor Yellow
Write-Host "   1. 保持此視窗開啟" -ForegroundColor White
Write-Host "   2. 開啟新的終端機執行: ngrok http 5000" -ForegroundColor White
Write-Host "   3. 複製 ngrok 的 HTTPS URL 設定到 LINE Webhook" -ForegroundColor White
Write-Host ""
Write-Host "💡 提示：按 Ctrl+C 停止應用程式" -ForegroundColor Yellow
Write-Host ""
Write-Host "======================================" -ForegroundColor Cyan

# 啟動應用程式
dotnet run --project src\Presentation\Presentation.csproj --no-build
