using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RingCamera : MonoBehaviour {

    
    [SerializeField] private Camera ringCamera;
    [SerializeField] private GameObject ringView;

    [SerializeField] private int cameraResolution = 480;
    
    private RenderTexture ringViewTexture;

    void Start() {
        
    }

    
    void Update() {
        ringViewTexture = new RenderTexture(cameraResolution, cameraResolution, 0);
        ringCamera.targetTexture = ringViewTexture;
        ringView.GetComponent<MeshRenderer>().material.mainTexture = ringViewTexture;
    }

}
