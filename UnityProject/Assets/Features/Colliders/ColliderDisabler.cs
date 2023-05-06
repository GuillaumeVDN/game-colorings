using UnityEngine;

public class ColliderDisabler : MonoBehaviour {

    [SerializeField] private string DetectionColliderName = "ConeDetectionCollider";

    private void OnTriggerEnter(Collider other) {
        if (other.name == DetectionColliderName) {
            var collider = other.transform.parent.GetComponent<Collider>();
            collider.enabled = false;
        }
    }

    private void OnTriggerExit(Collider other) {
        if (other.name == DetectionColliderName) {
            var collider = other.transform.parent.GetComponent<Collider>();
            collider.enabled = true;
        }
    }
    
}
