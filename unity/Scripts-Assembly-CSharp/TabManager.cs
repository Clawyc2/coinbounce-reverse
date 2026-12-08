using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class TabManager : MonoBehaviour
{
	public enum Tab
	{
		Shop = 0,
		Upgrades = 1,
		Play = 2,
		Collection = 3,
		ComingSoon = 4
	}

	[Serializable]
	public class TabLockConfig
	{
		public Tab tab;

		[Tooltip("0 tabanli stage index. 0 = Level 1, 1 = Level 2, 2 = Level 3 ...")]
		public int unlockStageIndex;

		public GameObject lockedObject;

		public GameObject unlockedObject;
	}

	[CompilerGenerated]
	private Action<Tab> m_OnTabChanged;

	[Header("NavBar Butonlari")]
	[SerializeField]
	private Button shopButton;

	[SerializeField]
	private Button upgradesButton;

	[SerializeField]
	private Button playButton;

	[SerializeField]
	private Button collectionButton;

	[SerializeField]
	private Button comingSoonButton;

	[Header("Sekme Panelleri")]
	[SerializeField]
	private GameObject shopPanel;

	[SerializeField]
	private GameObject upgradesPanel;

	[SerializeField]
	private GameObject playPanel;

	[SerializeField]
	private GameObject collectionPanel;

	[SerializeField]
	private GameObject comingSoonPanel;

	[Header("Baslangic Sekmesi")]
	[SerializeField]
	private Tab startingTab;

	[SerializeField]
	private Color selectedColor;

	[SerializeField]
	private Color notSelectedColor;

	[Header("NavBar")]
	[Tooltip("Ilk level'da gizlenen NavBar kok objesi. Bos birakilirsa Play butonunun parent'i kullanilir.")]
	[SerializeField]
	private GameObject navBarRoot;

	[Header("Sekme Kilitleri")]
	[SerializeField]
	private TabLockConfig[] tabLocks;

	[Header("Bildirim Noktalari (Dot)")]
	[Tooltip("Upgrade Tree'de acik bir node'u Upgrade Point ile alabiliyorsak gorunur.")]
	[SerializeField]
	private GameObject upgradesDot;

	[Tooltip("Collection'da upgrade edilebilir (kart + gem yeterli) bir item varsa gorunur.")]
	[SerializeField]
	private GameObject collectionDot;

	[SerializeField]
	private float dotRefreshInterval;

	private float nextDotRefreshTime;

	private int currentStageIndex;

	public static TabManager Instance { get; private set; }

	public Tab CurrentTab { get; private set; }

	public event Action<Tab> OnTabChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private static int GetUnlockStage(TabLockConfig config)
	{
		return 0;
	}

	public bool IsTabUnlocked(Tab tab)
	{
		return false;
	}

	public void RefreshLocks(int stageIndex)
	{
	}

	public RectTransform GetTabIcon(Tab tab)
	{
		return null;
	}

	public void SetNavBarVisible(bool visible)
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void RefreshDots()
	{
	}

	public void ShowTab(Tab tab)
	{
	}

	public void ShowPlayTab()
	{
	}

	public void ShowUpgradesTab()
	{
	}

	public void ShowCollectionTab()
	{
	}

	private void SetActiveSafe(Button tabButton, GameObject obj, bool active)
	{
	}
}
