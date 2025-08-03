using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeditationButtonUI : MonoBehaviour
{
    public void OnClick()
    {
        if(TurnManageSystem.state == 0)
        {
            if (HealthSystem.meditation_amount > 0 && (HealthSystem.stamina < 20 || HealthSystem.stress > 0))
            {
                HealthSystem.meditation_amount -= 1;
                HealthSystem.stamina += 7;
                HealthSystem.stress -= 7;
                if (HealthSystem.stamina > 20)
                {
                    HealthSystem.stamina = 20;
                }
                if (HealthSystem.stress < 0)
                {
                    HealthSystem.stress = 0;
                }
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.Perform(renewTextAG);
            }
        }
        else
        {
            if(HealthSystem.money >= 500)
            {
                HealthSystem.money -= 500;
                HealthSystem.meditation_amount += 1;
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.Perform(renewTextAG);
            }
            
        }
        
        
    }
}
