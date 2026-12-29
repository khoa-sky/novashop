param(
    [string]$SiteUrl = "http://localhost:54321"
)

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$OutputEncoding = [System.Text.Encoding]::UTF8

function Get-NovaEnv([string]$Name) {
    $v = [Environment]::GetEnvironmentVariable($Name, "Process")
    if (-not $v) { $v = [Environment]::GetEnvironmentVariable($Name, "User") }
    if (-not $v) { $v = [Environment]::GetEnvironmentVariable($Name, "Machine") }
    return $v
}

$provider = Get-NovaEnv "NOVA_AI_PROVIDER"
$baseUrl  = Get-NovaEnv "NOVA_AI_BASE_URL"
$model    = Get-NovaEnv "NOVA_CHAT_MODEL"
$hasKey   = [bool]((Get-NovaEnv "NOVA_AI_API_KEY") -or (Get-NovaEnv "OPENAI_API_KEY"))

Write-Host "=== CẤU HÌNH NOVA.VN AI PROVIDER ==="
Write-Host ("NOVA_AI_PROVIDER : {0}" -f ($(if ($provider) { $provider } else { "(tự động nhận diện)" })))
Write-Host ("NOVA_AI_BASE_URL : {0}" -f ($(if ($baseUrl) { $baseUrl } else { "(mặc định theo provider)" })))
Write-Host ("NOVA_CHAT_MODEL  : {0}" -f ($(if ($model) { $model } else { "(mặc định qwen2.5:7b / gpt-4.1-mini)" })))
Write-Host ("API Key đã đặt   : {0}" -f $hasKey)

$probeUrl = if ($baseUrl) { $baseUrl } elseif ($provider -eq "ollama") { "http://localhost:11434/v1/chat/completions" } else { "" }
if ($probeUrl -match "^http://(localhost|127\.0\.0\.1)(:\d+)?") {
    $rootProbe = $Matches[0]
    try {
        $ping = Invoke-WebRequest -Uri $rootProbe -UseBasicParsing -TimeoutSec 3
        Write-Host ("[OK] Dịch vụ AI local đang phản hồi tại {0} (HTTP {1})" -f $rootProbe, [int]$ping.StatusCode)
    } catch {
        Write-Host ("[WARN] Dịch vụ AI local tại {0} hiện chưa bật — NOVA.VN sẽ tự động fallback sang StylistAdvisor cục bộ." -f $rootProbe)
    }
}

Write-Host "`n=== KIỂM TRA ENDPOINT CHATBOT ($SiteUrl) ==="
try {
    $body = @{ message = "Phối combo đi làm phong cách Old Money dưới 1 triệu" } | ConvertTo-Json -Compress
    $res = Invoke-RestMethod -Uri "$SiteUrl/Default.aspx?nova_chat_api=1" -Method Post -ContentType "application/json; charset=utf-8" -Body ([System.Text.Encoding]::UTF8.GetBytes($body)) -TimeoutSec 20
    Write-Host ("[OK] Provider thực tế : {0} | Fallback={1}" -f $res.aiProvider, $res.aiServiceFallback)
    Write-Host ("[OK] Số sản phẩm trả về: {0} | Tổng combo: {1}" -f $res.products.Count, $res.combo.totalText)
    Write-Host ("Phản hồi mẫu:`n{0}" -f $res.reply)
} catch {
    Write-Host ("[INFO] Web chưa chạy tại {0} (hãy mở project trên IIS Express rồi chạy lại script với -SiteUrl phù hợp)." -f $SiteUrl)
}
