
using UnityEngine;
using MalbersAnimations.Scriptables;

public class WinScreen : MonoBehaviour
{
    public IntVar coins;
    public GameObject winScreen;

    void Update()
    {
        if (coins.Value == 10)
        {
            winScreen.SetActive(true);
            Debug.Log("Winscreen anzeigen!");
        }
    }
}
