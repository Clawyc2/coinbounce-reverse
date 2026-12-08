using System;
using System.Runtime.CompilerServices;
using Mobsmile.Privacy;
using UnityEngine;

[CreateAssetMenu(menuName = "Mobsmile/Privacy/Privacy Channel", fileName = "PrivacyChannel")]
public sealed class PrivacyChannel : ScriptableObject
{
	private IConsentService _consent;

	[CompilerGenerated]
	private Action<IConsentService> m_ConsentChanged;

	public IConsentService Consent => null;

	public event Action<IConsentService> ConsentChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void SetConsent(IConsentService consent)
	{
	}

	public void Clear()
	{
	}

	private void OnDisable()
	{
	}
}
