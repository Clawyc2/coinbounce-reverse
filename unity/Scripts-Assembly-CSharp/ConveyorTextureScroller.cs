using UnityEngine;

[DisallowMultipleComponent]
public class ConveyorTextureScroller : MonoBehaviour
{
	private static readonly int BaseMapSt;

	private static readonly int MainTexSt;

	[Header("Hedef")]
	[Tooltip("Conveyor materyalini kullanan renderer. Bos birakilirsa bu objedeki Renderer kullanilir.")]
	[SerializeField]
	private Renderer targetRenderer;

	[Tooltip("Renderer'in kacinci material slot'u conveyor materyali (0 tabanli).")]
	[SerializeField]
	private int materialIndex;

	[Header("Hareket")]
	[Tooltip("Saniyede UV birimi cinsinden kayma. (1, 0) = saniyede bir tam texture boyu saga.")]
	[SerializeField]
	private Vector2 scrollSpeed;

	[Header("Tiling")]
	[SerializeField]
	private Vector2 tiling;

	[Tooltip("Baslangic offset'i.")]
	[SerializeField]
	private Vector2 startOffset;

	private MaterialPropertyBlock block;

	private Vector2 offset;

	public Vector2 ScrollSpeed
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector2 Tiling
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void Apply()
	{
	}
}
