using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateWithSpeed : MonoBehaviour
{

    public float speed = 0.3f;
    public Transform myTransform;

    void Update()
    {
        myTransform.Rotate(0,speed,0);
    }
}
