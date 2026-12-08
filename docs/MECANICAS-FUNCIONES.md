# MECÁNICAS Y FUNCIONES — Coin Bounce

Fuente: stubs C# de Assembly-CSharp exportados por AssetRipper (campos+constantes+firmas reales),
`il2cpp/dump.cs` (17.757 clases) y `analysis/mecanicas_raw.txt` (extracción completa de campos).
Los tooltips del dev están en turco; se traducen aquí. La escena `unity/gameScene.unity` trae los
valores serializados de cada parámetro.

## Género y loop

**Merge-coin-bouncer idle**: una máquina suelta monedas físicas que caen y rebotan en trampolines
(pads); cada rebote en un pad **genera dinero** proporcional al tier de la moneda; juntando 2 monedas
del mismo tier se hace **merge** a un tier superior (máx. tier 10). El dinero llena la meta del stage
(150K→∞), al completarla se pasa de nivel. Meta-africanación con cartas (máquinas/modos de pad/
monedas especiales), packs, milestones y árbol de upgrades.

## Física del rebote (Coin.cs — campos reales)

```csharp
public class Coin : MonoBehaviour {
    public const int MaxTier = 10;                 // 10 tiers de moneda
    public static readonly List<Coin> ActiveCoins; // registro global
    public int level; public int baseIncome;       // tier e ingreso base
    // Gravedad
    public float baseGravityScale, fallGravityMultiplier;   // gravedad extra al caer
    public float maxDepenetrationVelocity;         // vel. máx. al separar monedas solapadas
    // Trampolín (pad)
    public float basePadBounceSpeed;                // vel. de rebote inicial en pad
    public float maxPadBounceSpeed;                 // tope del rebote
    public float speedIncreasePerBounce;            // +vel por rebote consecutivo (¡escalada!)
    public float wallBounceSpeed, minSpeed;
    private float wallBounceDamping;                // amortiguación en paredes (0..1)
    private float maxWallBounceSpeed, minWallBounceAway;
    // Reposo en pad: si la moneda se queda quieta sobre el pad, se relanza
    private float padRestSpeed, padRestTime;
    // Moneda bajo el pad: si queda atrapada debajo, se devuelve a la máquina
    private float underPadNormalY, underPadLimit, underPadTimer;
    // Spin 3D visual
    public float spinTorqueOnBounce, horizontalSpinFactor, maxAngularVelocity, angularDamping;
    // Anti-atasco (stuck): radio, umbral de tiempo, nudge y respawn a máquina
    private bool enableStuckCheck; private float stuckTimeThreshold, stuckRadius,
        stuckNudgeSpeed, stuckRespawnTime;
    // "Pile loosening": empujoncitos a monedas lentas apiladas
    private bool enablePileLoosening; private float pileLooseSpeed, pileLooseInterval,
        pileLooseNudgeSpeed, pileLooseSideways;
    // "Crowd dispersal": si N monedas en radio R, se empujan hacia fuera (anti-montón)
    private bool enableCrowdDispersal; private int crowdThreshold; private float crowdRadius,
        crowdScanInterval, crowdMaxSpeed, crowdDisperseSpeed, crowdRespawnTime;
    // Payout: cooldown entre pagos del mismo coin
    private float payoutCooldown, lastPayoutTime, currentPadSpeed;
}
```

Métodos clave: `HandlePadHit()` (rebote + `speedIncreasePerBounce`), `DampWallBounce()`,
`TryPadRestBounce()`, `CheckIfStuck()/NudgeStuckCoin()`, `LoosenPileIfCrowded()/DisperseIfCrowded()`,
`CalculateIncomeForLevel(lvl)`, `GetIncome()`, `OnPadPayout(pad, income)`, `OnRespawn()`,
`SendBackToMachine()`. El dev diseñó la física para que las monedas **nunca se atasquen** (4 sistemas
de rescate: nudge, pile loosening, crowd dispersal y respawn a máquina).

## Monedas especiales (SpecialCoin : Coin, equipables como cartas)

Aura visual + estado serializable (`GetMechanicState/LoadMechanicState` → se guarda en SaveData):

| Moneda | Mecánica (métodos reales) |
|---|---|
| `BouncerCoin` | `GetIncome()` multiplicado y `OnPadPayout` alterado — rebotes más lucrativos |
| `ClimberCoin` | sube de tier sola con el tiempo: `Routine_LevelUpAfterDelay()`, `GetMaxClimbTier()`, hitstop al subir (`hitStopDuration/TimeScale`), VFX+audio |
| `MidasCoin` | sube el tier de OTRAS monedas al tocarlas (`perCoinUpgradeCooldown`, `coinLevelUpVfxPrefab`, punch-scale) |
| `PinataCoin` | al golpearse suelta monedas scatter (mismo impulso que `mergeSpecialCoinScatterForce = 6`) |
| `PulseCoin` | pulso periódico (`GetPulseInterval`) que empuja/transforma monedas cercanas |
| `TideCoin` | efecto de marea por duración (`GetDurationTotal`) |

