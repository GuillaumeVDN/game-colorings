using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereTrigger : MonoBehaviour
{
    public GameObject cubePrefab;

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

        Instantiate(cubePrefab, spherePosition, sphereRotation);
        Destroy(gameObject);
    }
}

