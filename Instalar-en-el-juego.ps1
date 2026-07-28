# Copia el mod ya armado (Modulo-listo\TacticalWarfareAI) dentro del juego.
#
# Uso:
#   powershell -File "D:\Proyectos\TacticalWarfareAI\Instalar-en-el-juego.ps1"
#
# No compila nada: solo copia lo que la ultima compilacion dejo listo. Si el juego esta
# abierto la copia del .dll falla, porque Windows lo tiene bloqueado - cierra el juego primero.

$ErrorActionPreference = 'Stop'

$proyecto = Split-Path -Parent $MyInvocation.MyCommand.Path
$origen   = Join-Path $proyecto 'Modulo-listo\TacticalWarfareAI'
$juego    = 'D:\SteamLibrary\steamapps\common\Mount & Blade II Bannerlord'
$destino  = Join-Path $juego 'Modules\TacticalWarfareAI'

if (-not (Test-Path $origen)) {
    Write-Host "No existe '$origen'." -ForegroundColor Red
    Write-Host "Compila primero:  dotnet build -c Release" -ForegroundColor Yellow
    exit 1
}

if (-not (Test-Path $juego)) {
    Write-Host "No encuentro el juego en '$juego'." -ForegroundColor Red
    exit 1
}

# El .dll queda bloqueado mientras Bannerlord corre, y el error de Copy-Item no lo explica.
$corriendo = Get-Process -Name 'Bannerlord' -ErrorAction SilentlyContinue
if ($corriendo) {
    Write-Host "Bannerlord esta abierto. Cierralo antes de instalar." -ForegroundColor Red
    exit 1
}

$version = 'desconocida'
$xml = Join-Path $origen 'SubModule.xml'
if (Test-Path $xml) {
    $m = Select-String -Path $xml -Pattern '<Version value="([^"]+)"' | Select-Object -First 1
    if ($m) { $version = $m.Matches[0].Groups[1].Value }
}

# La configuracion del jugador vive en el destino y no debe perderse al reinstalar: si ya
# hay un tactical_warfare_ai.txt instalado, se conserva y el nuevo queda al lado como
# .nuevo para poder comparar las opciones que se hayan anadido.
$configDestino = Join-Path $destino 'ModuleData\tactical_warfare_ai.txt'
$configPrevia  = $null
if (Test-Path $configDestino) {
    $configPrevia = Get-Content -Path $configDestino -Raw
}

Write-Host "Instalando Tactical Warfare AI $version ..." -ForegroundColor Cyan
New-Item -ItemType Directory -Force -Path $destino | Out-Null
Copy-Item -Path (Join-Path $origen '*') -Destination $destino -Recurse -Force

if ($configPrevia -ne $null) {
    $nueva = Get-Content -Path $configDestino -Raw
    if ($nueva -ne $configPrevia) {
        Copy-Item -Path $configDestino -Destination "$configDestino.nuevo" -Force
        Set-Content -Path $configDestino -Value $configPrevia -NoNewline
        Write-Host "Tu configuracion se conservo. La version nueva quedo en tactical_warfare_ai.txt.nuevo" -ForegroundColor Yellow
    }
}

Write-Host "Listo: $destino" -ForegroundColor Green
Write-Host "Ya puedes abrir el juego." -ForegroundColor Green
