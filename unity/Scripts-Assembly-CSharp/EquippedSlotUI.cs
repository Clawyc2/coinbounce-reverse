using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquippedSlotUI : MonoBehaviour
{
	[SerializeField]
	private int slotIndex;

	[SerializeField]
	private Image iconImage;

	[SerializeField]
	private GameObject emptyVisual;

	[SerializeField]
	private GameObject highlightVisual;

	[Header("Kilit Durumu (Slot 1 icin gerekmez)")]
	[Tooltip("Slot kilitli ve onceki slot da acilmadigi icin henuz satin alinamiyorsa gorunen background.")]
	[SerializeField]
	private GameObject lockedVisual;

	[SerializeField]
	private Button purchaseButton;

	[SerializeField]
	private TMP_Text priceText;

	private CollectionPanelUI mainPanel;

	public bool IsUnlocked => false;

	public void Setup(CollectionPanelUI panel)
	{
	}

	public void Refresh()
	{
	}

	public void SetHighlight(bool active)
	{
	}

	private void OnSlotClicked()
	{
	}

	private void OnPurchaseClicked()
	{
	}
}
