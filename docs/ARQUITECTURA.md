# ARQUITECTURA — Coin Bounce

## Stack técnico (verificado del binario)

| Capa | Dato |
|---|---|
| Paquete | `com.mobsmile.coinbounce` (dev: **Mobsmile**, estudio turco — tooltips/comments del código en turco) |
| Versión | versionName **1.5.0**, versionCode **99** (manifest.json del XAPK) |
| Sdks | minSdk **24** (Android 7.0), targetSdk **36** (Android 16), compileSdk 36 |
| Engine | **Unity 6000.0.77f1 (Unity 6), IL2CPP**, scripting backend IL2CPP, ARM64-only |
| Entrega | XAPK (base APK 111 MB + split `config.arm64_v8a` 41 MB) |
| Código nativo | `libil2cpp.so` **115 MB** (toda la lógica C#→C++), sección ELF `il2cpp` de 55 MB |
| Metadatos | `assets/bin/Data/Managed/Metadata/global-metadata.dat` (16 MB, **versión 31** = Unity 6) |
| Datos | `data.unity3d` (32 MB UnityFS), `resources.resource`, `sharedassets1.resource` |
| Escena única | `gameScene.unity` (257.676 líneas YAML exportado) |
| DEX | 7 archivos classes.dex = **26.312 clases Java** — SOLO glue de SDKs (Unity player, MAX, Firebase, Adjust, FB, GameAnalytics, Pangle, Moloco). Cero lógica de juego en Java. |
| Burst | `lib_burst_generated.so` (Unity Burst compiler para hot paths) |
| Firma | `stamp-cert-sha256` + v2/v3 (firma de distribución ≠ firma Play, estándar en APKs redistribuidos) |

## Dónde vive cada cosa

```
XAPK (contenedor ZIP)
├── com.mobsmile.coinbounce.apk (base)
│   ├── assets/bin/Data/            ← datos Unity (data.unity3d, global-metadata.dat)
│   ├── classes*.dex (x7)           ← glue SDKs Android
│   └── AndroidManifest.xml, resources.arsc, res/
└── config.arm64_v8a.apk (split)
    └── lib/arm64-v8a/              ← libunity.so, libil2cpp.so (115MB), lib_burst_generated.so,
                                      libs de Firebase C++, Pangle (pgl*), apminsight, AppLovin, …
```

- **Lógica del juego (100%)**: C# → IL2CPP dentro de `libil2cpp.so`. Recuperada con
  Il2CppDumper v6.7.46 (dump.cs con 17.757 clases) + AssetRipper (stubs C# con campos
  serializados de Assembly-CSharp, 333 archivos).
- **Datos de balance**: serializados en la escena (`gameScene.unity`) y ScriptableObjects
  (`Resources/Levels.asset`, packs, upgrades), overrideables por Firebase Remote Config.
- **Java/Kotlin (jadx)**: `com.mobsmile.*` es mínimo glue; lo demás son SDKs de terceros.

## Frameworks y libs C# (del dump.cs — namespaces presentes)

Unity (UGS core 1.18.0, Purchasing 5.4.3, InputSystem, URP/RenderGraph, TextMeshPro, U2D),
**UniTask** (Cysharp, 369 clases), **DOTween** (+Pro), Newtonsoft.Json, TheraBytes.BetterUi,
Abiogenesis3d (UPixelator), Gamekit3D, GameAnalytics SDK, Adjust SDK, Facebook Unity SDK,
Firebase (App/Analytics/Crashlytics/RemoteConfig/Installations), AppLovin MAX, y el framework
propio del dev: **Mobsmile.*** (Ads, IAP, Analytics×5 sinks, Adjust, AppLovin, Facebook, Firebase,
RemoteConfig, GameAnalytics, Notifications, Clocks, Connectivity, Core, DebKit+Integration,
Inventory, Settings…).

## Flujo de arranque

```
UnityPlayerActivity (Java)
  → Unity player init (libunity.so + libil2cpp.so, metadata v31)
  → GameBridges (GameStartupRunner)
      → ConnectionGateStep   (conectividad)
      → RemoteConfigStep     (Firebase RC fetch: 13 claves *_Configs)
  → gameScene.unity
      → GameManager.Awake()  (singleton; LevelsAsset.CreateRuntimeCopy())
      → ApplyRemoteEconomyOverrides() / ApplyRemoteLevelOverrides()
      → Start(): LoadGame() (PlayerPrefs "CoinGame_SaveData" + backup) o SaveData nuevo
      → BeginGameplay() → SpawnStartingCoins() → loop de juego
```

## Persistencia

- **PlayerPrefs** (JSON serializado de `SaveData`), clave `CoinGame_SaveData`, con backup
  `CoinGame_SaveData_Backup` y `SaveDiagnostics` (chequeo de salud del save, `SaveCheats`).
- El save incluye snapshot físico de monedas (posición+velocidad+angular) para restaurar la
  partida exacta. Guardado en pause/quit/focus y tras acciones económicas.

## Herramientas usadas en este análisis (reproducibles)

1. `apkeep -a com.mobsmile.coinbounce -d apk-pure` → XAPK.
2. unzip XAPK → base APK + split; unzip base → raw.
3. `apktool d` → manifest legible (manifest/AndroidManifest.xml).
4. `jadx` → sources/ (Java).
5. `Il2CppDumper` (libil2cpp.so + global-metadata.dat) → `il2cpp/dump.cs`, DummyDll.
6. `AssetRipper --headless` (web API, LoadFolder apk_full) → `unity/` (escena + ScriptableObjects
   en YAML + stubs C#).
7. capstone ARM64 → desensamblado dirigido de `ResolveLevelIndex`/`GetCurrentStageGoal`
   (`analysis/disasm-*.txt`).

## Estructura de este repo

```
README.md
docs/                     ← análisis (NIVELES, MECANICAS-FUNCIONES, ARQUITECTURA, MONETIZACION)
apk/                      ← base.apk (split por límite de 100MB de GitHub) + split arm64 + hashes
manifest/                 ← AndroidManifest.xml decodificado (apktool)
il2cpp/                   ← dump.cs (clases/firmas del IL2CPP) + stringliteral.json
unity/                    ← Levels.asset, gameScene.unity, stubs C# de Assembly-CSharp
analysis/                 ← JSONs decodificados + desensamblados + mecanicas_raw.txt
java/                     ← jadx output del paquete com.mobsmile (glue Java)
```

Smali (apktool_out/smali*, ~regenerable) y el export completo de AssetRipper (197 MB, texturas
incluidas) NO van al repo por tamaño; todo lo analítico queda en `analysis/` y `unity/`.
