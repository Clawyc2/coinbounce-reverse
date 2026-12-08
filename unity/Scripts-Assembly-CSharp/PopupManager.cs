using System.Collections.Generic;
using UnityEngine;

public class PopupManager : MonoBehaviour
{
	[Header("Pool Settings")]
	[SerializeField]
	private FloatingText popupPrefab;

	[SerializeField]
	private int initialPoolSize;

	private List<FloatingText> pool;

	public bool spawnMoneyPopup;

	public static PopupManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void InitializePool()
	{
	}

	private FloatingText CreateNewInstance()
	{
		return null;
	}

	public void ShowMoneyPopup(Vector3 worldPosition, double amount)
	{
	}

	private static string FormatShort(double amount)
	{
		return null;
	}

	public void ShowTextPopup(Vector3 worldPosition, string text, Color color, float scale, float rise, float life)
	{
	}

	private FloatingText GetAvailablePopup()
	{
		return null;
	}
}
