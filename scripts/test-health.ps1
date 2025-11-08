# LINE Bot 穿搭推薦系統 - Health Check 測試腳本

param(
    [string]$Url = "http://localhost:5000"
)

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "LINE Bot 穿搭推薦系統 - Health Check" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

$healthEndpoint = "$Url/api/webhook/health"

Write-Host "🔍 測試端點: $healthEndpoint" -ForegroundColor Yellow
Write-Host ""

# 等待應用程式啟動
Write-Host "⏳ 等待應用程式啟動..." -ForegroundColor Yellow
Start-Sleep -Seconds 2

# 嘗試連線
$maxRetries = 5
$retryCount = 0
$success = $false

while ($retryCount -lt $maxRetries -and -not $success) {
    try {
        Write-Host "嘗試 $($retryCount + 1)/$maxRetries..." -ForegroundColor Gray

        $response = Invoke-WebRequest -Uri $healthEndpoint -Method Get -TimeoutSec 5

        if ($response.StatusCode -eq 200) {
            $success = $true
            Write-Host ""
            Write-Host "✅ Health Check 成功！" -ForegroundColor Green
            Write-Host ""
            Write-Host "📊 回應詳情：" -ForegroundColor Cyan
            Write-Host "  • 狀態碼: $($response.StatusCode) OK" -ForegroundColor White
            Write-Host "  • 內容類型: $($response.Headers['Content-Type'])" -ForegroundColor White
            Write-Host ""
            Write-Host "📄 回應內容：" -ForegroundColor Cyan

            # 美化 JSON 輸出
            $jsonContent = $response.Content | ConvertFrom-Json
            Write-Host "  {" -ForegroundColor White
            Write-Host "    `"status`": `"$($jsonContent.status)`"," -ForegroundColor White
            Write-Host "    `"timestamp`": `"$($jsonContent.timestamp)`"" -ForegroundColor White
            Write-Host "  }" -ForegroundColor White
            Write-Host ""

            # 驗證回應內容
            if ($jsonContent.status -eq "healthy") {
                Write-Host "✅ 應用程式狀態: 健康" -ForegroundColor Green
            } else {
                Write-Host "⚠️  應用程式狀態: $($jsonContent.status)" -ForegroundColor Yellow
            }
        }
    }
    catch {
        $retryCount++
        if ($retryCount -lt $maxRetries) {
            Write-Host "  ⏳ 連線失敗，2秒後重試..." -ForegroundColor Yellow
            Start-Sleep -Seconds 2
        } else {
            Write-Host ""
            Write-Host "❌ Health Check 失敗！" -ForegroundColor Red
            Write-Host ""
            Write-Host "可能原因：" -ForegroundColor Yellow
            Write-Host "  1️⃣  應用程式尚未啟動" -ForegroundColor White
            Write-Host "  2️⃣  應用程式監聽在不同的 Port" -ForegroundColor White
            Write-Host "  3️⃣  防火牆阻擋連線" -ForegroundColor White
            Write-Host ""
            Write-Host "解決方式：" -ForegroundColor Yellow
            Write-Host "  • 確認應用程式正在運行" -ForegroundColor White
            Write-Host "  • 執行: .\scripts\start-app.ps1" -ForegroundColor White
            Write-Host "  • 檢查應用程式 Log 中的監聽位址" -ForegroundColor White
            Write-Host ""
            Write-Host "錯誤訊息：" -ForegroundColor Red
            Write-Host $_.Exception.Message -ForegroundColor Red
        }
    }
}

Write-Host ""
Write-Host "=============================================" -ForegroundColor Cyan

if ($success) {
    Write-Host "🎯 下一步：" -ForegroundColor Magenta
    Write-Host ""
    Write-Host "1️⃣  測試 Swagger UI:" -ForegroundColor White
    Write-Host "   https://localhost:7XXX/swagger" -ForegroundColor Blue
    Write-Host ""
    Write-Host "2️⃣  啟動 ngrok:" -ForegroundColor White
    Write-Host "   ngrok http 5000" -ForegroundColor Gray
    Write-Host ""
    Write-Host "3️⃣  設定 LINE Webhook URL:" -ForegroundColor White
    Write-Host "   https://YOUR_NGROK_URL/api/webhook" -ForegroundColor Gray
    Write-Host ""
}

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""
