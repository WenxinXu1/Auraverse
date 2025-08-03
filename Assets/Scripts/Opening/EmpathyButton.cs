using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EmpathyButton : MonoBehaviour
{
    public void OnClick()
    {
        GameManager.state = 3;
        GameData.classValue = 2;
    }
}
