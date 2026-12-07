using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MalbersAnimations.Scriptables;

public class Test : MonoBehaviour
{
    public IntVar scoreAsset;
    public bool wasTriggered = false;

    private void Update()
    {
        if (scoreAsset.Value == 2 && !wasTriggered)
        {
            wasTriggered = true;
            Debug.Log("We have Won!");
            scoreAsset.Value = 0;
        }
    }
}
