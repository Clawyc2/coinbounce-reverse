using UnityEngine;
using UnityEngine.UI;

public sealed class ButtonStateVisual : MonoBehaviour
{
	[SerializeField]
	private Selectable _selectable;

	[SerializeField]
	private GameObject _active;

	[SerializeField]
	private GameObject _inactive;

	private bool _shown;

	private bool _drawn;

	private void OnEnable()
	{
	}

	private void LateUpdate()
	{
	}

	private void Refresh()
	{
	}
}
