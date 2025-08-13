using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Mouse Settings")]
    public float mouseSensitivity = 100f;
    public Transform playerBody; // 角色的父物体（用于水平旋转）
    public Transform cameraHolder; // 摄像机的直接父物体（用于垂直旋转）

    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    private float xRotation = 0f;
    private Rigidbody rb;

    void Start()
    {
        // 隐藏并锁定鼠标
        rb = GetComponent<Rigidbody>();
        //Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if(GameManager.state >= 5)
        {
            if (GameManager.camerafix != 1)
            {
                HandleMouseLook();
                Cursor.lockState = CursorLockMode.Locked;
            }
           
            HandleMovement();
            //Cursor.lockState = CursorLockMode.Confined;
        }
        
    }

    void HandleMouseLook()
    {
        // 获取鼠标输入
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // 垂直旋转（限制角度避免翻转）
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cameraHolder.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // 水平旋转（旋转整个角色）
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void HandleMovement()
    {

        float moveForward = Input.GetAxis("Vertical");
        float moveSideways = Input.GetAxis("Horizontal");
        Vector3 moveDirection = (transform.forward * moveForward + transform.right * moveSideways).normalized;

        // 应用移动（Rigidbody 需要用 MovePosition 或 AddForce）
        Vector3 targetVelocity = moveDirection * moveSpeed;
        rb.velocity = new Vector3(targetVelocity.x, rb.velocity.y, targetVelocity.z);
    }
}
