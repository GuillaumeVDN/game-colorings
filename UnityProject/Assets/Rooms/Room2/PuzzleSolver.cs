using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class PuzzleSolverVR : MonoBehaviour
{
    public GameObject[] plates;
    public int[] solution = new int[] { 2, 1, 3, 1, 2 };

    private int currentSelection = 0;
    private XRInputSubsystem input;

    void Start()
    {
        input = GetInputSubsystem();
    }

    void Update()
    {
        if (input.TryGetFeatureValue(CommonUsages.primaryButton, out bool primaryButtonPressed) && primaryButtonPressed)
        {
            // Vérifier si la plaque sélectionnée est la bonne couleur pour la position actuelle
            if (plates[currentSelection].GetComponent<Plate>().colorIndex == solution[currentSelection])
            {
                currentSelection++;

                // Vérifier si le joueur a trouvé tous les plaques nécessaires
                if (currentSelection == solution.Length)
                {
                    Debug.Log("Félicitations, vous avez réussi !");
                }
            }
            else
            {
                // Réinitialiser la sélection
                currentSelection = 0;

                // Téléporter le joueur à la position initiale
                transform.position = Vector3.zero;
                transform.rotation = Quaternion.identity;

                Debug.Log("Désolé, ce n'est pas la bonne solution.");
            }
        }
    }


    XRInputSubsystem GetInputSubsystem()
    {
        foreach (var subsystem in SubsystemManager.GetInstances<XRInputSubsystem>())
        {
            return subsystem;
        }

        return null;
    }
}