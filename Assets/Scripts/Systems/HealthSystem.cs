using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] private List<GameObject> stressLoader;
    [SerializeField] private List<GameObject> staminaLoader;
    public Sprite highlight;
    public Sprite normal;

    public SpriteRenderer targetSprite;

    public static int stamina = 20;
    public static int stress = 0;
    public static int money = 1000;
    public static int grade = 0;

    public static int medicine_amout = 3;
    public static int meditation_amount = 1;
    public static int mode_amount = 3;

    public TMP_Text stamina_text;
    public TMP_Text stress_text;
    public TMP_Text money_text;
    public TMP_Text grade_text;
    public TMP_Text medicine_text;
    public TMP_Text meditation_text;
    public TMP_Text mode_text;
    public TMP_Text medicine_text1;
    public TMP_Text meditation_text1;
    public TMP_Text mode_text1;
    // Start is called before the first frame update
    void Start()
    {
        stamina = 20;
        stress = 0;
        medicine_amout = 3;
        meditation_amount = 1;
        mode_amount = 3;
    }

    private void Update()
    {
        Color color = targetSprite.color;
        if ((stress >= 10 && stress < 15) || (stamina <= 10  && stamina > 5))
        {
            color.a = 0.2f;
        }
        else if(stress >= 15 || stamina <= 5)
        {
            color.a = 1f;
        }
        else
        {
            color.a = 0f;
        }

        targetSprite.color = color;

        if(stress == 20 || stamina == 0)
        {
            stamina--;
            stress++;
            TurnManageSystem.turnNumber = 4;

        }

        
    }

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<RenewTextAG>(RenewTextPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<RenewTextAG>();
    }


    private IEnumerator RenewTextPerformer(RenewTextAG renewTextAG)
    {
        stamina_text.text = stamina + "/20";
        stress_text.text = stress + "/20";
        money_text.text = money.ToString();
        grade_text.text = grade.ToString();
        medicine_text.text = medicine_amout.ToString();
        meditation_text.text = meditation_amount.ToString();
        mode_text.text = mode_amount.ToString();
        medicine_text1.text = medicine_amout.ToString();
        meditation_text1.text = meditation_amount.ToString();
        mode_text1.text = mode_amount.ToString();


        int idx = stress / 2;
        for (int i = 0; i < idx; i++)
        {
            ChangeSprite(highlight, stressLoader[i]);
        }
        for (int i = 9; i >= idx; i--)
        {
            ChangeSprite(normal, stressLoader[i]);
        }


        int idx1 = stamina / 2;
        for (int i = 9; i >= idx1; i--)
        {
            ChangeSprite(normal, staminaLoader[i]);
        }
        for (int i = 0; i < idx1; i++)
        {
            ChangeSprite(highlight, staminaLoader[i]);
        }
 

        yield return null;
    }

    public void ChangeSprite(Sprite exSprite, GameObject gameObject)
    {

        SpriteRenderer b = gameObject.GetComponent<SpriteRenderer>();

        if (exSprite != null)
        {
            b.sprite = exSprite;
        }
    }
}
