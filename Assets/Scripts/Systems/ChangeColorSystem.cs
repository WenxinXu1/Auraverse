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
            int sprite_idx = target.SpriteIdx;
            int my_idx = changeColorAG.MyIdx;
            DrawThisCardAG drawThisCardAG = new(sprite_idx);
            ChangeThisEnemyAG changeThisEnemyAG = new(my_idx, target);
            ActionSystem.Instance.AddReaction(drawThisCardAG);
            ActionSystem.Instance.AddReaction(changeThisEnemyAG);
            yield return new WaitForSeconds(0.15f);
        }
    }
}
