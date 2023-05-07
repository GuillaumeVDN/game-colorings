using Unity.XR.CoreUtils;
using UnityEngine;

public class ColliderDisabler : MonoBehaviour {

    [SerializeField] private string DetectionColliderName = "ConeDetectionCollider";
    [SerializeField] private LayerMask DetectionColliderParentMask;

    private void OnTriggerEnter(Collider other) => TriggerCheck(other, false);
    private void OnTriggerExit(Collider other) => TriggerCheck(other, true);
    private void TriggerCheck(Collider other, bool enable) {
        if (other.name != DetectionColliderName) return;
        
        var colliderObj = other.transform.parent;
        if (!colliderObj) return;
        
        var container = colliderObj.parent;
        if (!container) return;
        
        var collider = colliderObj.GetComponent<Collider>();
        if (!collider || collider.enabled == enable) return;
        
        var initialObject = colliderObj.parent.parent;
        if (initialObject && !DetectionColliderParentMask.Contains(initialObject.gameObject.layer))
            colliderObj.GetComponent<Collider>().enabled = enable;
    }
    
}
