using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameLobby : MonoBehaviour
{
    public TMP_Text tmp_Text;

    // Start is called before the first frame update
    void Start()
    {

    }

    public void StartPC()
    {
        //SceneManager.LoadScene("");
        SceneManager.LoadScene("BaseLevel");
        SceneManager.LoadScene("Character_PC",LoadSceneMode.Additive);
    }

    public void StartSmartphone()
    {
        //SceneManager.LoadScene("");
        SceneManager.LoadScene("BaseLevel");
        SceneManager.LoadScene("Character_Smartphone", LoadSceneMode.Additive);
    }

    public void StartGame()
    {
        if (Application.isMobilePlatform)
        {
            tmp_Text.text = "Smartphone";
            StartSmartphone();
        }
        else
        {
            tmp_Text.text = "PC";
            StartPC();
        }
    }
}
