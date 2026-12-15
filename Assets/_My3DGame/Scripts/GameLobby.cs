using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class GameLobby : MonoBehaviour
{
    [Header("Setup")]
    public List<Workshop> workshops;

    [Header("UI Elements")]

    public TMP_Dropdown dropWorkshops;
    public TMP_Dropdown dropParticipants;

    public TMP_Text tmp_Text;
    public TMP_Text tmp_Orientation;

    private void Start()
    {
        dropWorkshops.options.Clear();
        dropWorkshops.onValueChanged.AddListener(CreateParticipants);

        for (int i = 0; i < workshops.Count; i++)
        {
            var data = new TMP_Dropdown.OptionData();
            data.text = workshops[i].name;
            dropWorkshops.options.Add(data);

        }

        if (workshops.Count > 0)
        {
            CreateParticipants(0);
        }
    }


    void CreateParticipants(int id)
    {
        dropParticipants.options.Clear();

        for (int i = 0; i < workshops[id].participants.Count; i++)
        {
            var data = new TMP_Dropdown.OptionData();
            data.text = workshops[id].participants[i].id;
            dropParticipants.options.Add(data);
        }

        dropParticipants.SetValueWithoutNotify(0);
        dropParticipants.RefreshShownValue();
    }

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
#if UNITY_WEBGL && !UNITY_EDITOR
        PCLevelControls.RequestCursorLock();
        Screen.fullScreen = true;
#endif
        Launch(false);
    }

    public void StartSmartphone()
    {
        Launch(true);
    }

    private void Launch(bool mobile)
    {
        var participant = workshops[dropWorkshops.value].participants[dropParticipants.value];
        string level = string.IsNullOrEmpty(participant.sceneName) ? "BaseLevel" : participant.sceneName;
#if !UNITY_WEBGL || UNITY_EDITOR
        Screen.fullScreen = true;
#endif
        if (participant.levelLoadsPlayer)
            WorkshopLevelPlayer.SelectControls(level, mobile);
        SceneManager.LoadScene(level);
        if (!participant.levelLoadsPlayer)
            SceneManager.LoadScene(mobile ? WorkshopLevelPlayer.MobileCharacterScene : PCLevelControls.CharacterScene,
                LoadSceneMode.Additive);
    }

    public void StartGame()
    {
        if (WorkshopLevelPlayer.UseMobileControls)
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

[Serializable]
public class Workshop
{
    public string name;
    public List<Participants> participants;



}

[Serializable]
public class Participants
{
    public string id;
    public string sceneName;
    public bool levelLoadsPlayer;
}

