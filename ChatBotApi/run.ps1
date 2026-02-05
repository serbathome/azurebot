# PowerShell script to run the ChatBot API

Write-Host "Setting environment variables..." -ForegroundColor Cyan
$env:AGENT_MOCK_MODE = "true"
$env:MOCK_RESPONSE_DELAY_MS = "500"

Write-Host ""
Write-Host "Starting ChatBot API in MOCK mode..." -ForegroundColor Green
Write-Host ""
Write-Host "The API will be available at:" -ForegroundColor Yellow
Write-Host "  - http://localhost:5045" -ForegroundColor White
Write-Host "  - Swagger UI at http://localhost:5045" -ForegroundColor White
Write-Host ""
Write-Host "Press Ctrl+C to stop the server." -ForegroundColor Gray
Write-Host ""

dotnet run
