@echo off
REM Batch file to run the ChatBot API with environment variables set

echo Setting environment variables...
set AGENT_MOCK_MODE=true
set MOCK_RESPONSE_DELAY_MS=500

echo.
echo Starting ChatBot API in MOCK mode...
echo.
echo The API will be available at:
echo   - http://localhost:5045
echo   - Swagger UI at http://localhost:5045
echo.
echo Press Ctrl+C to stop the server.
echo.

dotnet run
