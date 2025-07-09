using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageSystem : MonoBehaviour
{

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<DealDamageAG>(DealDamagerPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DealDamageAG>();
    }

    private IEnumerator DealDamagerPerformer(DealDamageAG dealDamageAG)
    {
        foreach (var target in dealDamageAG.Targets)
        {
            target.Damage(dealDamageAG.Amount);
            Debug.Log(target.CurrentHealth);
            yield return new WaitForSeconds(0.15f);
            if(target.CurrentHealth <= 0)
            {
                if(target is EnermyView enermyView)
                {
                    KillEnemyAG killEnemyAG = new(enermyView);
                    ActionSystem.Instance.AddReaction(killEnemyAG);
                }
                else
                {
                    //other
                }
            }
        }

    }
}
