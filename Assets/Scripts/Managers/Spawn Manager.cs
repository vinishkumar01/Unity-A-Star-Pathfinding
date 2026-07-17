using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Objects Reference")]
    [SerializeField] private GameObject[] _objects;
    [SerializeField] private GameObject[] _spawnPoints;

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            SpawnObjects();
        }
        else if(Input.GetKeyDown(KeyCode.R))
        {
            ReturnObjects();
        }
    }

    public void SpawnObjects()
    {
        //randomizing the objects and the spawn Points
        var objectToSpawn = Random.Range(0, _objects.Length);
        var spawnPoint = Random.Range(0, _spawnPoints.Length);

        PoolManager.SpawnObject(_objects[objectToSpawn], _spawnPoints[spawnPoint].transform.position, Quaternion.identity, PoolManager.PoolType.GameObjects);
    }

    public void ReturnObjects()
    {
        var activeObjects = GameObject.FindGameObjectsWithTag("Enemy");

        var RandomObjects = Random.Range(0, activeObjects.Length);

        if (activeObjects[RandomObjects].activeInHierarchy && activeObjects.Length > 0)
        {
            PoolManager.ReturnObjectToPool(activeObjects[RandomObjects], PoolManager.PoolType.GameObjects);
        }
    }
}
