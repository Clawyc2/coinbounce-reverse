using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CFadeBGM_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AudioManager _003C_003E4__this;

		public float fadeTime;

		public AudioClip newClip;

		private float _003CstartVol_003E5__2;

		private float _003CtargetVol_003E5__3;

		private float _003Ct_003E5__4;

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
		public _003CFadeBGM_003Ed__20(int _003C_003E1__state)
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

	[Header("Audio Sources")]
	[SerializeField]
	private AudioSource bgmSource;

	[SerializeField]
	private AudioSource sfxSource;

	[SerializeField]
	private AudioSource sfxSource2;

	[SerializeField]
	private AudioSource sfxSource3;

	[SerializeField]
	private AudioClip purchaseClip;

	[Header("SFX Kütüphanesi")]
	[SerializeField]
	private SoundEntry[] soundLibrary;

	private Dictionary<string, AudioClip> _soundMap;

	private int _channelIndex;

	private AudioSource[] _sfxChannels;

	private Dictionary<AudioClip, float> _lastPlayTimes;

	[SerializeField]
	private float minSoundInterval;

	public static AudioManager Instance { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	public void PlayBGM(AudioClip clip, float fadeTime = 1f)
	{
	}

	public void StopBGM(float fadeTime = 1f)
	{
	}

	[IteratorStateMachine(typeof(_003CFadeBGM_003Ed__20))]
	private IEnumerator FadeBGM(AudioClip newClip, float fadeTime)
	{
		return null;
	}

	public void PlaySFX(string soundId, float pitchVariation = 0f, float volume = 1f)
	{
	}

	public void PlaySFX(AudioClip clip, float pitchVariation = 0f, float volume = 1f)
	{
	}

	public void PlaySFXPitched(AudioClip clip, float pitch, float volume = 1f)
	{
	}

	public void PlaySFXAtPoint(string soundId, Vector3 worldPos)
	{
	}

	public void PlayPurchaseSound(float volume)
	{
	}

	private void OnBgmVolumeChanged(object val)
	{
	}

	private void OnSfxVolumeChanged(object val)
	{
	}
}
