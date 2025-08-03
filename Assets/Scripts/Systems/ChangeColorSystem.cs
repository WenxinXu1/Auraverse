using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeColorSystem : MonoBehaviour
{
    private void OnEnable()
    {
        ActionSystem.AttachPerformer<ChangeColorAG>(ChangeColorPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<ChangeColorAG>();
    }

    private IEnumerator ChangeColorPerformer(ChangeColorAG changeColorAG)
    {
        foreach (var target in changeColorAG.Targets)
        {
            if(HealthSystem.mode_amount > 0)
            {
                HealthSystem.mode_amount -= 1;
                HealthSystem.stamina -= 2;
                HealthSystem.stress += 2;
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.AddReaction(renewTextAG);
                int sprite_idx = target.SpriteIdx;
                int my_idx = changeColorAG.MyIdx;
                DrawThisCardAG drawThisCardAG = new(sprite_idx);
                ChangeThisEnemyAG changeThisEnemyAG = new(my_idx, target);
                ActionSystem.Instance.AddReaction(drawThisCardAG);
                ActionSystem.Instance.AddReaction(changeThisEnemyAG);
            }
            ChangeModeButtonUI.mode = 0;
            yield return new WaitForSeconds(0.15f);
        }
    }
}
