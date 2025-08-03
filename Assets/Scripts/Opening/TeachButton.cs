using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeachButton : MonoBehaviour
{
    public void OnClick()
    {
        GameManager.state = 6;
    }
}
