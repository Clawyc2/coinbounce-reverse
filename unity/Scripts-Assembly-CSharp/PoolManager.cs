using System.Collections.Generic;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
	public static PoolManager Instance;

	private Dictionary<GameObject, Queue<GameObject>> poolDictionary;

	private Dictionary<GameObject, GameObject> prefabLookup;

	[Header("Prewarmed Objects")]
	public List<PrewarmItem> prewarmedObjects;

	private void Awake()
	{
	}

	private void PrewarmPools()
	{
	}

	public GameObject SpawnFromPool(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
	{
		return null;
	}

	public void ReturnObjectToPool(GameObject obj)
	{
	}

	private void CreateNewPool(GameObject prefab, int initialPoolSize)
	{
	}

	private void IncreasePoolSize(GameObject prefab, int size)
	{
	}
}
