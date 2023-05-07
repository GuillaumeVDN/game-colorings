using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;

public class NumberPuzzleManagerV2 : MonoBehaviour {

    [SerializeField] private GameObject winDestroy;
    [SerializeField] private AudioSource sourceWrong;
    [SerializeField] private AudioSource sourceGood;

    private int _step = 0;
    private int[] _code = new []{1, 3, 1};

    public void Button1Pressed() {
        CheckIfCorrect(1);
        CheckIfDone();
    }
    
    public void Button2Pressed() {
        CheckIfCorrect(2);
        CheckIfDone();
    }
    
    public void Button3Pressed() {
        CheckIfCorrect(3);
        CheckIfDone();
    }

    private void CheckIfCorrect(int i) {
        if (_code[_step] == i) {
            _step++;
        }else {
            sourceWrong.Play();
        }
    }

    private void CheckIfDone() {
        if (_step == 3) {
            sourceGood.Play();
            Destroy(winDestroy);
            Destroy(this);
        }
    }
}
