# Test script for ChatBot API
# This script tests the API endpoints

Write-Host "Testing ChatBot API..." -ForegroundColor Cyan
Write-Host ""

# Wait a moment for the API to be ready
Start-Sleep -Seconds 2

$baseUrl = "http://localhost:5045"

# Test 1: Health Check
Write-Host "Test 1: Health Check" -ForegroundColor Yellow
try {
    $health = Invoke-RestMethod -Uri "$baseUrl/api/chat/health" -Method Get
    Write-Host "✓ Health check passed" -ForegroundColor Green
    Write-Host "  Status: $($health.status)" -ForegroundColor Gray
    Write-Host "  Timestamp: $($health.timestamp)" -ForegroundColor Gray
}
catch {
    Write-Host "✗ Health check failed: $_" -ForegroundColor Red
}

Write-Host ""

# Test 2: Send Chat Message
Write-Host "Test 2: Send Chat Message" -ForegroundColor Yellow
try {
    $request = @{
        thread = "thread-001"
        message = "Hello, this is a test message!"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/api/chat" -Method Post -Body $request -ContentType "application/json"
    
    Write-Host "✓ Chat request successful" -ForegroundColor Green
    Write-Host "  Thread: $($response.thread)" -ForegroundColor Gray
    Write-Host "  Message: $($response.message)" -ForegroundColor Gray
}
catch {
    Write-Host "✗ Chat request failed: $_" -ForegroundColor Red
}

Write-Host ""

# Test 3: Another Chat Message
Write-Host "Test 3: Another Chat Message" -ForegroundColor Yellow
try {
    $request = @{
        thread = "thread-002"
        message = "Can you help me with something?"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/api/chat" -Method Post -Body $request -ContentType "application/json"
    
    Write-Host "✓ Chat request successful" -ForegroundColor Green
    Write-Host "  Thread: $($response.thread)" -ForegroundColor Gray
    Write-Host "  Message: $($response.message)" -ForegroundColor Gray
}
catch {
    Write-Host "✗ Chat request failed: $_" -ForegroundColor Red
}

Write-Host ""

# Test 4: Invalid Request (missing fields)
Write-Host "Test 4: Invalid Request (missing message field)" -ForegroundColor Yellow
try {
    $request = @{
        thread = "thread-003"
    } | ConvertTo-Json

    $response = Invoke-RestMethod -Uri "$baseUrl/api/chat" -Method Post -Body $request -ContentType "application/json" -ErrorAction Stop
    Write-Host "✗ Should have failed validation" -ForegroundColor Red
}
catch {
    Write-Host "✓ Validation error caught (expected)" -ForegroundColor Green
    Write-Host "  Error: $($_.Exception.Message)" -ForegroundColor Gray
}

Write-Host ""
Write-Host "All tests completed!" -ForegroundColor Cyan
