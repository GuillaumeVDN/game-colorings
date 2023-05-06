using UnityEngine;

public class MultiCollider : MonoBehaviour {

    [SerializeField] private GameObject ColliderObjectPrefab;
    [SerializeField] private GameObject CollidersContainer;
    
    private void Start() {
        var mainCollider = GetComponent<BoxCollider>();
        
        var bounds = mainCollider.bounds;
        var widthX = bounds.max.x - bounds.min.x;
        var widthXHalf = widthX / 2f;
        var widthY = bounds.max.y - bounds.min.y;
        var widthYHalf = widthY / 2f;
        var widthZ = bounds.max.z - bounds.min.z;
        
        var colliderBounds = ColliderObjectPrefab.GetComponent<BoxCollider>().bounds;
        var colliderWidthX = colliderBounds.max.x - colliderBounds.min.x;
        var colliderWidthY = colliderBounds.max.y - colliderBounds.min.y;

        var container = new GameObject {
            name = "MultiCollider_" + name,
            transform = {
                position = transform.position,
                parent = CollidersContainer.transform
            }
        }.transform;

        for (var x = -widthXHalf; x < widthXHalf; x += colliderWidthX) {
            for (var y = -widthYHalf; y < widthYHalf; y += colliderWidthY) {
                var obj = Instantiate(ColliderObjectPrefab, container);
                obj.transform.localScale = new Vector3(colliderWidthX, colliderWidthY, widthZ);
                obj.transform.localPosition = new Vector3(x + colliderWidthX / 2f, y + colliderWidthY / 2f, 0f);
            }
        }

        mainCollider.enabled = false;
    }

}
