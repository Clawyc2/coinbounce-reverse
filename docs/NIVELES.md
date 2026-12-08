# NIVELES — Cómo funcionan (la pregunta central)

> Todo lo de este documento sale del código descompilado real (libil2cpp.so + global-metadata.dat v31,
> dump.cs de Il2CppDumper, desensamblado ARM64 de las funciones clave y el asset serializado `Levels.asset`).
> Nada inventado; cada cifra tiene su fuente citada.

## Respuesta corta

**100 niveles hardcodeados (NO procedurales, NO seed) + un bucle infinito a partir del stage 100.**
Tras terminar la lista, el juego recicla **25 niveles concretos (índices 1–25) en un orden barajado fijo**,
repitiéndolos cíclicamente para siempre. La "dificultad infinita" no viene de generar niveles nuevos, sino de
que la **meta de dinero por stage sigue creciendo linealmente** (+50.000 por stage para siempre) mientras el
layout del nivel se repite.

## Fuente de datos: el asset "Levels"

- `LevelsAsset : ScriptableObject` (menú de creación `CoinBounce/Levels`, archivo `Resources/Levels`,
  nombre interno `"Levels"`).
- Estructura (del dump.cs, TypeDefIndex 7780):

```csharp
public class LevelsAsset : ScriptableObject {
    private LevelsConfigsPayload payload;      // { List<LevelConfig> levels; List<int> loopLevels; }
    private List<PlatformPresets> platformPresets;      // 94 presets de objetos
    private List<PlatformSafePresets> platformSafePresets; // 30 presets de safe points
}
```

- Cada `LevelConfig` (TypeDefIndex 7784):

```csharp
public class LevelConfig {
    public int prefabIndex;                    // layout de plataforma base (0-9 usados)
    public int backgroundIndex;                // fondo (19 índices distintos usados: 0-8,11,13,15-18,21,23,25,28)
    public List<LevelObjectConfig> objects;    // Flippers y Booster Wheels colocados a mano
    public List<SafePointData> safePoints;     // puntos donde puede aparecer la caja fuerte (Safe)
}
public class LevelObjectConfig {
    public string name; public LevelObjectType type; // BoosterWheel=0, Flipper=1
    public float x, y, rotation, size; public bool clockwise; public float spinSpeed; public bool facingRight;
}
```

- Límites de edición del dev (`LevelObjectLimits`): escala clamp [0.5, 3.0], velocidad de giro clamp
  [30, 720] °/s, Z del plano = 0.
- **El dev tiene un editor de niveles dentro de Unity**: el tooltip de `GameManager` dice
  *"Seviye editorunden (Tools > Levels Editor) eklenen Booster Wheel / Flipper objeleri…"* — es decir,
  los niveles se diseñan a mano con una herramienta propia, no se generan.

## Números reales del asset (parseado de `unity/Levels.asset`)

| Métrica | Valor |
|---|---|
| Niveles totales (`payload.levels`) | **100** |
| Niveles con objetos (flippers/booster wheels) | 34 (57 objetos en total) |
| Safe points totales | 158 (entre 0 y 15 por nivel) |
| `platformPresets` | 94 |
| `platformSafePresets` | 30 |
| `prefabIndex` usados | 0-9 (10 layouts de plataforma) |
| `backgroundIndex` usados | 19 distintos |

`loopLevels` (tal cual está serializado, en base 1):

```
[16, 11, 6, 17, 13, 20, 4, 10, 15, 8, 26, 3, 22, 12, 14, 18, 24, 5, 7, 25, 21, 23, 19, 9, 2]
```

Son exactamente los niveles 1–25 (0-based) **barajados con un orden fijo** — el nivel 0 (el primero) no
participa en el bucle.

## El algoritmo exacto (desensamblado ARM64 de libil2cpp.so)

`GameManager.ResolveLevelIndex(int stageIndex)` — RVA `0x30503AC` (ver
`analysis/disasm-ResolveLevelIndex.txt`):

```asm
ldr   x8, [x20, #0x90]        ; this.levels  (List<LevelConfig>)
ldr   w9, [x8, #0x18]         ; levels.Count
subs  w8, w19, w9             ; stageIndex - count
b.lt  directo                 ; si stageIndex < 100 → devolver stageIndex tal cual
ldr   x0, [x20, #0x98]        ; this.loopLevels (List<int>)
ldr   w10, [x0, #0x18]        ; loopCount
cmp   w10, #1 ; b.lt fallback ; si loopCount < 1 → stageIndex % 100
sdiv  w9, w8, w10             ; (stage - 100) / 25
msub  w1, w9, w10, w8         ; resto = (stage - 100) % 25
bl    List<int>::get_Item     ; v = loopLevels[resto]
sub   w9, w0, #1              ; v - 1   (base 1 → base 0)
sub   w8, w8, #1 → clamp      ; clamp(0, levels.Count-1)
csel / csel                    ; if (v<0) v=0; if (v>99) v=99
```

Pseudocódigo C# equivalente:

