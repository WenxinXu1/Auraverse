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
        if (TurnManageSystem.state == 0)
        {
            if (mode == 0)
            {
                mode = 1;
            }
            else
            {
                mode = 0;
            }
        }
        else
        {
            if(HealthSystem.money >= 200)
            {
                HealthSystem.money -= 200;
                HealthSystem.mode_amount += 1;
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.Perform(renewTextAG);
            }
        }

        
    }
}
