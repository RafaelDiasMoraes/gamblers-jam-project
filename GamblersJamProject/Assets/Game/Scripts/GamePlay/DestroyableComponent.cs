using System.Collections.Generic;
using UnityEngine;

public class DestroyableComponent : MonoBehaviour, IResetComponent
{
    [SerializeField]
    private List<GameObject> poolEffect = new List<GameObject>();
        
    public void DestroyObject()
    {
        Destroy(Instantiate(poolEffect[Random.Range(0, poolEffect.Count)], transform.position, Quaternion.identity), 2);
        gameObject.SetActive(false);
    }

    public void ResetComponent()
    {
        gameObject.SetActive(true);
    }
}
