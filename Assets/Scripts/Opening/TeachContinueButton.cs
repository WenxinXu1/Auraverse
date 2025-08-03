using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeachContinueButton : MonoBehaviour
{
    public void OnClick()
    {
        GameManager.state = 7;
    }
}
