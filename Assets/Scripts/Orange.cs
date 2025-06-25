using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Orange : MonoBehaviour
{
    public float threshold = 30.0f;

    private bool isDragging = false;
    private Rigidbody rb;
    private Vector3 mouseWorldPos;
    private Vector3 original_position;
    private float speed = 15f;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        original_position = rb.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        mouseWorldPos = Input.mousePosition;
        Vector3 objectWorldPos = Camera.main.WorldToScreenPoint(transform.position);

        // 计算世界空间中的距离
        float distance = Vector3.Distance(mouseWorldPos, objectWorldPos);

        if (distance < threshold)
        {
            //Debug.Log("Selected");
        }
        else
        {
            //Debug.Log("Not selected");
        }


    }
    void OnMouseDown()
    {
        original_position = rb.transform.position;
        isDragging = true;
        rb.isKinematic = false;
        //Debug.Log("Dragging");
    }

    void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 temp_pos = GetMouseWorldPos();
            temp_pos.x = temp_pos.x * 30;
            temp_pos.y = temp_pos.y * 30;
            Vector3 newPosition = temp_pos;
            rb.MovePosition(newPosition);

            //Debug.Log(temp_pos);
        }
    }

    void OnMouseUp()
    {
        isDragging = false;
        //rb.isKinematic = false; // 恢复物理效果
        MaterialManager.click_color = true;
        StartCoroutine(MoveToTarget());
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Camera.main.nearClipPlane;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    private void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(MoveToTarget());
    }

    IEnumerator MoveToTarget()
    {
        while (Vector3.Distance(transform.position, original_position) > 0.1f)
        {
            // 计算移动方向
            Vector3 direction = (original_position - transform.position).normalized;

            // 每帧移动
            transform.position += direction * speed * Time.deltaTime;

            yield return null; // 等待下一帧
        }

        // 到达目标后的逻辑（可选）
        rb.velocity = Vector3.zero;
    }



}
