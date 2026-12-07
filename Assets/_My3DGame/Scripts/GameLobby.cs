using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameLobby : MonoBehaviour
{
    public TMP_Text tmp_Text;

    // Start is called before the first frame update
    void Start()
    {
        if (Application.isMobilePlatform)
        {
            tmp_Text.text = "Smartphone";
        }
        else
        {
            tmp_Text.text = "PC";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
