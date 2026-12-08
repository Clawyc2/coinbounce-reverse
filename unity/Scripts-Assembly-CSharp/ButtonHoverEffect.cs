using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonHoverEffect : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	public bool useClickSound;

	public bool playAnim;

	private Button button;

	private Vector3 baseScale;

	private Tween scaleTween;

	private void Awake()
	{
	}

	public void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnDisable()
	{
	}

	private void OnButtonClick()
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnPointerUp(PointerEventData eventData)
	{
	}

	private void ScaleTo(Vector3 target)
	{
	}

	public void PlayPunch(float strength, float duration, int vibrato = 7, float elasticity = 0.6f)
	{
	}
}
