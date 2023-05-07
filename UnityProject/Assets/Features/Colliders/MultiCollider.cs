using System.Collections;
using UnityEngine;

public class MultiCollider : MonoBehaviour {
    
    [SerializeField] private GameObject ColliderObjectPrefab;
    [SerializeField] private Axis DepthAxis = Axis.Z;

    private void Start() => StartCoroutine(SplitColliders());

    IEnumerator SplitColliders() {
        // save rotation and reset it to calculate colliders at first
        var rotation = transform.rotation;
        transform.rotation = Quaternion.identity;

        yield return new WaitForSeconds(.001f);

        // calculate total bounds and step colliders size
        var isDepthZ = DepthAxis == Axis.Z;
        var mainCollider = GetComponent<BoxCollider>();

        var bounds = mainCollider.bounds;
        var widthX = isDepthZ ? bounds.max.x - bounds.min.x : bounds.max.z - bounds.min.z;
        var widthXHalf = widthX / 2f;
        var widthY = bounds.max.y - bounds.min.y;
        var widthYHalf = widthY / 2f;
        var widthZ = isDepthZ ? bounds.max.z - bounds.min.z : bounds.max.x - bounds.min.x;

        var colliderBounds = ColliderObjectPrefab.GetComponent<BoxCollider>().bounds;
        var colliderWidthX = colliderBounds.max.x - colliderBounds.min.x;
        var colliderWidthY = colliderBounds.max.y - colliderBounds.min.y;

        if (colliderWidthX <= 0f || colliderWidthY <= 0f)
            throw new UnityException("Collider width is 0, don't use prefab here");

        // create container for colliders so they're organized
        var container = new GameObject {
            name = "MultiCollider_" + name,
            transform = {
                parent = transform,
                localPosition = Vector3.zero,
                localRotation = Quaternion.identity,
                localScale = new(1f / transform.localScale.x, 1f / transform.localScale.y, 1f / transform.localScale.z)
            }
        }.transform;

        for (var x = -widthXHalf; x < widthXHalf; x += colliderWidthX) {
            for (var y = -widthYHalf; y < widthYHalf; y += colliderWidthY) {
                var obj = Instantiate(ColliderObjectPrefab, container);

                var scaleX = colliderWidthX;
                var scaleZ = widthZ;

                var posX = x + colliderWidthX / 2f;
                var posZ = 0f;

                obj.transform.localScale = new Vector3(
                    isDepthZ ? scaleX : scaleZ,
                    colliderWidthY,
                    isDepthZ ? scaleZ : scaleX
                );
                obj.transform.localPosition = new Vector3(
                    isDepthZ ? posX : posZ,
                    y + colliderWidthY / 2f,
                    isDepthZ ? posZ : posX
                );
            }
        }

        // reset and apply rotation and disable main collider
        yield return new WaitForSeconds(.001f);
        transform.rotation = rotation;

        mainCollider.enabled = false;
    }

    public enum Axis {
        X,
        Z,
    }
}