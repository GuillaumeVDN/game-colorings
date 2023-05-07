using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour {

    public static GameManager INST { get; private set; }
    public void Start() {
        INST = this;
    }

    //1st blue
    //2nd blue
    //3rd red
    //4th mixed => magenta ?
    
    [SerializeField] private Transform Pedestal;
    [SerializeField] private GameObject[] CompletedLevelRings;

    [Header("Materials")]
    [SerializeField] private Material defaultMaterial;
    [SerializeField] private Material redMaterial;
    [SerializeField] private Material blueMaterial;
    [SerializeField] private Material magentaMaterial;

    [Header("Layers")]
    [SerializeField] private int defaultLayer = 0;
    [SerializeField] private int redLayer = 8;
    [SerializeField] private int blueLayer = 7;
    [SerializeField] private int magentaLayer = 10;
    
    [SerializeField] private GameObject[] levelWalls;

    [SerializeField] private GameObject explosionPrefab;

    public Camera playerCamera;

    private GameObject _currentRing;
    
    private int CurrentLevel = 0;
    
    public delegate void LevelChanged(int level);
    public event LevelChanged OnLevelChanged;
    
    public void NextLevel() {
        if (CurrentLevel >= 3) {
            StartCoroutine(WaitForCreateExplosion());
        }
            
        
        AddRingPart();
        OnLevelChanged?.Invoke(CurrentLevel);
        ChangeWall();
    }

    private void AddRingPart() {
        if (_currentRing)
            Destroy(_currentRing);
        _currentRing = Instantiate(CompletedLevelRings[CurrentLevel], Pedestal.position, Pedestal.rotation);
        CurrentLevel++;
    }

    private void ChangeWall() {
        //change previous wall back
        GameObject prev = levelWalls[CurrentLevel - 1];
        prev.layer = defaultLayer;
        prev.GetComponent<Renderer>().material = defaultMaterial;

        if (CurrentLevel < 4) {
            //change next wall
            GameObject next = levelWalls[CurrentLevel];
            if (CurrentLevel == 1) {
                next.layer = blueLayer;
                next.GetComponent<Renderer>().material = blueMaterial;
            }
            if (CurrentLevel == 2) {
                next.layer = redLayer;
                next.GetComponent<Renderer>().material = redMaterial;
            }

            if (CurrentLevel == 3) {
                next.layer = magentaLayer;
                next.GetComponent<Renderer>().material = magentaMaterial;
            }
        }
    }

    private IEnumerator WaitForCreateExplosion() {
        yield return new WaitForSeconds(4);
        Instantiate(explosionPrefab, _currentRing.transform.position, _currentRing.transform.rotation);
    }
    
}
