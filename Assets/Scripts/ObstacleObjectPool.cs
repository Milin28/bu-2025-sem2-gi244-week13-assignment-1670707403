using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();

        // สร้าง pool ล่วงหน้า
        CreatePool(obstacleBarrelPrefab, obstacleBarrelPool);
        CreatePool(obstacleBarrierPrefab, obstacleBarrierPool);
        CreatePool(obstacleStoneWallPrefab, obstacleStoneWallPool);
    }

    void CreatePool(GameObject prefab, List<GameObject> pool)
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            pool.Add(obj);
        }
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> pool = GetPool(obstacleType);

        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }


        GameObject newObj = Instantiate(GetPrefab(obstacleType));
        newObj.SetActive(true);
        pool.Add(newObj);
        return newObj;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        obstacle.SetActive(false);
    }

    List<GameObject> GetPool(int type)
    {
        switch (type)
        {
            case 0: return obstacleBarrelPool;
            case 1: return obstacleBarrierPool;
            case 2: return obstacleStoneWallPool;
            default: return obstacleBarrelPool;
        }
    }

    GameObject GetPrefab(int type)
    {
        switch (type)
        {
            case 0: return obstacleBarrelPrefab;
            case 1: return obstacleBarrierPrefab;
            case 2: return obstacleStoneWallPrefab;
            default: return obstacleBarrelPrefab;
        }
    }
}