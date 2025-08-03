using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MixColorSystem : MonoBehaviour
{
    public static bool success = false;
    private void OnEnable()
    {
        ActionSystem.AttachPerformer<MixColorAG>(MixColorPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<MixColorAG>();
    }

    private IEnumerator MixColorPerformer(MixColorAG mixColorAG)
    {
        foreach (var target in mixColorAG.Targets)
        {
            int sprite_idx = target.SpriteIdx;
            int my_idx = mixColorAG.MyIdx;

            //select target idx
            int target_idx = 100;

            
            switch (my_idx)
            {
                case 0:
                    switch (sprite_idx)
                    {
                        case 1:
                            target_idx = 6; break;
                        case 2:
                            target_idx = 4; break;
                        case 4:
                            target_idx = 7; break;
                    }
                    break;
                case 1:
                    switch (sprite_idx)
                    {
                        case 0:
                            target_idx = 6; break;
                        case 2:
                            target_idx = 3; break;
                        case 5:
                            target_idx = 3; break;
                        case 7:
                            target_idx = 6; break;
                    }
                    break;
                case 2:
                    switch (sprite_idx)
                    {
                        case 0:
                            target_idx = 4; break;
                        case 1:
                            target_idx = 3; break;
                        case 4:
                            target_idx = 5; break;
                        case 7:
                            target_idx = 3; break;
                    }
                    break;
                case 3:
                    switch (sprite_idx)
                    {
                        case 5:
                            target_idx = 2; break;
                    }
                    break;
                case 4:
                    switch (sprite_idx)
                    {
                        case 0:
                            target_idx = 7; break;
                        case 2:
                            target_idx = 5; break;
                        case 6:
                            target_idx = 0; break;
                    }
                    break;
                case 5:
                    switch (sprite_idx)
                    {
                        case 1:
                            target_idx = 3; break;
                        case 3:
                            target_idx = 2; break;
                    }
                    break;
                case 6:
                    switch(sprite_idx)
                    {
                        case 4:
                            target_idx = 0; break;
                        case 7:
                            target_idx = 1; break;
                    }
                    break;
                case 7:
                    switch (sprite_idx)
                    {
                        case 1:
                            target_idx = 6; break;
                        case 2:
                            target_idx = 3; break;
                        case 6:
                            target_idx = 1; break;
                    }
                    break;

            }

            yield return new WaitForSeconds(0.15f);

            //DrawThisCard(target_idx)
            if(target_idx != 100)
            {
                DrawThisCardAG drawThisCardAG = new(target_idx);
                ChangeThisEnemyAG changeThisEnemyAG = new(target_idx, target);
                ActionSystem.Instance.AddReaction(drawThisCardAG);
                ActionSystem.Instance.AddReaction(changeThisEnemyAG);
                HealthSystem.stamina -= 1;
                HealthSystem.stress += 1;
                RenewTextAG renewTextAG = new();
                ActionSystem.Instance.AddReaction(renewTextAG);

            }
            else
            {
                DrawThisCardAG drawThisCardAG = new(my_idx);
                ActionSystem.Instance.AddReaction(drawThisCardAG);
                Debug.Log("Cannot mix");
            }

        }
    }
}
