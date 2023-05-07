using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class NumberPuzzleManager : MonoBehaviour {

    [SerializeField] private GameObject winDestroy;
    [SerializeField] private int totalSteps = 3;
    [SerializeField] private Transform resetTransform;
    [SerializeField] private GameObject player;

    [SerializeField] private AudioSource sourceWrong;
    
    [SerializeField] private AudioSource sourceGood;

    public static NumberPuzzleManager Instance { get; private set; }
    
    private int _currentStep = 0;
    
    // Start is called before the first frame update
    void Start() {
        Instance = this;
        sourceWrong = GetComponent<AudioSource>();
        sourceGood = GetComponent<AudioSource>();
    }

    public void Correct(int step) {
        if (step == totalSteps) {
            Win();
        }
        else if (step == _currentStep) {
            _currentStep++;
        }
        else {
            Incorrect();
        }
    }

    public void Incorrect() {
        sourceWrong.Play();
        _currentStep = 0;
        
        //reset player to start of room
        player.transform.position = resetTransform.position;
    }

    private void Win() {
        sourceGood.Play();
        Destroy(winDestroy);
        Destroy(this);
    }
}
