using UnityEngine;
using UnityEngine.UI;

public class CoinRain : MonoBehaviour
{
	private class Variant
	{
		public GameObject root;

		public Renderer[] renderers;
	}

	private class Drop
	{
		public Transform pivot;

		public Variant[] variants;

		public Variant active;

		public bool alive;

		public float x;

		public float y;

		public float z;

		public float size;

		public float speed;

		public float spin;

		public float spinSpeed;

		public float tumblePhase;

		public float tumbleSpeed;

		public float drift;

		public float driftPhase;
	}

	private const float WorldHalfHeight = 5f;

	private const float NearZ = 1f;

	private const float FarZ = 20f;

	private CoinRainSettings cfg;

	private GameObject worldRoot;

	private Camera cam;

	private RenderTexture rt;

	private Drop[] drops;

	private MaterialPropertyBlock block;

	private float halfWidth;

	private float time;

	private float spawnAccumulator;

	public static CoinRain Spawn(RectTransform parent, GameObject coinPrefab, CoinRainSettings settings, Transform behind = null)
	{
		return null;
	}

	private static void FitToCanvas(RectTransform rect, RectTransform host)
	{
	}

	private bool Build(RawImage image, GameObject[] models)
	{
		return false;
	}

	private Variant CreateVariant(GameObject source, Transform pivot, int layer)
	{
		return null;
	}

	private void Update()
	{
	}

	private Drop FindFree()
	{
		return null;
	}

	private void Respawn(Drop d)
	{
	}

	private void Apply(Drop d)
	{
	}

	private static int FindFreeLayer()
	{
		return 0;
	}

	private static void SetLayer(GameObject go, int layer)
	{
	}

	private void OnDestroy()
	{
	}
}
