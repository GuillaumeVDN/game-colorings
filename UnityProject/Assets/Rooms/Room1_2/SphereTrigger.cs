using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereTrigger : MonoBehaviour
{
    public GameObject ringnoir;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BoxTrigger"))
        {
            SpawnCubeAndDestroySphere();
        }
    }

    void SpawnCubeAndDestroySphere()
    {
        Vector3 spherePosition = transform.position;
        Quaternion sphereRotation = transform.rotation;

        ringnoir.transform.SetPositionAndRotation (spherePosition, sphereRotation);
        Destroy(gameObject);
    }
}

