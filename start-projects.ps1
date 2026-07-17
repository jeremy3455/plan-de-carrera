# Script para ejecutar Frontend y Backend simultáneamente
# Ubicación: C:\Users\USER\OneDrive\Desktop\plan de carrera\

Write-Host "🚀 Iniciando Exam System (Frontend + Backend)..." -ForegroundColor Cyan
Write-Host ""

# Verificar si existen las carpetas
$frontendPath = "C:\Users\USER\OneDrive\Desktop\plan de carrera\exam-system-frontend"
$backendPath = "C:\Users\USER\OneDrive\Desktop\plan de carrera\examSystem"

if (-not (Test-Path $frontendPath)) {
    Write-Host "❌ No se encontró la carpeta del frontend: $frontendPath" -ForegroundColor Red
    exit 1
}

if (-not (Test-Path $backendPath)) {
    Write-Host "❌ No se encontró la carpeta del backend: $backendPath" -ForegroundColor Red
    exit 1
}

# Iniciar Backend (.NET API)
Write-Host "📡 Iniciando Backend (.NET API) en http://localhost:5000..." -ForegroundColor Yellow
$backendJob = Start-Job -ScriptBlock {
    Set-Location "C:\Users\USER\OneDrive\Desktop\plan de carrera\examSystem"
    dotnet run --project src/ExamSystem.API/ExamSystem.API.csproj --urls=http://localhost:5000
}

# Esperar un poco para que el backend inicie
Start-Sleep -Seconds 3

# Iniciar Frontend (Angular)
Write-Host "🌐 Iniciando Frontend (Angular) en http://localhost:4200..." -ForegroundColor Green
$frontendJob = Start-Job -ScriptBlock {
    Set-Location "C:\Users\USER\OneDrive\Desktop\plan de carrera\exam-system-frontend"
    npm start
}

Write-Host ""
Write-Host "✅ Ambos servicios están iniciando..." -ForegroundColor Cyan
Write-Host "   - Backend:  http://localhost:5000" -ForegroundColor Yellow
Write-Host "   - Frontend: http://localhost:4200" -ForegroundColor Green
Write-Host "   - Swagger:  http://localhost:5000/swagger" -ForegroundColor Magenta
Write-Host ""
Write-Host "⚠️  Para detener los servicios, presiona Ctrl+C y ejecuta: Get-Job | Stop-Job" -ForegroundColor DarkYellow
Write-Host ""

# Mantener el script corriendo y mostrar outputs
try {
    while ($true) {
        Receive-Job $backendJob, $frontendJob
        Start-Sleep -Seconds 1
    }
}
finally {
    Write-Host "🛑 Deteniendo servicios..." -ForegroundColor Red
    Get-Job | Stop-Job
    Get-Job | Remove-Job
}
