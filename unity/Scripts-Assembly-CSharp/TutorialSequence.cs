using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TutorialSequence : MonoBehaviour
{
	[Tooltip("Benzersiz id. PlayerPrefs anahtari icin kullanilir; sonradan degistirme.")]
	public string sequenceId;

	[Header("Baslama sarti")]
	[Tooltip("Bu olay gelince tutorial baslar. None = manager acilirken hemen denenir.")]
	public TutorialEventType startEvent;

	[Tooltip("startEvent'in son degeri en az bu kadar olmali (orn. MilestoneClaimed icin milestone index'i).")]
	public int startEventMinValue;

	[Tooltip("-1 = herhangi bir stage. 0 = Stage 1, 1 = Stage 2 ...")]
	public int requiredStageIndex;

	[Tooltip("Bu tutorial'lar bitmeden baslamaz.")]
	public List<TutorialSequence> requiresCompleted;

	[Tooltip("Gerekirse ek sart (orn. Upgrade Point >= 1). Manager, tutorial'i sadece bu true doneriyken baslatir.")]
	public bool requireUpgradePoint;

	[Tooltip("Acikken: requiredOwnedCategory'den ODUL olarak verilmis ve henuz kusanilmamis bir kart olana kadar baslamaz (pack/koleksiyondan alinanlar tetiklemez).")]
	public bool requireOwnedCard;

	public CardCategory requiredOwnedCategory;

	[Header("Adimlar")]
	public List<TutorialStep> steps;

	[Header("Olaylar")]
	public UnityEvent onSequenceStarted;

	public UnityEvent onSequenceCompleted;

	private string StepKey => null;

	private string DoneKey => null;

	public bool IsCompleted => false;

	public int SavedStepIndex => 0;

	public void SaveStep(int index)
	{
	}

	public void MarkCompleted()
	{
	}

	public bool PrerequisitesMet()
	{
		return false;
	}

	[ContextMenu("Reset Progress")]
	public void ResetProgress()
	{
	}
}
