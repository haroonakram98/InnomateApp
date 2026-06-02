# SQL Server only — for local API/UI debugging against Docker database.
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
Push-Location $root
try {
    docker-compose up -d sqlserver
    Write-Host "SQL Server on localhost:1433 (use matching LOCAL_DB_PASSWORD in .env.local)" -ForegroundColor Green
}
finally {
    Pop-Location
}
