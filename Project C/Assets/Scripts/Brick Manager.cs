using UnityEngine;
using System.Collections.Generic;
using System;
using System.Collections;

public class BrickManager : MonoBehaviour
{
    public GameObject brickPrefab;
    public GameObject brickPrefab_1;
    public GameObject brickPrefab_2;

    ParticleSystem ps;

    public static event Action onGameWin;

    private class BrickSpawnData
    {
        public Vector2 position;
        public GameObject prefab;
    }

    private List<BrickSpawnData> brickSpawns;
    private ObjectPool brickPool;
    private List<GameObject> activeBricks;

    private void Awake()
    {
        GameObject[] existingBricks = GameObject.FindGameObjectsWithTag("Brick");
        GameObject[] existingBricks_1 = GameObject.FindGameObjectsWithTag("Brick_1");
        GameObject[] existingBricks_2 = GameObject.FindGameObjectsWithTag("Brick_2");
        brickSpawns = new List<BrickSpawnData>();

        foreach (GameObject brick in existingBricks)
        {
            brickSpawns.Add(new BrickSpawnData {position = brick.transform.position, prefab = brickPrefab});
            Destroy(brick);
        }
        foreach (GameObject brick in existingBricks_1)
        {
            brickSpawns.Add(new BrickSpawnData {position = brick.transform.position, prefab = brickPrefab_1});
            Destroy(brick);
        }
        foreach (GameObject brick in existingBricks_2)
        {
            brickSpawns.Add(new BrickSpawnData {position = brick.transform.position, prefab = brickPrefab_2});
            Destroy(brick);
        }

        brickPool = new ObjectPool(new GameObject[] {brickPrefab, brickPrefab_1, brickPrefab_2}, 0);
        activeBricks = new List<GameObject>();

        SpawnBricks();
    }
    
    public void SpawnBricks()
    {
        foreach (BrickSpawnData spawnData in brickSpawns)
        {
            Debug.Log($"{spawnData.prefab.name} at {spawnData.position}");
            GameObject brick = brickPool.Get(spawnData.prefab);
            brick.transform.position = spawnData.position;
            activeBricks.Add(brick);
        }
    }

    public void ReturnBrick(GameObject brick)
    {
        activeBricks.Remove(brick);
        StartCoroutine(ReturnBrickCoroutine(brick));
        if (activeBricks.Count == 0)
        {
            onGameWin?.Invoke();
        }
    }

    private IEnumerator ReturnBrickCoroutine(GameObject brick)
    {
        ps = brick.GetComponent<ParticleSystem>();
        ps.Play();
        brick.GetComponent<SpriteRenderer>().enabled = false;
        brick.GetComponent<Collider2D>().enabled = false;
        yield return new WaitWhile(() => ps.isPlaying);
        brickPool.Return(brick);
    }
}