using System.Collections.Generic;
using UnityEngine;

public class PlatformSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Platform Settings")]
    [SerializeField] private GameObject platformPrefab;
    [SerializeField] private int initialPoolSize = 24;
    [SerializeField] private int visiblePlatformCount = 18;
    [SerializeField] private float verticalSpacing = 2.8f;
    [SerializeField] private float startY = 0f;
    [SerializeField] private float despawnOffsetAbovePlayer = 8f;

    [Header("Rotation")]
    [SerializeField] private float randomRotationStep = 30f;

    private readonly Queue<GameObject> pooledPlatforms = new Queue<GameObject>();
    private readonly List<GameObject> activePlatforms = new List<GameObject>();

    private float nextSpawnY;

    private void Start()
    {
        BuildPool();
        ResetPlatforms(player.position.y);
    }

    private void Update()
    {
        if (!GameManager.Instance.IsPlaying)
        {
            return;
        }

        MaintainPlatforms();
    }

    private void BuildPool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            GameObject platform = Instantiate(platformPrefab, transform);
            platform.SetActive(false);
            pooledPlatforms.Enqueue(platform);
        }
    }

    public void ResetPlatforms(float playerY)
    {
        for (int i = activePlatforms.Count - 1; i >= 0; i--)
        {
            ReturnToPool(activePlatforms[i]);
        }

        activePlatforms.Clear();
        nextSpawnY = Mathf.Min(startY, playerY + verticalSpacing);

        for (int i = 0; i < visiblePlatformCount; i++)
        {
            SpawnNextPlatform();
        }
    }

    private void MaintainPlatforms()
    {
        float despawnY = player.position.y + despawnOffsetAbovePlayer;

        for (int i = activePlatforms.Count - 1; i >= 0; i--)
        {
            GameObject platform = activePlatforms[i];
            if (platform.transform.position.y > despawnY)
            {
                activePlatforms.RemoveAt(i);
                ReturnToPool(platform);
            }
        }

        while (activePlatforms.Count < visiblePlatformCount)
        {
            SpawnNextPlatform();
        }
    }

    private void SpawnNextPlatform()
    {
        GameObject platform = GetFromPool();

        float angleStepCount = 360f / randomRotationStep;
        int randomStep = Random.Range(0, Mathf.RoundToInt(angleStepCount));
        float yRotation = randomStep * randomRotationStep;

        platform.transform.SetPositionAndRotation(
            new Vector3(0f, nextSpawnY, 0f),
            Quaternion.Euler(0f, yRotation, 0f));

        platform.SetActive(true);
        activePlatforms.Add(platform);

        nextSpawnY -= verticalSpacing;
    }

    private GameObject GetFromPool()
    {
        if (pooledPlatforms.Count == 0)
        {
            GameObject extraPlatform = Instantiate(platformPrefab, transform);
            extraPlatform.SetActive(false);
            pooledPlatforms.Enqueue(extraPlatform);
        }

        return pooledPlatforms.Dequeue();
    }

    private void ReturnToPool(GameObject platform)
    {
        platform.SetActive(false);
        pooledPlatforms.Enqueue(platform);
    }
}
