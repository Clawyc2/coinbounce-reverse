using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AdBreakUI : MonoBehaviour
{
	[SerializeField]
	private GameObject popupRoot;

	[SerializeField]
	private TextMeshProUGUI countdownText;

	[SerializeField]
	private TextMeshProUGUI rewardText;

	[Tooltip("Opsiyonel: geri sayim boyunca 0'dan 1'e dolan gorsel (Image.Type = Filled).")]
	[SerializeField]
	private Image fillImage;

	private float totalSeconds;

	public void Open(long reward, float countdownSeconds)
	{
	}

	public void SetRemaining(float remainingSeconds)
	{
	}

	public void Close()
	{
	}
}
