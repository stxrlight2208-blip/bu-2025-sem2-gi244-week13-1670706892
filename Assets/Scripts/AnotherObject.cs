using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class AnotherObject : MonoBehaviour
{
    private void Start()
    {
        
        
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
        {
            PersistentObject.staticPublicDebugText = "A";
        }
        else if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log(PersistentObject.staticPublicDebugText);
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            PersistentObject.SetStaticPrivateText("C");
        }
        else if (Input.GetKeyDown(KeyCode.D))
        {
            var go = GameObject.Find("PersistentObject");
            var p = go.GetComponent<PersistentObject>();
            p.SetInstancePrivateText("D");
        }
        else if (Input.GetKeyDown(KeyCode.E))
        {
            PersistentObject.GetStatic().SetInstancePrivateText("E");
            PersistentObject.GetStatic().gameObject.name = "Mew";
        }
    }
}
