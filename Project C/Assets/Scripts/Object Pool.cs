using UnityEngine;
using System.Collections.Generic;

public class ObjectPool
{
    private Dictionary<GameObject, List<GameObject>> availableObjects;

    public ObjectPool(GameObject[] prefabs, int initialSize)
    {
        availableObjects = new Dictionary<GameObject, List<GameObject>>();
        foreach (GameObject prefab in prefabs)
        {
            List<GameObject> pool = new List<GameObject>();
            for (int i = 0; i < initialSize; i++)
            {
                GameObject obj = GameObject.Instantiate(prefab);
                obj.SetActive(false);
                pool.Add(obj);
            }

            availableObjects.Add(prefab, pool);
        }       
    }

    public GameObject Get(GameObject prefab)
    {
        List<GameObject> pool = availableObjects[prefab];

        foreach (GameObject obj in pool)
        {
            if (!obj.activeInHierarchy)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        GameObject newObj = GameObject.Instantiate(prefab);
        pool.Add(newObj);
        return newObj;
    }

    public void Return(GameObject obj)
    {
        obj.SetActive(false);
    }
}
