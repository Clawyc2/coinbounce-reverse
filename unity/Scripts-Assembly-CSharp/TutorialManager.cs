using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_0
	{
		public bool clicked;

		internal void _003CWaitForStepCompletion_003Eb__0()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass67_1
	{
		public bool skipped;

		internal void _003CWaitForStepCompletion_003Eb__1()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CEvaluateNextFrame_003Ed__61 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TutorialManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CEvaluateNextFrame_003Ed__61(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CRemoveOverrideComponents_003Ed__74 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GraphicRaycaster raycaster;

		public Canvas canvas;

		public GameObject owner;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CRemoveOverrideComponents_003Ed__74(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CRunSequence_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TutorialSequence seq;

		public TutorialManager _003C_003E4__this;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CRunSequence_003Ed__63(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CRunStep_003Ed__66 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TutorialStep step;

		public TutorialManager _003C_003E4__this;

		public bool keepDimAfter;

		private float _003Cwaited_003E5__2;

		private bool _003Cwarned_003E5__3;

		private bool _003Creleased_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CRunStep_003Ed__66(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CWaitForStepCompletion_003Ed__67 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TutorialStep step;

		public GameObject target;

		private _003C_003Ec__DisplayClass67_0 _003C_003E8__1;

		public TutorialManager _003C_003E4__this;

		private _003C_003Ec__DisplayClass67_1 _003C_003E8__2;

		private Button _003Cbutton_003E5__2;

		private UnityAction _003ConClick_003E5__3;

		private bool _003CuseButton_003E5__4;

		private float _003Celapsed_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CWaitForStepCompletion_003Ed__67(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[Header("Katmanlar")]
	[SerializeField]
	private Canvas dimLayerCanvas;

	[SerializeField]
	private Canvas topLayerCanvas;

	[SerializeField]
	private int dimSortingOrder;

	[SerializeField]
	private int focusedTargetSortingOrder;

	[SerializeField]
	private int topSortingOrder;

	[Header("Karartma")]
	[SerializeField]
	private CanvasGroup dimGroup;

	[Tooltip("Karartma resmi. blockOtherInput acikken Raycast Target'i aktif olur.")]
	[SerializeField]
	private Graphic dimBlocker;

	[Header("Efektler (TopLayer icinde)")]
	[SerializeField]
	private RectTransform focusFrame;

	[SerializeField]
	private RectTransform hand;

	[SerializeField]
	private RectTransform balloon;

	[SerializeField]
	private TMP_Text balloonText;

	[Tooltip("Timer modundaki (bilgi) adimlarda gorunen ok butonu. TopLayer icinde olmali; basilinca adim erken biter.")]
	[SerializeField]
	private Button nextButton;

	[SerializeField]
	private Vector2 defaultBalloonAnchoredPos;

	[SerializeField]
	private bool centerBalloonHorizontally;

	[Header("El - Tiklama Animasyonu")]
	[Tooltip("Varsayilan durus noktasi (hedef merkezine gore, ekran uzayinda - rotasyondan etkilenmez). Adim basina ayrica TutorialStep.handOffset eklenir.")]
	[SerializeField]
	private Vector2 handOffset;

	[Tooltip("Varsayilan el rotasyonu (derece, Z ekseni), parmak ucu (pivot) etrafinda doner. Geri cekilme yonu de buna baglidir. Adim basina TutorialStep.handRotation eklenir.")]
	[SerializeField]
	private float handRotation;

	[Tooltip("El her donguye bu kadar uzaktan baslar ve hedefe yaklasip 'basar'. Yon rotasyona gore otomatik: 0 = asagidan, 90 = sagdan, 180 = yukaridan, 270 = soldan gelir.")]
	[SerializeField]
	private float handAwayDistance;

	[SerializeField]
	private float tapCycleDuration;

	[Range(0.6f, 1f)]
	[SerializeField]
	private float handPressScale;

	[Tooltip("Opsiyonel: basma aninda hedefte genisleyip sonen (solan) halka (Image, TopLayer icinde).")]
	[SerializeField]
	private RectTransform tapRipple;

	[SerializeField]
	private float rippleMaxScale;

	[SerializeField]
	private float framePadding;

	[SerializeField]
	private float frameStartSize;

	[SerializeField]
	private float frameShrinkDuration;

	[Tooltip("Acikken cerceve, daralma animasyonu bitince kapanir (sadece giriste gorunur). Focuslanan obje yine one cikmis kalir.")]
	[SerializeField]
	private bool hideFrameAfterShrink;

	[Tooltip("Daralma bittikten sonra cercevenin ekranda kalma suresi (sn).")]
	[SerializeField]
	private float frameHoldAfterShrink;

	[Header("Ayarlar")]
	[SerializeField]
	private float fadeDuration;

	[SerializeField]
	private float targetWaitWarnSeconds;

	[Tooltip("Test icin: tum tutorial'lari atla.")]
	[SerializeField]
	private bool skipAllTutorials;

	private readonly List<TutorialSequence> sequences;

	private TutorialSequence activeSequence;

	private Coroutine runRoutine;

	private bool stepEventOccurred;

	private TutorialEventType stepWaitingEvent;

	private TutorialStep currentStep;

	private GameObject currentTarget;

	private float frameElapsed;

	private float handStartTime;

	private Canvas overrideCanvas;

	private GraphicRaycaster overrideRaycaster;

	private bool addedCanvas;

	private bool addedRaycaster;

	private bool prevOverrideSorting;

	private int prevSortingOrder;

	private const float PollInterval = 0.5f;

	private float nextPollTime;

	private const float TargetWaitBlockGraceSeconds = 1.5f;

	public static TutorialManager Instance { get; private set; }

	public bool IsRunning => false;

	public void AbortActiveSequence()
	{
	}

	public bool HasPendingTutorialForStage(int stageIndex)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void HandleEvent(TutorialEventType type, int value)
	{
	}

	private void Update()
	{
	}

	[IteratorStateMachine(typeof(_003CEvaluateNextFrame_003Ed__61))]
	private IEnumerator EvaluateNextFrame()
	{
		return null;
	}

	private void EvaluateSequences()
	{
	}

	[IteratorStateMachine(typeof(_003CRunSequence_003Ed__63))]
	private IEnumerator RunSequence(TutorialSequence seq)
	{
		return null;
	}

	private bool IsStepTargetUnavailable(TutorialStep step)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CRunStep_003Ed__66))]
	private IEnumerator RunStep(TutorialStep step, bool keepDimAfter)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CWaitForStepCompletion_003Ed__67))]
	private IEnumerator WaitForStepCompletion(TutorialStep step, GameObject target)
	{
		return null;
	}

	private GameObject ResolveTarget(TutorialStep step)
	{
		return null;
	}

	private void ShowStep(TutorialStep step, GameObject target)
	{
	}

	private void LateUpdate()
	{
	}

	private void AnimateHandTap(Vector3 center)
	{
	}

	private void ApplyTargetOverride(GameObject target)
	{
	}

	private void ClearTargetOverride()
	{
	}

	[IteratorStateMachine(typeof(_003CRemoveOverrideComponents_003Ed__74))]
	private IEnumerator RemoveOverrideComponents(Canvas canvas, GraphicRaycaster raycaster, GameObject owner)
	{
		return null;
	}

	private static void RebuildParentLayout(GameObject obj)
	{
	}

	private static void ScrollTargetIntoView(RectTransform target)
	{
	}

	private void BeginInputBlock(TutorialStep step)
	{
	}

	private void HideEffectsKeepDim()
	{
	}

	private void HideVisuals(float duration)
	{
	}

	private void HideVisualsImmediate()
	{
	}

	private void SetLayersActive(bool active)
	{
	}

	[ContextMenu("Reset All Tutorial Progress")]
	public void ResetAllProgress()
	{
	}
}
