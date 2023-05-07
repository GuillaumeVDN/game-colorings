using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class HandRingCycle : MonoBehaviour {
    
    [SerializeField] private Transform AttachPoint;

    private bool _foundDevice = false;
    private InputDevice _switchDevice;
    
    private int _currentRingIndex = -1;
    private GameObject _currentRing;
    private GameObject[] _unlockedRingsPrefabs = {};
    
    private DateTime _lastSwitchTime = DateTime.MinValue;
    
    private void Start() {
        RingManager.INST.OnRingUnlocked += _ => {
            _unlockedRingsPrefabs = RingManager.INST.UnlockedRings.ConvertAll(ring => RingManager.INST.RingPrefabs[(int) ring]).ToArray();
            _currentRingIndex = _unlockedRingsPrefabs.Length - 1;
            AttachCurrentObject();
        };
    }

    private void Update() {
        // find left controller
        if (!_foundDevice) {
            var devices = new List<InputDevice>();
            InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Left, devices);
            if (devices.Count == 0) {
                //Debug.Log("Couldn't find left controller");
                return;
            }
            _switchDevice = devices[0];
            _foundDevice = true;
        }
        
        // switch to next object on button press
        if (_switchDevice.TryGetFeatureValue(CommonUsages.primaryButton, out var pressed)) {
            if (pressed && (DateTime.Now - _lastSwitchTime).TotalSeconds > .5f) {
                _lastSwitchTime = DateTime.Now;
                SwitchNextObject();
            }
        } else {
            //Debug.Log("Couldn't get feature value");
        }
    }

    public void SwitchNextObject() {
        if (_unlockedRingsPrefabs.Length == 0)
            return;
        
        _currentRingIndex = (_currentRingIndex + 1) % _unlockedRingsPrefabs.Length;
        AttachCurrentObject();
        Debug.Log("Switched to " + _currentRingIndex);
    }

    public void AttachCurrentObject() {
        if (_currentRing)
            Destroy(_currentRing);
        _currentRing = Instantiate(_unlockedRingsPrefabs[_currentRingIndex], AttachPoint);
    }

}
