using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour {
    private LayerMask emptyMask = new();
    
    private void OnTriggerEnter(Collider other) {
        GameManager.INST.playerCamera.cullingMask = emptyMask;
        GameManager.INST.playerCamera.clearFlags = CameraClearFlags.SolidColor;
        GameManager.INST.playerCamera.backgroundColor = Color.black;
    }
}
