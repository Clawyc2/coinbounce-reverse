using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SlicedFillClip : MonoBehaviour
{
	private RectTransform clipRect;

	private RectTransform fillRect;

	private float minWidth;

	public static void Ensure(Slider slider)
	{
	}

	private static float GetMinVisibleWidth(RectTransform fill)
	{
		return 0f;
	}

	private void OnEnable()
	{
	}

	private void OnRectTransformDimensionsChange()
	{
	}

	private void Refresh()
	{
	}
}
