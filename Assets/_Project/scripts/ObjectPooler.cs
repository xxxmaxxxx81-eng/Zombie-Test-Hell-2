using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour
{
    private Pool _pool = new Pool();
    private GameObject _prefab;
    public List<Pool> pools;

    private GameObject objectToSpawn;
    //private Coroutine _initialParameters;
    //private int _countEnemy;

    public Dictionary<string, Queue<GameObject>> poolDictionary;
    private Queue<GameObject> objectPool;
    //private WaitForSeconds _ws = new WaitForSeconds(0.1f);

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
        public Queue<GameObject> objectPool;
        public int i;
    }

    public static ObjectPooler Instance;

    public void Awake()
    {
        Instance = this;
    }

    private void Start()
    {

        FillPrefab();
        PoolDictionary();

    }

    private void PoolDictionary()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();
        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();
            for (int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.prefab, transform);
                obj.name = obj.name + i;
                obj.SetActive(false);
                objectPool.Enqueue(obj);
                pool.i = i;
            }
            pool.objectPool = objectPool;
            poolDictionary.Add(pool.tag, objectPool);
        }
    }

    private void FillPrefab()
    {
        List<(string, GameObject, int)> array = new List<(string, GameObject, int)>();

        _prefab = Instantiate(Resources.Load("Effects/ImpactEffect_01", typeof(GameObject))) as GameObject;
        _prefab.SetActive(false);
        array.Add(("ImpactEffect_01", _prefab, 1000));
        _prefab = Instantiate(Resources.Load("Effects/ImpactEffect_02", typeof(GameObject))) as GameObject;
        _prefab.SetActive(false);
        array.Add(("ImpactEffect_02", _prefab, 1000));
        _prefab = Instantiate(Resources.Load("Bullets/Bullet_68", typeof(GameObject))) as GameObject;
        _prefab.SetActive(false);
        array.Add(("Bullet_68", _prefab, 1000));
        _prefab = Instantiate(Resources.Load("Effects/Effect_03", typeof(GameObject))) as GameObject;
        _prefab.SetActive(false);
        array.Add(("Effect_03", _prefab, 1000));
        _prefab = Instantiate(Resources.Load("Effects/Effect_04", typeof(GameObject))) as GameObject;
        _prefab.SetActive(false);
        array.Add(("Effect_04", _prefab, 1000));


        for (var i = 0; i < array.Count; i++)
        {
            Pool _pools = new Pool();
            _pools.tag = array[i].Item1;
            _pools.prefab = array[i].Item2;
            _pools.size = array[i].Item3;
            pools.Add(_pools);
            Debug.Log("dsfds");
        }
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
            return null;
        objectToSpawn = poolDictionary[tag].Dequeue();
        if (!objectToSpawn.activeSelf)
        {
            objectToSpawn.SetActive(true);
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
            poolDictionary[tag].Enqueue(objectToSpawn);
        }
        return objectToSpawn;
    }

    public GameObject SpawnFromPool(string tag, Vector3 position, Quaternion rotation, LayerMask layerMask)
    {
        if (!poolDictionary.ContainsKey(tag))
            return null;
        objectToSpawn = poolDictionary[tag].Dequeue();
        if (!objectToSpawn.activeSelf)
        {
            objectToSpawn.SetActive(true);
            objectToSpawn.transform.position = position;
            objectToSpawn.transform.rotation = rotation;
            objectToSpawn.layer = layerMask;
            poolDictionary[tag].Enqueue(objectToSpawn);
        }
        return objectToSpawn;
    }
}