Config por nivel de carta: `GetN()`, `GetK()`, `GetClimberSpawnBonus()`, `GetLevelValue<T>(list, fallback)`
— listas per-level (nivel de carta 1..N) con override remoto (`SpecialCoinAbility_Configs`).

## Máquinas (8 equipables, MachineManager + MachineVisual)

`machinesRoot` — tooltip del dev: *"las 8 máquinas están pre-colocadas como hijos de 'Machines'"*.
`MachineManager` activa el visual de la máquina equipada (carta `MachineCardData`) y expone:
`OnCoinSpawned`, `OnSpecialCoinSpawned`, `OnMergePerformed`, `HasPendingFreeMerge/ConsumeFreeMerge`,
`ResolveAddCoinBonusCount`, `GetActiveSpawnOrigin()`.

| Máquina (visual) | Mecánica (deducida de MachineManager + SaveData counters) |
|---|---|
| `NormalMachineVisual` | máquina base sin extra |
| `MinterMachineVisual` | produce moneda extra cada N (`machineMinterCoinCounter`) |
| `DripMachineVisual` | goteo temporal de monedas (`machineDripTimer`, `BeltCoin`) |
| `EchoMachineVisual` | eco de merges (`machineEchoMergeCounter`) |
| `TwinMachineVisual` | bonus en AddCoin (`machineTwinAddCoinCounter`, `SpawnDuetDuplicate()`) |
| `DuetMachineVisual` | duplica monedas (duet) |
| `FountainMachineVisual` | fuente de monedas |
| `RefineryMachineVisual` | merge especial: `CompleteRefineryMerge()`, `machineRefineryPairTimer/MergeTimer` |
| `BargainMachineVisual` | merge gratis periódico (`machineBargainFreeMergePending`) |

`GameManager.SpawnMachineCoins(count)`, `SpawnMachineAddCoinBonus()`, `SpawnDuetDuplicate()`.

## Pads (trampolines) y modos de pad

- Botones de economía: **AddCoin / Merge / AddPad / Enhance** (precios en `MONETIZACION.md`).
- `PadModeManager` (singleton) aplica el modo equipado (carta `PadModeData`):
  - **Crown/Golden pad**: `MinPadsForCrown=2`, `SelectNewGoldenPad()`, `PlayCrownTransfer()`,
    `goldenPadIndex/goldenTimer` (pad dorado rotante con multiplicador).
  - **Fresh** (`freshRemainingHits`) y **Surge** (`surgeRemainingHits`): buff por nº de golpes.
  - **Levy**: `ApplyLevyDiscount(rawCost)` descuenta % acumulado en compras de pads
    (`levyAccumulatedDiscountPercent`, `padModeLevyDiscount` en SaveData).
  - `ComputePadModeMultiplier(BouncePad)`, `NotifyGlobalAscension()`, `NotifyPadAdded/Enhanced/PurchaseMade()`.
- `Platform` (10 prefabs, `environmentPrefabs`), `BouncePad`, `Flipper` (fase de pivote en local Z,
  ignora monedas recién lanzadas), `BoosterWheel` (rueda giratoria: `launchSpeed`, `outwardBlend`
  tangencial, `spinTorque`, cooldown de hit), `PadGatedBarrier` (barrera que se abre por pad),
  `CoinBarrier` (barrera **one-way**: la moneda pasa por abajo pero no cae desde arriba;
  `SetOneWay`, `enterMargin`, VFX escalado a ancho).

## Safe (caja fuerte) y otros objetos de nivel

`SafeManager`/`Safe` (`CanRunSafe` cuando el stage lo permite): caja con `safeRemainingHits`
(golpes para abrir), `safePointIndex` (uno de los `safePoints` del nivel), animación de puerta
(`doorOpenAngleY`, `moveToCenterDuration`), entrega `SafeRewardEntry` con VFX.
`GemDeliveryReceiver` — las gemas "vuelan" al HUD. `CoinRain` (lluvia de monedas con `Variant`+`Drop`),
`PolygonOrbit`, `HitStopManager` (time-scale dramático en merges), `MergeCameraZoom`, `MergeFx`.

## Cartas, packs y colección

- `BaseCardData` → `MachineCardData`, `PadModeData`, `SpecialCoinData` (id + listas per-level).
- `PackConfig` (ScriptableObject) + `PackRemoteConfigEntry` (`Pack_Configs`): packs con slots
  `PackCardSlot`, `RarityDropRule` (drop por rareza), `ScriptedPackOpen` (aperturas guionizadas —
  el tutorial regala una carta concreta), `PackOpenCountEntry` (contador anti-duplicado en save).
