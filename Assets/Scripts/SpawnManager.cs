using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;
    public ObstacleObjectPool objectPool;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        GameObject player = GameObject.Find("Player");
        bool isGameOver = player.GetComponent<PlayerController>().gameOver;
        if (isGameOver)
        {
            return;
        }

        // random type 0-2
        int randomType = Random.Range(0, 3);

        GameObject obstacle = objectPool.Acquire(randomType);

        obstacle.transform.position = spawnPoint.position;
        obstacle.transform.rotation = Quaternion.identity;
    }
}