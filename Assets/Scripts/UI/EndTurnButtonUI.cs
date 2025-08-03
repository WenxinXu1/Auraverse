using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndTurnButtonUI : MonoBehaviour
{
    public void OnClick()
    {
        HealthSystem.stress += 2;
        EnermyTurnAG enermyTurnAG = new();
        ActionSystem.Instance.Perform(enermyTurnAG);


    }
}
