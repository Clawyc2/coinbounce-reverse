using System;
using Abiogenesis3d;
using DG.Tweening;
using UnityEngine;

public class StageEnvironmentController
{
	private readonly Transform environmentHolder;

	private readonly GameObject[] environmentPrefabs;

	private readonly Camera mainCamera;

	private readonly Color[] stageBackgroundColors;

	private readonly float colorChangeDuration;

	private readonly StageBackgroundApplier background;

	private bool backgroundApplied;

	private const float CameraZoomDuration = 0.6f;

	private Camera zoomCamera;

	private OrthographicSizeCorrection orthoCorrection;

	private float baseOrthoSize;

	private Tween zoomTween;

	public Func<int, LevelConfig> LevelResolver;

	public GameObject BoosterWheelPrefab;

	public GameObject FlipperPrefab;

	public Platform CurrentEnvironment { get; private set; }

	public int CurrentPrefabIndex { get; private set; }

	private int ResolvePrefabIndex(int stageIndex)
	{
		return 0;
	}

	public StageEnvironmentController(Transform environmentHolder, GameObject[] environmentPrefabs, SpriteRenderer[] backgroundRenderers = null, Camera backgroundCamera = null)
	{
	}

	public void LoadEnvironment(int currentStageIndex)
	{
	}

	private void ApplyCameraDistance(Platform platform, bool instant)
	{
	}

	public string GetStageName(int stageIndex)
	{
		return null;
	}

	private void UpdateCameraBackgroundColor(int currentStageIndex)
	{
	}
}
