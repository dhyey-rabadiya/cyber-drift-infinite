using System.Collections;
using UnityEngine;

public class DiamondSpawner : MonoBehaviour
{
    [SerializeField]
    GameObject diamondPrefab;

    [SerializeField]
    int poolSize = 15;

    [SerializeField]
    float spawnDistance = 80f;

    [SerializeField]
    float spawnHeight = 0.5f;

    [SerializeField]
    float minSpacing = 20f;

    GameObject[] diamondPool;
    Transform playerCarTransform;
    float lastSpawnZ = 0f;

    WaitForSeconds wait = new WaitForSeconds(0.2f);

    void Start()
    {
        playerCarTransform = GameObject.FindGameObjectWithTag("Player").transform;

        diamondPool = new GameObject[poolSize];
        for (int i = 0; i < poolSize; i++)
        {
            diamondPool[i] = Instantiate(diamondPrefab);
            diamondPool[i].SetActive(false);
        }

        StartCoroutine(UpdateLessOftenCO());
    }

    IEnumerator UpdateLessOftenCO()
    {
        while (true)
        {
            CleanUpDiamondsBehind();
            SpawnDiamonds();
            yield return wait;
        }
    }

    void SpawnDiamonds()
    {
        float targetZ = playerCarTransform.position.z + spawnDistance;

        if (targetZ - lastSpawnZ < minSpacing)
            return;

        GameObject diamond = GetInactiveDiamond();
        if (diamond == null)
            return;

        float randomX = Random.Range(-0.8f, 0.8f);
        Vector3 spawnPos = new Vector3(randomX, spawnHeight, targetZ);

        diamond.transform.position = spawnPos;
        diamond.SetActive(true);

        lastSpawnZ = targetZ;
    }

    GameObject GetInactiveDiamond()
    {
        foreach (GameObject diamond in diamondPool)
        {
            if (!diamond.activeInHierarchy)
                return diamond;
        }
        return null;
    }

    void CleanUpDiamondsBehind()
    {
        foreach (GameObject diamond in diamondPool)
        {
            if (!diamond.activeInHierarchy)
                continue;

            if (diamond.transform.position.z - playerCarTransform.position.z < -30)
                diamond.SetActive(false);
        }
    }
}