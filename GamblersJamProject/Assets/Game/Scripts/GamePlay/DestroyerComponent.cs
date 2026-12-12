using System;
using UnityEngine;

public class DestroyerComponent : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        DestroyableComponent destroyable = other.GetComponent<DestroyableComponent>();
        if (destroyable)
        {
            destroyable.DestroyObject();
        }
    }
}
