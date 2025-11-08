# LINE Bot 穿搭推薦系統 - 環境驗證腳本

Write-Host "=============================================" -ForegroundColor Cyan
Write-Host "LINE Bot 穿搭推薦系統 - 環境驗證" -ForegroundColor Cyan
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

$allPassed = $true

# 驗證 1: .NET SDK
Write-Host "🔍 驗證 1/7: .NET SDK 版本..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    if ($dotnetVersion -match "^8\.") {
        Write-Host "✅ .NET SDK 8.x 已安裝 (版本: $dotnetVersion)" -ForegroundColor Green
    } elseif ($dotnetVersion -match "^9\.") {
        Write-Host "✅ .NET SDK 9.x 已安裝 (版本: $dotnetVersion)" -ForegroundColor Green
    } else {
        Write-Host "⚠️  .NET SDK 版本: $dotnetVersion (建議 8.0+)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "❌ .NET SDK 未安裝或未加入 PATH" -ForegroundColor Red
    $allPassed = $false
}
Write-Host ""

# 驗證 2: 專案結構
Write-Host "🔍 驗證 2/7: 專案結構..." -ForegroundColor Yellow
$projectRoot = "C:\GitSource\linebot-clothing-recommendation\LineBot.ClothingRecommendation"
if (Test-Path $projectRoot) {
    Write-Host "✅ 專案目錄存在: $projectRoot" -ForegroundColor Green

    # 檢查關鍵檔案
    $criticalFiles = @(
        "LineBot.ClothingRecommendation.sln",
        "src\Domain\Domain.csproj",
        "src\Application\Application.csproj",
        "src\Infrastructure\Infrastructure.csproj",
        "src\Presentation\Presentation.csproj"
    )

    foreach ($file in $criticalFiles) {
        $filePath = Join-Path $projectRoot $file
        if (Test-Path $filePath) {
            Write-Host "  ✓ $file" -ForegroundColor Gray
        } else {
            Write-Host "  ✗ 缺少: $file" -ForegroundColor Red
            $allPassed = $false
        }
    }
} else {
    Write-Host "❌ 專案目錄不存在: $projectRoot" -ForegroundColor Red
    $allPassed = $false
}
Write-Host ""

# 驗證 3: NuGet 套件還原
Write-Host "🔍 驗證 3/7: NuGet 套件還原..." -ForegroundColor Yellow
Set-Location $projectRoot
try {
    dotnet restore --verbosity quiet 2>&1 | Out-Null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ NuGet 套件還原成功" -ForegroundColor Green
    } else {
        Write-Host "❌ NuGet 套件還原失敗" -ForegroundColor Red
        $allPassed = $false
    }
} catch {
    Write-Host "❌ 無法執行 dotnet restore" -ForegroundColor Red
    $allPassed = $false
}
Write-Host ""

# 驗證 4: 專案編譯
Write-Host "🔍 驗證 4/7: 專案編譯..." -ForegroundColor Yellow
try {
    $buildOutput = dotnet build --no-restore --verbosity quiet 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ 專案編譯成功 (0 errors)" -ForegroundColor Green
    } else {
        Write-Host "❌ 專案編譯失敗" -ForegroundColor Red
        $allPassed = $false
        # 顯示編譯錯誤
        $buildOutput | Select-String "error" | ForEach-Object {
            Write-Host "  $_" -ForegroundColor Red
        }
    }
} catch {
    Write-Host "❌ 無法執行 dotnet build" -ForegroundColor Red
    $allPassed = $false
}
Write-Host ""

# 驗證 5: 測試執行
Write-Host "🔍 驗證 5/7: 單元測試..." -ForegroundColor Yellow
try {
    $testOutput = dotnet test --no-build --verbosity quiet 2>&1
    if ($LASTEXITCODE -eq 0) {
        # 解析測試結果
        $passedMatch = $testOutput | Select-String "通過:\s+(\d+)"
        $failedMatch = $testOutput | Select-String "失敗:\s+(\d+)"

        if ($passedMatch) {
            $passedCount = $passedMatch.Matches[0].Groups[1].Value
            Write-Host "✅ 所有測試通過 ($passedCount tests)" -ForegroundColor Green
        } else {
            Write-Host "✅ 測試執行完成" -ForegroundColor Green
        }
    } else {
        Write-Host "❌ 測試失敗" -ForegroundColor Red
        $allPassed = $false
        # 顯示失敗的測試
        $testOutput | Select-String "Failed" | ForEach-Object {
            Write-Host "  $_" -ForegroundColor Red
        }
    }
} catch {
    Write-Host "❌ 無法執行 dotnet test" -ForegroundColor Red
    $allPassed = $false
}
Write-Host ""

