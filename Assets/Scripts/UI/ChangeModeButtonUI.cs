using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeModeButtonUI : MonoBehaviour
{
    public static int mode = 0;

    private void Start()
    {
        mode = 0;
    }

    public void OnClick()
    {
        if (mode == 0)
        {
            mode = 1;
        }
        else
        {
            mode = 0;
        }
        Debug.Log(mode);
    }
}
