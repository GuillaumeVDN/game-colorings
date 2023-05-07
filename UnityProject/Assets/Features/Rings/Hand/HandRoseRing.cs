using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class HandRoseRing : MonoBehaviour {
    
    [SerializeField] private Transform AttachPoint;
    [SerializeField] private AudioSource source;
    
    private GameObject _currentRing;

    void Start()
    {
        source = GetComponent<AudioSource>();
    }
    public void AttachObject(HoverEnterEventArgs args) {
        args.interactableObject.transform.gameObject.transform.position = AttachPoint.position;
        args.interactableObject.transform.gameObject.transform.SetParent(AttachPoint);
        source.Play();
    }
}
