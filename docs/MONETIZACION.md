# MONETIZACIÓN — Coin Bounce

Fuente: `gameScene.unity` (configs serializadas de `MarketController`), `MarketController.cs`,
`AdsSettings.cs`, string literals de metadata y `Mobsmile.*` del dump.cs. Precios/IDs literales.

## Monedas (economía interna)

| Divisa | Uso |
|---|---|
| `money` | soft: ingresos por rebotes de coins; llena la meta del stage; paga AddCoin/Merge/AddPad/Enhance |
| `gem` | hard: compra de slots de coin, packs de cartas, (regalada por milestones/safe/IAP) |
| `upgrade_point` | árbol de upgrades (se gana en milestones/level end) |

Curvas de precios (serializadas, `analysis/game_config.json`):
- `addCoinPrices`: 50 valores [5, 10, 15, …, 700.000] y luego **×1.3** por compra adicional
  (`addCoinPriceMultiplier = 1.3`).
- `mergePrices`: 50 valores [20 … 1.900.000], luego ×1.3.
- `addPadPrices`: 10 valores [1.000, 2.300, 5.100, 11.000, 26.000, 58.000, 130.000, 290.000,
  660.000, 1.500.000], luego **×2.25** (`addPadPriceMultiplier = 2.25`).
- Enhance pad: `enhanceStartMultiplier = 1.6` (primer enhance = siguiente precio AddPad ×1.6),
  luego `enhancePriceMultiplier = 1.25` por enhance.
- **`stageButtonPrices`**: listas de precios POR STAGE (100 stages × addCoin/merge/addPad
  personalizadas; tras la lista se regeneran con el patrón del stage 1 — `StagePriceRule`).
- `stageWelcomeCash` (100 stages): 5, 5, 10, 10, 10, 15, … money gratis al empezar stage.
- `slotGemPrices` = **[0, 400, 800]** gems por slot de moneda adicional (3º gratis→400→800).
- `FreeCoinAdRewardCount = 3` (monedas por rewarded de AddCoin free), income tracking con
  `IncomeWindowSeconds = 60` (`RecentIncomePerSecond` para heatmaps de dificultad).

## IAP (Unity Purchasing 5.4.3 + Google Play Billing)

Catálogo serializado en la escena (`gemPackConfigs`, `noAdsProductConfigs`, `bundleConfigs`,
`cardIapConfigs`) — SKUs reales:

| SKU | Contenido | Precio |
|---|---|---|
| `gem_1` | 50 gems | $0.99 |
| `gem_2` | 250 gems | $4.99 |
| `gem_3` | 500 gems | $9.99 |
| `gem_4` | 1000 gems | $19.99 |
| `gem_5` | 2500 gems | $49.99 |
| `gem_6` | 4000 gems | $79.99 |
| `remove_ads` | quitar anuncios | $4.99 |
| `remove_ads_bundle` | no-ads pack | $6.99 |
| `bundle_1` | 3× machine_drip + 3× coin_tide + 100 gems | $9.99 |
| `bundle_2` | 10× machine_refinery + 10× pad_lucky + 250 gems | $29.99 |
| `bundle_3` | 25× pad_crown + 25× pad_surge + 25× pad_fresh + 200 gems | $18.99 |
| `bundle_4` | 20× coin_midas + … | $59.99 |
| `card_tide` | carta SpecialCoin Tide | $2.99 |
| `card_drip` | carta Machine Drip | $2.99 |
| `card_levy` | carta PadMode Levy | $2.99 |
| `card_refinery` | carta Machine Refinery | $2.99 |
| `card_fountain` | carta Machine Fountain | $2.99 |
| `card_lucky` | carta PadMode Lucky | $2.99 |
| `card_midas` | carta SpecialCoin Midas | $2.99 |

Precios de gemas overrideables por Remote Config (`Market_Gem_Configs` → `MarketGemRemoteConfigData`).
Validación: `UnityEngine.Purchasing.Security` (receipt validation obfuscator incluido).

## Ads — AppLovin MAX (mediación) + redes

- **MAX SDK** como mediation (strings: "Interstitial: MAX refused Show (placement …)",
  `LoadInterstitialAd/ShowInterstitialAd`, banner MREC/adaptive, rewarded con
  `OnRewardedAdReceivedRewardEvent`, `OnRewardedAdRevenuePaidEvent` — ad revenue postbacks).
