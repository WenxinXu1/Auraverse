using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedicineButtonUI : MonoBehaviour
{
    public void OnClick()
    {
        if(TurnManageSystem.state == 0)
        {
            if (HealthSystem.medicine_amout > 0 && (HealthSystem.stamina < 20 || HealthSystem.stress > 0))
            {
                HealthSystem.medicine_amout -= 1;
                if (HealthSystem.stamina < 20)
                {
                    HealthSystem.stamina += 1;
                }
                if (HealthSystem.stress > 0)
                {
                    HealthSystem.stress -= 1;
                }
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.Perform(renewTextAG);
            }
        }
        else
        {
            if(HealthSystem.money >= 100)
            {
                HealthSystem.money -= 100;
                HealthSystem.medicine_amout += 1;
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.Perform(renewTextAG);
            }
        }
        
        
    }
}
