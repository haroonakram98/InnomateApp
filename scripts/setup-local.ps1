# Applies .env.local -> dotnet user-secrets (local API debugging only).
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$envFile = Join-Path $root ".env.local"

if (-not (Test-Path $envFile)) {
    Write-Host "Missing .env.local - copy .env.local.example to .env.local and edit values." -ForegroundColor Red
    exit 1
}

$vars = @{}
Get-Content $envFile | ForEach-Object {
    $line = $_.Trim()
    if ($line -eq "" -or $line.StartsWith("#")) { return }
    $parts = $line -split "=", 2
    if ($parts.Length -eq 2) {
        $vars[$parts[0].Trim()] = $parts[1].Trim()
    }
}

$required = @("LOCAL_DB_SERVER", "LOCAL_DB_PASSWORD", "LOCAL_JWT_KEY")
foreach ($key in $required) {
    if (-not $vars.ContainsKey($key) -or [string]::IsNullOrWhiteSpace($vars[$key])) {
        Write-Host "Missing or empty $key in .env.local" -ForegroundColor Red
        exit 1
    }
}

if ($vars["LOCAL_JWT_KEY"].Length -lt 32) {
    Write-Host "LOCAL_JWT_KEY must be at least 32 characters." -ForegroundColor Red
    exit 1
}

$password = $vars["LOCAL_DB_PASSWORD"]
$connectionString = "Server=$($vars['LOCAL_DB_SERVER']);Database=SmartOps;User Id=sa;Password=$password;TrustServerCertificate=True;MultipleActiveResultSets=True;"

$apiDir = Join-Path (Join-Path $root "backend") "InnomateApp.API"
Push-Location $apiDir
try {
    dotnet user-secrets set "Jwt:Key" $vars["LOCAL_JWT_KEY"] | Out-Null
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" $connectionString | Out-Null
    Write-Host "Local user-secrets updated." -ForegroundColor Green
    Write-Host "  DB: $($vars['LOCAL_DB_SERVER'])"
    Write-Host "  API: dotnet run --launch-profile https"
    Write-Host "  UI:  cd frontend; npm run dev"
}
finally {
    Pop-Location
}
