# Coin Bounce — Ingeniería inversa completa

Reverse engineering del juego Android **Coin Bounce** (`com.mobsmile.coinbounce`, dev **Mobsmile**).
Repo **privado** — assets y código son copyright del desarrollador; solo para investigación.

## Ficha técnica (todo verificado del binario)

| Campo | Valor |
|---|---|
| Nombre real | Coin Bounce |
| Paquete | `com.mobsmile.coinbounce` |
| versionName / versionCode | **1.5.0** / **99** |
| minSdk / targetSdk | **24** / **36** |
| Engine | **Unity 6000.0.77f1 (Unity 6), IL2CPP, ARM64** (metadata v31, libil2cpp.so 115 MB) |
| Distribución | XAPK: base 111 MB + split `config.arm64_v8a` 41 MB (153 MB total) |
| Género | merge-coin-bouncer idle (monedas rebotan en trampolines y pagan por rebote) |

## Hallazgos principales

1. **Niveles: 100 hardcodeados + bucle infinito.** NO hay generación procedural ni seeds. Los
   niveles son datos (`Resources/Levels.asset`, diseñados con el editor interno *"Tools > Levels
   Editor"* del dev). Al superar el stage 100, `GameManager.ResolveLevelIndex` recicla 25 niveles
   (índices 1–25) en un orden barajado fijo, cíclicamente para siempre. → `docs/NIVELES.md`
   (incluye el algoritmo desensamblado ARM64 y el pseudocódigo exacto).
2. **Dificultad infinita por economía, no por diseño**: la meta de dinero por stage va de 150.000
   (stage 1) a 5.100.000 (stage 100) en curva lineal (+50.000/stage) y sigue +50.000/stage para
   siempre tras el bucle. Los precios crecen ×1.3 (coins/merges), ×2.25 (pads), ×1.25 (enhances).
3. **Todo el balance es overrideable en vivo** vía Firebase Remote Config (13 claves `*_Configs`,
   incluida `Levels_Configs` que reemplaza la lista completa de niveles y el bucle).
4. **El dev es turco** (Mobsmile): tooltips y warnings del código en turco; framework propio
   `Mobsmile.*` (DebKit) sobre Unity 6 + UniTask + DOTween + BetterUI.
5. **Monetización agresiva multi-red**: AppLovin MAX mediando Pangle/ByteDance + Meta AN + AdMob +
   Moloco; banner/interstitial **gated por stage**; rewarded integrados en el gameplay (botones
   free de AddCoin/Merge/AddPad); AdBreaks con reward; 19 SKUs IAP ($0.99–$79.99) incluidos 7
   "cartas" directas a $2.99. → `docs/MONETIZACION.md`
6. **Física de rebote propia** con 4 sistemas anti-atasco (stuck nudge, pile loosening, crowd
   dispersal, respawn a máquina) y escalada de velocidad por rebote consecutivo. 10 tiers de
   moneda, 6 special coins, 8 máquinas, 4 modos de pad. → `docs/MECANICAS-FUNCIONES.md`
7. **Guardado**: PlayerPrefs JSON (`CoinGame_SaveData` + backup) con snapshot físico completo
   (posición+velocidad de cada moneda).

## Documentación

- `docs/NIVELES.md` — **la pregunta central**: ¿ilimitados? ¿procedurales? algoritmo exacto.
- `docs/MECANICAS-FUNCIONES.md` — física, monedas, máquinas, pads, cartas, upgrades, tutorial, save.
- `docs/ARQUITECTURA.md` — engine, stack, flujo, herramientas, estructura del repo.
- `docs/MONETIZACION.md` — ads/IAP/economía con precios y SKUs literales.

## Contenido del repo

- `apk/` — APKs originales (el base 111 MB va *split* en 2 partes por el límite de 100 MB de
  GitHub: `cat base.apk.part-* > base.apk` para reconstruir) + SHA256 + manifest del XAPK.
- `manifest/AndroidManifest.xml` — decodificado con apktool.
- `il2cpp/dump.cs` — 17.757 clases del juego y SDKs (firmas + offsets RVA) extraídas con
  Il2CppDumper; `il2cpp/stringliteral.json` — todos los strings del juego.
- `unity/` — `Resources-Levels.asset` (los 100 niveles serializados), `gameScene.unity` (toda la
  configuración de gameplay), `Scripts-Assembly-CSharp/` (stubs C# con campos/constantes reales).
- `analysis/` — `levels_analysis.json` (estadística por nivel + loopLevels), `game_config.json`
  (arrays de balance decodificados), `mecanicas_raw.txt` (todos los campos de las 50 clases clave),
  `disasm-*.txt` (desensamblado ARM64 de las funciones de niveles).
- `java/` — salida jadx de `com.mobsmile.*` (el DEX es puro glue de SDKs).

## Verificación de descarga

`sha256sum -c apk/sha256sums.txt` tras reconstruir el base.apk.

---
*Análisis generado con: apkeep (apk-pure), apktool 3.0.3, jadx, Il2CppDumper 6.7.46, AssetRipper
(headless web API + Cpp2IL), capstone (desensamblado ARM64 dirigido). Sin ejecutar el juego.*
