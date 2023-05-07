using UnityEngine;

public class RingDeposit : MonoBehaviour {
    
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("RingPart")) {
            GameManager.INST.NextLevel();
            Destroy(other.gameObject.transform.parent.gameObject);
        }
    }
    
}
