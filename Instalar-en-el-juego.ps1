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

# La configuracion del jugador vive en el destino y no debe perderse al reinstalar. PERO
# conservarla a ciegas es peligroso: si una opcion cambia de UNIDADES o de significado, el
# archivo viejo reintroduce el bug que se acaba de arreglar. Paso de verdad con
# ReferenceWeaponReach (110 cm -> 1.10 m).
#
# Por eso el archivo lleva una linea ConfigSchema. Si el numero cambia, la config vieja NO
# se conserva: se guarda como .viejo y manda la nueva.
function Get-ConfigSchema([string]$ruta) {
    if (-not (Test-Path $ruta)) { return -1 }
    $m = Select-String -Path $ruta -Pattern '^\s*ConfigSchema\s*=\s*(\d+)' | Select-Object -First 1
    if ($m) { return [int]$m.Matches[0].Groups[1].Value }
    return 0   # sin la linea = anterior a que existiera el esquema
}

$configDestino = Join-Path $destino 'ModuleData\tactical_warfare_ai.txt'
$configOrigen  = Join-Path $origen  'ModuleData\tactical_warfare_ai.txt'

$schemaViejo = Get-ConfigSchema $configDestino
$schemaNuevo = Get-ConfigSchema $configOrigen

$configPrevia = $null
if ((Test-Path $configDestino) -and ($schemaViejo -eq $schemaNuevo)) {
    $configPrevia = Get-Content -Path $configDestino -Raw
}
elseif (Test-Path $configDestino) {
    Copy-Item -Path $configDestino -Destination "$configDestino.viejo" -Force
    Write-Host "El formato de la configuracion cambio (esquema $schemaViejo -> $schemaNuevo)." -ForegroundColor Yellow
    Write-Host "Se instala la nueva. La tuya quedo como tactical_warfare_ai.txt.viejo" -ForegroundColor Yellow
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
