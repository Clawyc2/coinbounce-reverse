using System.Collections.Generic;
using Mobsmile.Startup;
using Mobsmile.Transitions;
using UnityEngine;

public class GameStartupRunner : StartupRunner
{
	[Header("Remote Config")]
	[SerializeField]
	[Tooltip("How long to wait for the Remote Config fetch before treating the attempt as failed (subject to retry below).")]
	private float _remoteConfigTimeoutSeconds;

	[SerializeField]
	[Tooltip("Number of retry attempts if the Remote Config fetch fails or times out.")]
	private int _remoteConfigRetryCount;

	[SerializeField]
	[Tooltip("Delay between Remote Config retry attempts.")]
	private float _remoteConfigRetryDelaySeconds;

	protected override IScreenFade CreateScreenFade()
	{
		return null;
	}

	protected override IReadOnlyList<StartupStep> BuildSteps()
	{
		return null;
	}
}
