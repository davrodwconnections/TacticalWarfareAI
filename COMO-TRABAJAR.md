# Cómo trabajar con este proyecto

Todo el mod vive en esta carpeta: `D:\Proyectos\TacticalWarfareAI`

## Qué hay aquí

| Carpeta / archivo | Qué es |
|---|---|
| `src\` | El **código fuente** (los archivos `.cs` que escribimos). |
| `SubModule.xml` | La **ficha del mod**: nombre, versión, de qué otros mods depende. Es lo primero que lee el lanzador del juego. |
| `ModuleData\tactical_warfare_ai.txt` | La **configuración en texto**. Se puede editar sin recompilar nada. |
| `Modulo-listo\TacticalWarfareAI\` | El **mod ya armado**, listo para copiar al juego. Se crea al compilar. |
| `Instalar-en-el-juego.ps1` | Copia `Modulo-listo` dentro del juego de un tirón. |

## El ciclo de trabajo

**1. Se cambia el código** (eso lo hago yo, o tú si quieres tocar algo).

**2. Se compila** — "compilar" es traducir el código que escribimos a un archivo `.dll`
que el juego sabe ejecutar. Sin este paso, los cambios no existen para el juego.

```bash
dotnet build -c Release
```

Esto **no toca el juego**. Solo arma la carpeta `Modulo-listo\TacticalWarfareAI\`.
El juego se queda con la versión que ya tenga instalada hasta que tú decidas cambiarla.

**3. Cuando quieras probar**, instala esa carpeta en el juego:

```bash
powershell -File "D:\Proyectos\TacticalWarfareAI\Instalar-en-el-juego.ps1"
```

**4. Abres el juego y peleas una batalla.**

**5. Se revisa el registro** para ver si funcionó:

`C:\Users\davro\OneDrive\Documentos\Mount and Blade II Bannerlord\Logs\TacticalWarfareAI.log`

---

## Atajo: compilar e instalar de una vez

Si tienes prisa y quieres que la compilación entre directo al juego:

```bash
dotnet build -c Release -p:DeployToGame=true
```

Es cómodo, pero pierdes el paso de "mirar antes de reemplazar". Por eso no es lo normal.

---

## Cómo leer el registro después de una batalla

Busca la línea que empieza con `pass stats:`. Cada número es la prueba de vida de una
función distinta — si uno está en `0` toda la batalla, esa función no se activó:

| Número | Qué función demuestra |
|---|---|
| `targetOverrides` | Feature 3 — a quién le apunta cada soldado |
| `spacingRefreshes` | Feature 4 — la distancia entre combatientes |
| `fatigueEvents` | Feature 5 — el cansancio |
| `posOrders` | Feature 6 — terreno alto y refugio |
| `holdFire` / `focusSwitches` | Feature 7 — disciplina de fuego |
| `weaponBias` / `weaponSwitches` | Feature 8 — cambio de arma |

También busca las líneas `compat:` al arrancar: te dicen qué **otros mods** tocan los mismos
métodos que este (AIInfluence entre ellos).

Para ver mucho más detalle, pon `VerboseLogging = true` en el menú del juego
(Options → Mod Options → Tactical Warfare AI → 10. Debug) o en el archivo de texto.
