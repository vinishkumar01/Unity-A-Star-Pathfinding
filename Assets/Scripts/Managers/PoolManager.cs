using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance;

    private GameObject _emptyHolder;
    private static GameObject _gameObjectsEmpty;
    private static GameObject _nodesEmpty;

    private static Dictionary<GameObject, ObjectPool<GameObject>> _objectsPool;
    private static Dictionary<GameObject, GameObject> _cloneToPrefabMap;

    public enum PoolType
    {
        GameObjects,
        Nodes
    }

    public static PoolType poolingType;


    private void Awake()
    {
        Instance = this;

        //Initialize the Dicttionary here
        _objectsPool = new Dictionary<GameObject, ObjectPool<GameObject>>();
        _cloneToPrefabMap = new Dictionary<GameObject, GameObject>();

        //Execute the method for setting up the empty gameObjects here
        SetEmptyGameObjects();
    }

    private void SetEmptyGameObjects()
    {
        _emptyHolder = new GameObject("Objects Pool");

        _gameObjectsEmpty = new GameObject("GameObjects");
        _gameObjectsEmpty.transform.SetParent(_emptyHolder.transform);

        _nodesEmpty = new GameObject("Nodes");
        _nodesEmpty.transform.SetParent(_emptyHolder.transform);
    }

    //This method handles the parent and child relation of all the objects
    static GameObject SetParentObject(PoolType poolType)
    {
        switch(poolType)
        {
            case PoolType.GameObjects:
                return _gameObjectsEmpty;
            case PoolType.Nodes:
                return _nodesEmpty;
            default:
                return null;
        }
    }

    //This method handles the pooling system behind the scene
    static void CreatePool(GameObject prefab, Vector3 pos, Quaternion rot, PoolType poolType = PoolType.GameObjects)
    {
        ObjectPool<GameObject> pool = new ObjectPool<GameObject>
            (
                createFunc: ()=> CreateObjects(prefab, pos, rot, poolType),
                actionOnRelease: OnReleaseObject,
                actionOnDestroy: OnDestroyObject
            );

        _objectsPool.Add(prefab, pool);
    }

    // This method handles the spawning of the objects in the scene
    static GameObject CreateObjects(GameObject prefab, Vector3 pos, Quaternion rot, PoolType pooltype = PoolType.GameObjects)
    {
        //before instantiating the prefab we will set its setActive to false
        prefab.SetActive(false);

        GameObject obj = Instantiate(prefab, pos, rot);

        //Now we activate it.
        prefab.SetActive(true);

        //after we are setting the prefab as child to the empty holders as per the arguments passed to the method parameters
        GameObject parentObject = SetParentObject(pooltype);
        obj.transform.SetParent(parentObject.transform);

        return obj;
    }

    static void OnReleaseObject(GameObject obj)
    {
        obj.SetActive(false);
    }

    static void OnDestroyObject(GameObject obj)
    {
        if (_cloneToPrefabMap.ContainsKey(obj))
        {
            _cloneToPrefabMap.Remove(obj);
        }
    }


    //We dont directly access this Generic method, we will overload this method with one for the gameObjects and another for to spawn Anything means another generic method which takes any components instead only taking a gameObject.
    private static T SpawnObject<T>(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRotation, PoolType poolType = PoolType.GameObjects) where T : Object
    {
        //Checking if the dictionary contains the ObjectToSpawn
        if(!_objectsPool.ContainsKey(objectToSpawn))
        {
            CreatePool(objectToSpawn, spawnPos, spawnRotation, poolType);
        }

        //Get that ObjectSpawn from the _objectsPool dictionary
        GameObject obj = _objectsPool[objectToSpawn].Get();

        if(obj != null)
        {
            if(!_cloneToPrefabMap.ContainsKey(obj))
            {
                _cloneToPrefabMap.Add(obj, objectToSpawn);
            }

            obj.transform.position = spawnPos;
            obj.transform.rotation = spawnRotation;
            obj.SetActive(true);

            if(typeof(T) == typeof(GameObject))
            {
                return obj as T;
            }

            T component = obj.GetComponent<T>();

            if(component == null)
            {
                Debug.LogError($"Object {objectToSpawn.name} doesnt have a component of type: {typeof(T)}");
                return null;
            }

            return component;
        }

        return null;
    }



    // Now we create two overload method so that it can handle both directly passing gameObjects or Component(script) attached to the gameObject

    //Component based
    public static T SpawnObject<T>(T typePrefab, Vector3 spawnPos, Quaternion spawnRotation, PoolType poolType = PoolType.GameObjects) where T : Component
    {
        return SpawnObject<T>(typePrefab.gameObject, spawnPos, spawnRotation, poolType);
    }

    //GameObject based
    public static GameObject SpawnObject(GameObject objectToSpawn, Vector3 spawnPos, Quaternion spawnRotation, PoolType poolType = PoolType.GameObjects)
    {
        return SpawnObject<GameObject>(objectToSpawn, spawnPos, spawnRotation, poolType);
    }


    public static void ReturnObjectToPool(GameObject obj, PoolType poolType = PoolType.GameObjects)
    {
        if(_cloneToPrefabMap.TryGetValue(obj, out GameObject prefab))
        {
            GameObject parentObject = SetParentObject(poolType);

            //check if the returning object is respective child object
            if(obj.transform.parent != parentObject.transform)
            {
                obj.transform.SetParent(parentObject.transform);
            }

            if(_objectsPool.TryGetValue(prefab, out ObjectPool<GameObject> pool))
            {
                pool.Release(obj);
            }
        }
        else
        {
            Debug.LogWarning($"Trying to return an Object that is not pooled: {obj.name}");
        }
    }
}
