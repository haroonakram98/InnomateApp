# Full stack via Docker (uses root .env — see .env.docker.example).
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$envFile = Join-Path $root ".env"

if (-not (Test-Path $envFile)) {
    Write-Host "Missing .env — copy .env.docker.example to .env and edit values." -ForegroundColor Red
    exit 1
}

if (-not (Select-String -Path $envFile -Pattern "^\s*JWT_KEY\s*=\s*.+" -Quiet)) {
    Write-Host "JWT_KEY is missing or empty in .env" -ForegroundColor Red
    exit 1
}

Push-Location $root
try {
    docker-compose up -d --build @args
    Write-Host ""
    Write-Host "Docker stack:" -ForegroundColor Green
    Write-Host "  UI:      http://localhost:5173"
    Write-Host "  API:     http://localhost:8080/swagger"
}
finally {
    Pop-Location
}
