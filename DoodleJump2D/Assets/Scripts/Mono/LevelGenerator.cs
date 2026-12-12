using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [Header("Referents:")]
    [SerializeField]
    private Transform playerT;
    [SerializeField]
    private GameObject[] platformPrefabs;

    [Header("Spawn Area: ")]
    [SerializeField]
    private float minX = -2.2f;
    [SerializeField]
    private float maxX = 2.2f;
    [SerializeField]
    private float minYGap = 2.2f;
    [SerializeField]
    private float maxYGap = 3.5f;
    [SerializeField]
    private float spawnAheadDist = 8f;

    private float highestY;
    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
        float baseY = playerT.position.y;
        highestY = baseY - 2f;

        SpawnUntil(baseY + spawnAheadDist);
    }

    private void Update()
    {
        //(platformPrefab == null) { return; }
        float topEdge = mainCam.transform.position.y + mainCam.orthographicSize;

        float desiredTop = topEdge + spawnAheadDist;
        if (highestY < topEdge)
        {
            highestY = topEdge;
        }
        SpawnUntil(desiredTop);
    }

    private void SpawnUntil(float targetY)
    {
        float safeMinGap = Mathf.Max(0.2f, minYGap);
        float safeMaxGap = Mathf.Max(safeMinGap, maxYGap);
        int safetyCounter = 0;

        while (highestY <  targetY && safetyCounter < 200)
        {
            highestY += Random.Range(safeMinGap, safeMaxGap);
            float randX = Random.Range(minX, maxX);

            Instantiate(platformPrefabs[GetPlatformIndex()], new Vector3(randX, highestY, 0f), Quaternion.identity);
            safetyCounter++;
        }
    }

    private int GetPlatformIndex() 
    {
        var chance = Random.Range(0f, 1f);
        if (chance < 0.1f)
        {
            return 1;
        }
        return 0;
    }
}
