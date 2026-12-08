using UnityEngine;
using UnityEngine.UI;

public class SettingsPopupUI : MonoBehaviour
{
	private const string SoundPrefKey = "settings_sound_on";

	[Header("Panel")]
	[SerializeField]
	private GameObject panel;

	[Tooltip("Popup'in icerik/arkaplan RectTransform'u: VerticalLayoutGroup + ContentSizeFitter (Vertical Fit = Preferred Size) burada olmali.")]
	[SerializeField]
	private RectTransform layoutRoot;

	[Header("Buttons")]
	[SerializeField]
	private Button openButton;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Button resumeButton;

	[Header("Restore Purchase (sadece iOS)")]
	[SerializeField]
	private GameObject restorePurchaseObject;

	[Header("Sound")]
	[SerializeField]
	private Button soundButton;

	[SerializeField]
	private GameObject soundOnObject;

	[SerializeField]
	private GameObject soundOffObject;

	[Header("Vibration (sadece iOS)")]
	[SerializeField]
	private GameObject vibrationRoot;

	[SerializeField]
	private Button vibrationButton;

	[SerializeField]
	private GameObject vibrationOnObject;

	[SerializeField]
	private GameObject vibrationOffObject;

	[Header("Links")]
	[SerializeField]
	private Button privacyPolicyButton;

	[SerializeField]
	private string privacyPolicyUrl;

	[SerializeField]
	private Button contactUsButton;

	public static bool SoundEnabled
	{
		get
		{
			return false;
		}
		private set
		{
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void ApplySavedSound()
	{
	}

	private void Awake()
	{
	}

	private void RebuildLayout()
	{
	}

	private void OnDestroy()
	{
	}

	public void OpenContactUs()
	{
	}

	public void OpenPrivacyPolicy()
	{
	}

	public void ToggleVibration()
	{
	}

	private void RefreshVibrationVisual()
	{
	}

	public void Open()
	{
	}

	public void Close()
	{
	}

	public void ToggleSound()
	{
	}

	private void RefreshSoundVisual()
	{
	}
}
