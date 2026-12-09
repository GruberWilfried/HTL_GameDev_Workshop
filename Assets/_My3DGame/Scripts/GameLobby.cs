using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameLobby : MonoBehaviour
{
    public TMP_Text tmp_Text;
    public TMP_Text tmp_Orientation;

    // Start is called before the first frame update
    void Update()
    {
        tmp_Orientation.text = Screen.orientation.ToString();
        //if (Screen.orientation == ScreenOrientation.LandscapeLeft || Screen.orientation == ScreenOrientation.LandscapeRight)
        //{
        //    tmp_Orientation.text = "Landscape";
        //}
        //else if (Screen.orientation == ScreenOrientation.)
        //{

        ////}
        ////{
        ////    tmp_Orientation.text = "Portrait";
        //}

    }

    public void StartPC()
    {
        SceneManager.LoadScene("BaseLevel");
        SceneManager.LoadScene("Character_PC",LoadSceneMode.Additive);
    }

    public void StartSmartphone()
    {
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