```csharp
private int ResolveLevelIndex(int stageIndex) {
    var levels = this.levels;                 // 100 configs
    if (stageIndex < levels.Count)
        return stageIndex;                    // stages 0..99 → nivel 1:1
    var loop = this.loopLevels;               // 25 índices
    if (loop == null || loop.Count < 1)
        return stageIndex % levels.Count;     // fallback: módulo simple
    int v = loop[(stageIndex - levels.Count) % loop.Count] - 1;  // base 1 → 0
    if (v < 0) v = 0;
    if (v > levels.Count - 1) v = levels.Count - 1;
    return v;
}
```

**Conclusión: niveles = INFINITOS (nunca se acaba el contador de stage), pero el CONTENIDO es finito:
100 layouts únicos + reciclaje cíclico de 25 de ellos. Cero generación procedural.**

## ¿Y la dificultad? `GetCurrentStageGoal` (la meta de dinero por stage)

`EconomyState.GetCurrentStageGoal(int)` — RVA `0x3048130` (ver `analysis/disasm-GetCurrentStageGoal.txt`):

```csharp
public long GetCurrentStageGoal(int stageIndex) {
    // dentro de la lista: valor fijo
    if (baseStageGoals != null && baseStageGoals.Length > stageIndex)
        return baseStageGoals[stageIndex];
    // fuera de la lista y step >= 1: lineal
    if (stageGoalStepAfterMax >= 1 && baseStageGoals.Length > 0)
        return baseStageGoals[Length-1] + (stageIndex - (Length-1)) * stageGoalStepAfterMax;
    // step == 0: exponencial vía ComputeTieredValue(last * multiplier^(k))
    return ComputeTieredValue(baseStageGoals, stageGoalMultiplierAfterMax, stageIndex, 50000);
}
```

Valores reales serializados en `gameScene.unity` (decodificados en `analysis/game_config.json`):

- `baseStageGoals`: **100 valores, de 150.000 (stage 1) a 5.100.000 (stage 100)**, +50.000 por stage
  (curva perfectamente lineal).
- `stageGoalStepAfterMax = 50000`, `stageGoalMultiplierAfterMax = 1.01`
  → con esta build, tras el stage 100 la meta sigue **lineal**: 5.100.000 + 50.000×(stage−99), infinito.
  El modo exponencial existe pero está desactivado (step≠0 manda).
- `stageWelcomeCash`: 100 valores, 5,5,10,10,10,15… (dinero de bienvenida por stage; tras la lista,
  el patrón del stage 1 se regenera — `EconomyState.GetStageBaseWelcomeCash`).

## Override en vivo: Remote Config

El contenido de niveles **no es inmutable en el binario**: `GameManager.ApplyRemoteLevelOverrides()`
(RVA `0x304B258`) reemplaza en runtime la lista completa con la key de Firebase Remote Config
**`Levels_Configs`** (constante `GameManager.LevelsConfigsKey = "Levels_Configs"`), deserializando un
`LevelsConfigsPayload` (mismo formato: `levels` + `loopLevels`) → el dev puede retocar niveles o el bucle
sin actualizar la app. Otros 12 config keys: `Ads_Configs`, `Ad_Break_Configs`, `Economy_Configs`,
`MachineAbility_Configs`, `Market_Gem_Configs`, `Milestone_Configs`, `Pack_Configs`, `PadAbility_Configs`,
`Review_Configs`, `Safe_Configs`, `SpecialCoinAbility_Configs`, `UpgradeTree_Configs`.

El pipeline de arranque es: `GameStartupRunner` → `ConnectionGateStep` → `RemoteConfigStep` → gameplay
(y `LevelsAsset.CreateRuntimeCopy()` para trabajar sobre una copia mutable).

## Flujo de un nivel (stage) en juego

1. `TransitionToStage(stageIndex)` → `GetLevelConfig(stageIndex)` → `ResolveLevelIndex(stageIndex)`.
2. Se instancia el `environmentPrefabs[prefabIndex]` (10 plataformas base), se aplica
   `backgroundIndex` a `backgroundRenderers` + color de `backgroundCamera`.
3. Se spawnean los `objects` (BoosterWheel/Flipper) en sus x/y/rotación configuradas.
4. `SafeManager` elige un `safePoint` para la caja fuerte (si `CanRunSafe`).
5. El jugador hace crecer `stageEarnedMoney` hasta `CurrentStageGoal` → `NextLevelFlowAsync()` →
   `ShowLevelEndAsync()` (milestone final del stage + reward) → `TransitionToNextStage()`.
6. `EconomyState.ResetForNextStage()` — se aplica `stageWelcomeCash`, contadores de botones por stage.

## Ficheros fuente en este repo

- `unity/Resources-Levels.asset` — el asset serializado con los 100 niveles (YAML legible).
- `analysis/levels_analysis.json` — parse completo: cada nivel con prefabIndex, backgroundIndex,
  nº de objetos y nº de safePoints.
- `analysis/disasm-ResolveLevelIndex.txt` y `analysis/disasm-GetCurrentStageGoal.txt` — desensamblado.
- `analysis/game_config.json` — todos los arrays de balance decodificados.
- `il2cpp/dump.cs` — clases/firmas (buscar `LevelConfig`, `LevelsAsset`, `GameManager`).