- `PackManager` (botones + compra), `PackOpenPopupUI` (reveal secuencial), `CardInventoryManager`,
  `EquipmentManager` (equipar machine/padMode/specialCoin slots), `CardDetailPopupUI`
  (equipar/subir nivel de carta con `card_upgrade`), `CollectionPanelUI`.

## Progresión

- **Milestones** (`MilestoneConfigsPayload`, `Milestone_Configs`): `MilestoneData` agrupados en
  `StageMilestoneGroup` — recompensas a % del stage (25/50/75/100%); barra
  `MilestoneProgressBar.GrantQueueRoutine`, guardadas en `claimedMilestoneIndices`.
- **Upgrade tree** (`UpgradeTreeAsset`/`UpgradeDefinitionCatalog`/`UpgradeTreeController`): árbol por
  ramas (`BranchGroup`, `UpgradeNodeData`), nodos desbloqueables con `upgrade_point` (tercera divisa),
  guardados en `unlockedUpgradeNodeIds`. Override remoto `UpgradeTree_Configs`.
- **StatManager**: stats aditivas (`StatAddon`) — los upgrades de cartas/máquinas alimentan stats
  (ej. `statType` en rewards de packs).
- **Level end**: `LevelEndPanelUI` muestra el último milestone al 100% + botón Next Level
  (`NextLevelFlowAsync`), `GrantLevelEndRewardAsync(RewardItem, flyOrigin)`.

## Tutorial, guardado y sistema

- `TutorialManager` con secuencias (`TutorialSequence`, `TutorialStep`, corrutinas
  `RunSequence/RunStep/WaitForStepCompletion`), `TutorialEvents/Targets/Freebies`
  (regalos scripted: `Tutorial_RewardedCard_{0}`, `TutorialFreebies`).
- **Guardado**: `GameSaveService` → **PlayerPrefs** con keys `"CoinGame_SaveData"` y
  `"CoinGame_SaveData_Backup"` (backup+`TryParse` doble lectura). Estructura completa `SaveData`:
  stage/level actuales, money/gems/upgradePoints, contadores de botones, `coinLevels` (tier de cada
  moneda activa), `coinEntries` (posiciones+velocidades — snapshot físico:
  `TryGetPhysicsSnapshot/RestorePhysicsSnapshot`), `padLevels`, cartas/equipamiento, estado de
  máquinas (counters/timers), milestones claimados, pack counts, safe, speed buff. Se guarda en
  `OnApplicationPause/Quit/Focus` y tras cada acción de economía.
- Cheats de dev (`DEV_MODE` compile symbol): `GameCheats` → `AdsCheats`, `CurrencyCheats`,
  `LevelCheats` (`DebugNextLevel/PreviousLevel/GoToStage/IncreaseProgress`), `SaveCheats`,
  `SpecialCoinCheats`, `SpeedCheats`, `UpgradeTreeCheats`, `DebugSpawnSpecialCoin`, `DebugDeleteSave`.
- Otros: `AudioManager` (SoundEntry), `Haptics`, `FrameRateSelector`, `ConnectivityPauseGuard`,
  `AppSuspendGuard`, `ScreenSleepGuard`, `CurrencyAnimation/Formatter`, `FloatingText`,
  `TabManager`, `RateUsTrigger`, `RewardManager/RewardPopupManager`, `BoosterWheel`, `CoinRain`.
- Analytics de juego: `CoinBounceAnalyticsPlacements` + `Mobsmile.Analytics.Progression`
  (eventos `level_start/level_end/level_up/stage_complete/stage_group/...`).

## Patrón de diseño (pregunta de Luis)

- **Singletons con `Instance`** estático: GameManager, MachineManager, PadModeManager, PoolManager,
  PopupManager, CoinTierStyle… (servicios de escena única).
- **Data-driven**: toda la configuración en ScriptableObjects (`LevelsAsset`, `CoinData`,
  `PackConfig`, `UpgradeTreeAsset`, `BackgroundsAsset`, `SafeConfigAsset`, `MarketGemConfigsPayload`)
  con **capa de override JSON por Remote Config** (`RemoteConfigObject` + `*RemoteConfigData`).
- **Eventos C# y callbacks** (ej. `GameManager.OnGemsChanged`, `OnRewardedReadyChanged`).
- **UniTask** (Cysharp) para async sin allocaciones, **DOTween** para tweening, `GameplayTweenPause`.
- **Object pooling** (`PoolManager`, `PrewarmItem`, `PoolReturner`).
- **Startup pipeline por pasos**: `GameStartupRunner` (lista de `StartupStep`:
  `ConnectionGateStep` → `RemoteConfigStep`).
- **MVC-lite para UI**: `*UI : MonoBehaviour` (Hud, paneles, popups) leen de Managers.
