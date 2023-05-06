using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class RingManager : MonoBehaviour {

    public static RingManager INST { get; private set; }
    public void Start() {
        INST = this;
    }

    [SerializeField] public GameObject[] RingPrefabs;
    
    [NonSerialized] public List<Ring> UnlockedRings = new();
    public delegate void RingUnlocked(Ring ring);
    public event RingUnlocked OnRingUnlocked;

    public void UnlockRedRing(HoverEnterEventArgs args) => UnlockRing(args, Ring.Red);
    public void UnlockBlueRing(HoverEnterEventArgs args) => UnlockRing(args, Ring.Blue);
    public void UnlockGreenRing(HoverEnterEventArgs args) => UnlockRing(args, Ring.Green);
    
    private void UnlockRing(HoverEnterEventArgs args, Ring ring) {
        Debug.Log("Unlocked ring " + ring);
        if (UnlockedRings.Contains(ring))
            throw new System.Exception("Ring already unlocked");
        UnlockedRings.Add(ring);
        OnRingUnlocked?.Invoke(ring);
        Destroy(args.interactableObject.transform.gameObject);
    }

    public enum Ring {
        Red,
        Blue,
        Green,
    }

}