- **Redes en el contenedor** (lib/*/ + namespaces del DEX): Pangle/ByteDance (`libpglarmor.so`,
  `libbuffer_pgl.so`, `libfile_lock_pgl.so`, `libtt_ugen_layout.so` — pgl = Pangle), Meta Audience
  Network (`audience_network/`, `iads`), AdMob/Google (play-services-ads), Moloco
  (`com.moloco.sdk…`), apminsight (ApmInsight de ByteDance), AppLovin native crash reporter.
- Formatos (AdsSettings.cs, campos reales): `bannerEnabled` + `bannerFirstStage`,
  `interstitialEnabled` + `interstitialFirstStage`, `firstIntervalSeconds`, `intervalSeconds`,
  `resetAfterRewarded` + `intervalAfterRewardedSeconds`, `minIntervalAfterAttemptStartSeconds`,
  `minIntervalAfterLaunchSeconds` → **los anuncios se activan por stage** (soft gate), con
  frecuencia controlada y reset tras rewarded. Todo overrideable por `Ads_Configs`.
- **AdBreakManager** (`Ad_Break_Configs`): pausas publicitarias integradas con reward propio
  (`adBreakRewardIndex` en SaveData — secuencia de recompensas), UI `AdBreakUI`.
- **Rewarded integrados en gameplay** (`AreAdFeaturesUnlocked`, `AreRewardedButtonsAllowed`,
  `FeatureUnlockStageIndex = 1`): botones "free" de AddCoin (`OnAddCoinFreeClicked` → 3 coins),
  Merge (`OnMergeFreeClicked`) y AddPad (`OnAddPadFreeClicked`).
- **RemoveAds** compra IAP (`RemoveAdsPopupUI`, `MarketController.NoAdsProductConfig`) — desactiva
  banner/interstitial pero NO los rewarded (patrón estándar).

## Remote Config (Firebase) — 13 claves

`Ads_Configs`, `Ad_Break_Configs`, `Economy_Configs`, `Levels_Configs`, `MachineAbility_Configs`,
`Market_Gem_Configs`, `Milestone_Configs`, `Pack_Configs`, `PadAbility_Configs`, `Review_Configs`,
`Safe_Configs`, `SpecialCoinAbility_Configs`, `UpgradeTree_Configs` → el dev puede re-balancear
el juego entero sin release (economía, niveles, drops de cartas, ads, milestones).

## Analytics / attribution (stack completo)

- **Firebase** Analytics + Crashlytics + Remote Config + Installations (C++ SDK 13.17.0 en lib/)
- **Adjust** (sdk + `Mobsmile.Adjust`, eventos con `AdjustLogLevel`)
- **Facebook SDK** (App ID `fb2117651392509573`, client token en manifest, `AutoLogAppEvents=true`)
- **GameAnalytics** (`GameAnalyticsSDK`, `Mobsmile.GameAnalytics`)
- **Unity Gaming Services** (UGS core 1.18.0 + Purchasing 5.4.3, `UnityServicesProjectConfiguration.json`)
- Framework propio `Mobsmile.Analytics` (86 clases: wrappers + `Progression` con eventos de nivel,
  sinks `Adjust/Facebook/Firebase/GameAnalytics`), `Mobsmile.IAP` (60 clases), `Mobsmile.Ads` (27),
  `Mobsmile.Notifications` (36 — push), `Mobsmile.Firebase.RemoteConfig`.
- Review in-app: Google Play Review (`review.properties`, `ReviewSettings`/`ReviewModeConfig` +
  `RateUsTrigger`).

## Permisos relevantes del manifest (monetización/identificación)

`INTERNET`, `ACCESS_NETWORK_STATE`, `ACCESS_WIFI_STATE`, `AD_ID`, `ADSERVICES_*` (Privacy Sandbox
attribution/ad id/custom audiences/topics), `com.amazon.privacypass.ATTEST`, `VIBRATE`, `WAKE_LOCK`,
`FOREGROUND_SERVICE`, `BIND_GET_INSTALL_REFERRER_SERVICE` (Adjust install referrer),
`com.android.vending.BILLING`, `CHECK_LICENSE` (Play licensing).
