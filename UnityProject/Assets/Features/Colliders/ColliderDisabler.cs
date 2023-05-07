using Unity.XR.CoreUtils;
using UnityEngine;

public class ColliderDisabler : MonoBehaviour {

    [SerializeField] private string DetectionColliderName = "ConeDetectionCollider";
    [SerializeField] private LayerMask DetectionColliderParentMask;

    private void OnTriggerEnter(Collider other) => TriggerCheck(other, false);
    private void OnTriggerExit(Collider other) => TriggerCheck(other, true);
    private void TriggerCheck(Collider other, bool enable) {
        if (other.name != DetectionColliderName) return;
        var collider = other.transform.parent;
        var container = collider.parent;
        var initialObject = container.parent;
        if (!DetectionColliderParentMask.Contains(initialObject.gameObject.layer))
            collider.GetComponent<Collider>().enabled = enable;
    }
    
}
