using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private int initialPoolSize = 10;

    private readonly List<GameObject> projectilePool = new();
    private static ProjectileObjectPool StaticInstance = null;
    public static ProjectileObjectPool GetStatic()
    {
        return StaticInstance;
    }

    private void Awake()
    {
        StaticInstance = this;
    }

    private IEnumerator Start()
    {
        for(int i = 0; i < initialPoolSize; i++)
        {
            CreateNewProjectile();
            if ( i % 2 == 0 )
            {
                yield return null;
            }
        }
    }

    private void CreateNewProjectile()
    {
        var go = Instantiate(projectilePrefab);
        go.SetActive(false);
        projectilePool.Add(go);
    }

    public GameObject Acquire()
    {
        var go = projectilePool[0];
        go.SetActive(true); 
        projectilePool.RemoveAt(0);
        return go;
    }

    public void Return(GameObject projectile)
    {
        projectilePool.Add(projectile);
        projectile.SetActive(false);
    }
}