# 驗證 6: User Secrets 設定
Write-Host "🔍 驗證 6/7: User Secrets 設定..." -ForegroundColor Yellow
Set-Location "$projectRoot\src\Presentation"
try {
    $secrets = dotnet user-secrets list 2>&1
    if ($secrets -match "LineBot:ChannelAccessToken") {
        Write-Host "✅ LINE Bot ChannelAccessToken 已設定" -ForegroundColor Green
    } else {
        Write-Host "⚠️  LINE Bot ChannelAccessToken 未設定" -ForegroundColor Yellow
        Write-Host "   執行 .\scripts\setup-secrets.ps1 進行設定" -ForegroundColor Gray
    }

    if ($secrets -match "LineBot:ChannelSecret") {
        Write-Host "✅ LINE Bot ChannelSecret 已設定" -ForegroundColor Green
    } else {
        Write-Host "⚠️  LINE Bot ChannelSecret 未設定" -ForegroundColor Yellow
    }

    if ($secrets -match "OpenWeatherMap:ApiKey") {
        $apiKeyValue = ($secrets | Select-String "OpenWeatherMap:ApiKey = (.+)").Matches[0].Groups[1].Value
        if ($apiKeyValue -and $apiKeyValue -ne "") {
            Write-Host "✅ OpenWeatherMap ApiKey 已設定" -ForegroundColor Green
        } else {
            Write-Host "⚠️  OpenWeatherMap ApiKey 未設定 (將使用 Mock 模式)" -ForegroundColor Yellow
        }
    } else {
        Write-Host "⚠️  OpenWeatherMap ApiKey 未設定 (將使用 Mock 模式)" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠️  User Secrets 未初始化" -ForegroundColor Yellow
    Write-Host "   執行 .\scripts\setup-secrets.ps1 進行設定" -ForegroundColor Gray
}
Write-Host ""

# 驗證 7: ngrok 安裝
Write-Host "🔍 驗證 7/7: ngrok 安裝..." -ForegroundColor Yellow
try {
    $ngrokVersion = ngrok version 2>&1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ ngrok 已安裝" -ForegroundColor Green
        Write-Host "   版本: $ngrokVersion" -ForegroundColor Gray
    } else {
        Write-Host "⚠️  ngrok 未安裝或未加入 PATH" -ForegroundColor Yellow
        Write-Host "   請前往 https://ngrok.com/ 下載安裝" -ForegroundColor Gray
    }
} catch {
    Write-Host "⚠️  ngrok 未安裝" -ForegroundColor Yellow
    Write-Host "   請前往 https://ngrok.com/ 下載安裝" -ForegroundColor Gray
}
Write-Host ""

# 總結
Write-Host "=============================================" -ForegroundColor Cyan
if ($allPassed) {
    Write-Host "✅ 所有必要驗證通過！" -ForegroundColor Green
    Write-Host ""
    Write-Host "🎯 下一步：" -ForegroundColor Magenta
    Write-Host "  1️⃣  設定 API 憑證: .\scripts\setup-secrets.ps1" -ForegroundColor White
    Write-Host "  2️⃣  啟動應用程式: .\scripts\start-app.ps1" -ForegroundColor White
    Write-Host "  3️⃣  啟動 ngrok: ngrok http 5000" -ForegroundColor White
} else {
    Write-Host "⚠️  部分驗證未通過，請修正上述問題後再繼續" -ForegroundColor Yellow
}
Write-Host "=============================================" -ForegroundColor Cyan
Write-Host ""

# 返回專案根目錄
Set-Location $projectRoot
