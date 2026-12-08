using System.Collections.Generic;
using UnityEngine;

public abstract class SpecialCoin : Coin
{
	protected SpecialCoinData data;

	protected int cardLevel;

	protected int padHitCount;

	protected bool isFreshSpawn;

	[Header("Despawn (Feel)")]
	[SerializeField]
	private GameObject despawnVfxPrefab;

	[Header("Identity (Aura)")]
	[Tooltip("Special coin'in her zaman gorunen renkli parlama halesi + yukari suzulen kivilcimlar (normal coin'lerden ayirt etmek icin).")]
	[SerializeField]
	private bool showAura;

	[Tooltip("Hale capi (dunya birimi).")]
	[SerializeField]
	private float auraSize;

	[SerializeField]
	private float auraPulseSpeed;

	[SerializeField]
	private float auraPulseAmount;

	[Range(0f, 1f)]
	[SerializeField]
	private float auraAlpha;

	[Tooltip("Saniyede kivilcim sayisi (0 = yok).")]
	[SerializeField]
	private float sparklesPerSecond;

	private Transform aura;

	private SpriteRenderer auraRenderer;

	private float sparkleTimer;

	private static Material fxMaterial;

	private static Sprite glowSprite;

	protected const int FxSortingOrder = 500;

	public bool isDespawning { get; private set; }

	protected virtual Color AuraColor => default;

	protected static Material FxMaterial => null;

	protected static Sprite GlowSprite => null;

	private void LateUpdate()
	{
	}

	private void EnsureAura()
	{
	}

	private void SpawnSparkle(Color auraColor)
	{
	}

	protected static Vector3 FxPosition(Vector3 world)
	{
		return default;
	}

	public void InitializeSpecialCoin(SpecialCoinData specialData, int level, bool isFreshSpawn = true)
	{
	}

	protected virtual void OnSpecialInitialized()
	{
	}

	public string GetCardId()
	{
		return null;
	}

	public int GetCardLevel()
	{
		return 0;
	}

	public virtual List<float> GetMechanicState()
	{
		return null;
	}

	public void LoadMechanicState(List<float> state)
	{
	}

	protected virtual void ApplyMechanicState(List<float> state)
	{
	}

	protected virtual void OnStateRestored()
	{
	}

	protected int GetN()
	{
		return 0;
	}

	protected int GetK()
	{
		return 0;
	}

	protected float GetPulseInterval()
	{
		return 0f;
	}

	protected float GetDurationTotal()
	{
		return 0f;
	}

	protected int GetClimberSpawnBonus()
	{
		return 0;
	}

	private T GetLevelValue<T>(List<T> list, T fallback)
	{
		return default;
	}

	protected void Despawn()
	{
	}
}
