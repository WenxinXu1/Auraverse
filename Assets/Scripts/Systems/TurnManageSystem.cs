using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor.UIElements;
using UnityEngine;

public class TurnManageSystem : MonoBehaviour
{
    [SerializeField] private List<CardData> deckData;
    [SerializeField] private CardSystem cardSystem;
    public static int studentCount = 10;
    //0:game state, 1:mid state
    public static int state = -1;
    public static float diversity = 0;

    public TMP_Text student_text;
    public TMP_Text turn_text;
    public TMP_Text diversity_text;
    public TMP_Text pollute_text;
    public TMP_Text performance_text;
    public TMP_Text statima_text;
    public TMP_Text stress_text;
    public TMP_Text satisfaction_text;
    public TMP_Text score_text;
    public TMP_Text origin_text;

    public GameObject GameUI;
    public GameObject MidUI;
    public GameObject GameView;
    public GameObject DetectUI;
    public GameObject ShowUI;
    public GameObject InitView;
    public GameObject FixedUI;
    public GameObject Topbar;
    public GameObject EndView;
    public GameObject EndUI;

    public GameObject EndView0;
    public GameObject EndUI0;

    public static int turnNumber = 1;
    private bool isGameover = false;

    // Start is called before the first frame update
    void Start()
    {
        studentCount = 5;
        state = -1;
        turnNumber = 1;
        isGameover = false;
        StartCoroutine(WaitForDetection());
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyUp(KeyCode.Escape))
        {
            Application.Quit();
        }


        if (studentCount == 0)
        {
            turnNumber++;
            if(turnNumber == 2) studentCount = 10;
            if (turnNumber == 3) studentCount = 15;
            state = 1;
        }
        if(state == 1 && turnNumber <= 3)
        {
            GameUI.SetActive(false);
            GameView.SetActive(false);
            MidUI.SetActive(true);
        }
        else if(state == 0)
        {
            MidUI.SetActive(false);
            GameUI.SetActive(true);
            GameView.SetActive(true);
        }

        if((turnNumber == 4 || HealthSystem.stress >= 20 || HealthSystem.stamina <= 0) && !isGameover)
        {
            isGameover=true;
            state = 2;
            StartCoroutine(cardSystem.CountDiversity());
            GameUI.SetActive(false);
            GameView.SetActive(false);
            EndView0.SetActive(true);
            EndUI0.SetActive(true);
            performance_text.text = (int)((HealthSystem.grade / 3000.0f) * 100 )+ "%";
            if (HealthSystem.stress <= 20)
            {
                stress_text.text = HealthSystem.stress.ToString();
            }
            else
            {
                stress_text.text = "20";
            }
            if(HealthSystem.stamina >= 0)
            {
                statima_text.text = HealthSystem.stamina.ToString();
            }
            else
            {
                statima_text.text = "0";
            }
            satisfaction_text.text = diversity + "%";
            score_text.text = HealthSystem.grade.ToString();
            StartCoroutine(Wait());

        }

    }

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<RenewTurnAG>(RenewTurnPerformer);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<RenewTurnAG>();
    }


    private IEnumerator RenewTurnPerformer(RenewTurnAG renewTurnAG)
    {
        student_text.text = studentCount.ToString();
        turn_text.text = turnNumber + "/3";
        yield return null;
    }

    private IEnumerator WaitForDetection()
    {
        yield return new WaitForSeconds(2f);
        DetectUI.SetActive(false);
        ShowUI.SetActive(true);
        CardSystem.Instance.Setup(deckData);
        DrawCardAG drawCardAG = new(5);
        ActionSystem.Instance.Perform(drawCardAG);
        yield return new WaitForSeconds(5f);
        state = 0;
        InitView.SetActive(false);
        FixedUI.SetActive(true);
        Topbar.SetActive(true);
        yield return cardSystem.ShowHand();
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(5f);
        EndUI0.SetActive(false);
        EndView0.SetActive(false);
        EndView.SetActive(true);
        EndUI.SetActive(true);
        diversity_text.text = diversity + "%";
        pollute_text.text = (100 - diversity) + "%";
        origin_text.text = diversity + "%";
        yield return cardSystem.ShowFinalCard();

    }
}
