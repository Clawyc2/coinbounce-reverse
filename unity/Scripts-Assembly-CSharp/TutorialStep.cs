using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public class TutorialStep
{
	public string name;

	[Header("Hedef (ikisinden biri, ikisi de bos = sadece yazi)")]
	[Tooltip("Sahnedeki obje/buton. Inspector'dan suruklenir.")]
	public GameObject target;

	[Tooltip("Runtime'da olusan objeler icin id (bkz. TutorialTargets). target doluysa yok sayilir.")]
	public string targetId;

	[Header("Gorunum")]
	[TextArea(1, 3)]
	public string message;

	public bool showHand;

	[Tooltip("Manager'daki varsayilan Hand Offset'e EKLENIR. El ve tiklama halkasi bu noktaya gore konumlanir.")]
	public Vector2 handOffset;

	[Tooltip("Manager'daki varsayilan Hand Rotation'a EKLENIR (derece, saat yonunun tersi +). El ikonunu cevirir; geri cekilme yonu de buna gore degisir (0 = asagi, 90 = sag, 180 = yukari).")]
	public float handRotation;

	[Tooltip("Acikken focus disindaki her sey bloklanir (forced flow). Kapaliyken spotlight sadece gorseldir, tap'ler acik kalir.")]
	public bool blockOtherInput;

	[Tooltip("Kapaliyken ekran karartilmaz (orn. pack popup'i uzerinde sadece yazi gostermek icin).")]
	public bool showDim;

	[Tooltip("Hedef bir ScrollRect icindeyse ve ekran disindaysa otomatik ortalanir.")]
	public bool scrollIntoView;

	[Tooltip("Baslama sarti (startEvent) saglandiktan SONRA, karartma/focus/el/yazi gorunmeden once beklenecek sure (sn). Diger girisler (blockOtherInput) gecikme beklemeden hemen bloklanir.")]
	public float delayBefore;

	public Vector2 balloonOffset;

	[Header("Baslama sarti (opsiyonel)")]
	[Tooltip("None degilse bu olay gelene kadar (ve value >= startEventMinValue olana kadar) adim baslamaz.")]
	public TutorialEventType startEvent;

	public int startEventMinValue;

	[Header("Bitis")]
	public TutorialCompleteMode completeMode;

	public TutorialEventType completeEvent;

	[Tooltip("Sadece Timer modunda kullanilir: yazi en fazla bu kadar sn gorunur, sure dolunca adim biter.")]
	public float timerSeconds;

	[Tooltip("Timer modunda ok butonu gosterilir; basilirsa sure dolmadan sonraki adima gecilir.")]
	public bool showNextButton;

	[Header("Callback'ler")]
	public UnityEvent onStepStarted;

	public UnityEvent onStepCompleted;
}
