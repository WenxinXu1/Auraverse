using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ChangeModeButtonUI : MonoBehaviour
{
    public static int mode = 0;
    public Sprite normal;
    public Sprite highlight;

    private void Start()
    {
        mode = 0;
    }

    private void Update()
    {
        if (mode == 0)
        {
            ChangeSprite(normal);
        }
    }

    public void OnClick()
    {
        if (TurnManageSystem.state == 0)
        {
            if (mode == 0 && HealthSystem.mode_amount > 0)
            {
                mode = 1;
                ChangeSprite(highlight);
            }
            else
            {
                mode = 0;
                ChangeSprite(normal);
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

    public void ChangeSprite(Sprite exSprite)
    {

        Image b = gameObject.GetComponent<Image>();

        if (exSprite != null)
        {
            b.sprite = exSprite;
        }
    }
}
