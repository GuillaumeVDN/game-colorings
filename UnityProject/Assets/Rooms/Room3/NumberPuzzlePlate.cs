using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumberPuzzlePlate : MonoBehaviour {

    [SerializeField] private bool isCorrect;
    [SerializeField] private int step;
    
    void Start() {
        
    }

    
    void Update() {
        
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if(isCorrect)
                NumberPuzzleManager.Instance.Correct(step);
            if(!isCorrect)
                NumberPuzzleManager.Instance.Incorrect();
        }
    }
}
