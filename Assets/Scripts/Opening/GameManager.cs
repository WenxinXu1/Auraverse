using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int state = 0;
    public static int camerafix = 0;

    public GameObject GeneralUI;
    public GameObject OpenUI;
    public GameObject CharacterUI;
    public GameObject ClassUI;
    public GameObject ConfirmUI;
    public GameObject ConfirmUI2;
    public GameObject ConfirmUI3;
    public GameObject TeachButton;
    public GameObject TeachUI;
    public GameObject GameButton;

    public GameObject TeachReminder;
    public GameObject DoorReminder;
    public GameObject GameReminder;

    public Transform UpperDoor1;
    public Transform UpperDoor2;
    public Transform BottomDoor1;
    public Transform BottomDoor2;

    public Transform UpTarget;
    public Transform BottomTarget;

    public Transform Origin;

    public Transform Player;
    public Transform TeachPos;
    public Transform DoorPos;
    public Transform GamePos;

    private float moveSpeed = 2f;


    private void Start()
    {
        state = 0;

    }

    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            Application.Quit();
        }

        if (state == 0)
        {
            if(Input.GetMouseButtonDown(0))
            {
                OpenUI.SetActive(false);
                CharacterUI.SetActive(true);
                state = 1;
            }
        }
        if(state == 2)
        {
            CharacterUI.SetActive(false);
            ClassUI.SetActive(true);
        }
        if(state == 3)
        {
            ClassUI.SetActive(false);
            GeneralUI.SetActive(false);
            if(GameData.classValue == 1)
            {
                ConfirmUI.SetActive(true);
            }
            else if(GameData.classValue == 2)
            {
                ConfirmUI2.SetActive(true);
            }
            else
            {
                ConfirmUI3.SetActive(true);
            }

        }
        if(state == 4)
        {
            ConfirmUI.SetActive(false);
            ConfirmUI2.SetActive(false);
            ConfirmUI3.SetActive(false);
            TeachReminder.SetActive(true);
            state = 5;
        }
        if(state == 5)
        {
            float distance = Vector3.Distance(Player.position, TeachPos.position);
            if(distance < 10f)
            {
                TeachReminder.SetActive(false);
                TeachUI.SetActive(true);
                camerafix = 1;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                TeachReminder.SetActive(true);
                TeachUI.SetActive(false);
                camerafix = 0;
            }

        }
        if(state == 6)
        {
            TeachReminder.SetActive(false);
            TeachUI.SetActive(true);
        }
        if(state == 7)
        {
            TeachUI.SetActive(false);
            TeachButton.SetActive(false);
            DoorReminder.SetActive(true);
            float distance = Vector3.Distance(Player.position, DoorPos.position);
            if (distance < 10f)
            {
                DoorReminder.SetActive(false);
                GameReminder.SetActive(true);
                StartCoroutine(MoveToTarget(UpperDoor1, UpTarget));
                StartCoroutine(MoveToTarget(UpperDoor2, UpTarget));
                StartCoroutine(MoveToTarget(BottomDoor1, BottomTarget));
                StartCoroutine(MoveToTarget(BottomDoor2, BottomTarget));
            }

            float distance1 = Vector3.Distance(Player.position, GamePos.position);
            if(distance1 < 10f)
            {
                GameButton.SetActive(true);
                camerafix = 1;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                GameButton.SetActive(false);
                camerafix = 0;
            }

        }


    }

    IEnumerator MoveToTarget(Transform myPos, Transform targetPosition)
    {
        float progress = 0f;
        Vector3 startPos = myPos.position;

        while (progress < 1f)
        {
            progress += Time.deltaTime * moveSpeed;
            myPos.position = Vector3.Lerp(startPos, targetPosition.position, progress);
            yield return null; // 等待下一帧
        }

        // 确保最终位置精确
        myPos.position = targetPosition.position;
    }
}
