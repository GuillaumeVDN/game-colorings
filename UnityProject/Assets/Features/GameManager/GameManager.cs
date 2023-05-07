using UnityEngine;

public class GameManager : MonoBehaviour {

    public static GameManager INST { get; private set; }
    public void Start() {
        INST = this;
    }

    [SerializeField] private Transform Pedestal;
    [SerializeField] private GameObject[] CompletedLevelRings;
    
    private GameObject _currentRing;
    
    private int CurrentLevel = 0;
    
    public delegate void LevelChanged(int level);
    public event LevelChanged OnLevelChanged;
    
    public void NextLevel() {
        if (CurrentLevel >= 4)
            throw new System.Exception("No more levels");
        
        AddRingPart();
        OnLevelChanged?.Invoke(CurrentLevel);
    }

    private void AddRingPart() {
        if (_currentRing)
            Destroy(_currentRing);
        Instantiate(CompletedLevelRings[CurrentLevel], Pedestal.position, Pedestal.rotation);
        CurrentLevel++;
    }

}
