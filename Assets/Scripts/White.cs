using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class White : MonoBehaviour
{
    public float threshold = 30.0f;
    public List<Material> materials;

    public static int next_color = 100;
    public static bool isCollide = false;

    private bool isDragging = false;
    private bool isCombined = false;
    private Rigidbody rb;
    private Vector3 mouseWorldPos;
    private Renderer rend;
    private float material_index;
    private Vector3 original_position;
    private float speed = 15f;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        material_index = 7;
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
            isCombined = false;
            //Debug.Log("Not selected");
        }




    }
    void OnMouseDown()
    {
        original_position = rb.transform.position;
        isDragging = true;
        isCombined = false;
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
        isCombined = true;
        MaterialManager.click_color = true;
        StartCoroutine(MoveToTarget());
        //rb.isKinematic = false; // 恢复物理效果
    }

    private Vector3 GetMouseWorldPos()
    {
        Vector3 mousePoint = Input.mousePosition;
        mousePoint.z = Camera.main.nearClipPlane;
        return Camera.main.ScreenToWorldPoint(mousePoint);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isCombined && material_index == 0)
        {
            if (collision.transform.tag == "Blue")
            {
                //Debug.Log("blue");
                ChangeColor(4);

            }

            if (collision.transform.tag == "Yellow")
            {
                //Debug.Log("yellow");
                ChangeColor(6);

            }

            if (collision.transform.tag == "Violet")
            {
                //Debug.Log("violet");
                ChangeColor(7);

            }
        }

        if (isCombined && material_index == 1)
        {
            if (collision.transform.tag == "White")
            {
                //Debug.Log("white");
                ChangeColor(6);

            }

            if (collision.transform.tag == "Blue")
            {
                //Debug.Log("blue");
                ChangeColor(3);

            }

            if (collision.transform.tag == "Indigo")
            {
                //Debug.Log("indigo");
                ChangeColor(3);

            }

            if (collision.transform.tag == "Red")
            {
                //Debug.Log("red");
                ChangeColor(6);

            }
        }

        if (isCombined && material_index == 2)
        {
            if (collision.transform.tag == "White")
            {
                //Debug.Log("white");
                ChangeColor(3);

            }

            if (collision.transform.tag == "Red")
            {
                //Debug.Log("red");
                ChangeColor(4);

            }

            if (collision.transform.tag == "Violet")
            {
                //Debug.Log("violet");
                ChangeColor(5);

            }

            if (collision.transform.tag == "Yellow")
            {
                //Debug.Log("yellow");
                ChangeColor(3);

            }
        }

        if (isCombined && material_index == 4)
        {
            if (collision.transform.tag == "Red")
            {
                //Debug.Log("red");
                ChangeColor(7);

            }

            if (collision.transform.tag == "Blue")
            {
                //Debug.Log("blue");
                ChangeColor(5);

            }
        }

        if (isCombined && material_index == 5)
        {
            if (collision.transform.tag == "Yellow")
            {
               // Debug.Log("yellow");
                ChangeColor(3);

            }
        }

        if (isCombined && material_index == 7)
        {
            if (collision.transform.tag == "Blue")
            {
                //Debug.Log("Blue");
                ChangeColor(3);

            }

            if (collision.transform.tag == "Yellow")
            {
                //Debug.Log("yellow");
                ChangeColor(6);
                

            }
        }
        StartCoroutine(MoveToTarget());
        isCollide = true;
        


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

    public IEnumerator Change(Vector3 target_position)
    {
        while (Vector3.Distance(transform.position, target_position) > 0.1f)
        {
            // 计算移动方向
            Vector3 direction = (target_position - transform.position).normalized;

            // 每帧移动
            transform.position += direction * speed * Time.deltaTime;

            yield return null;
        }

        // 到达目标后的逻辑（可选）
        rb.velocity = Vector3.zero;
    }

    private void ChangeColor(int index)
    {
        rend.material = materials[index];
        material_index = index;
        isCombined = false;
        gameObject.tag = MaterialManager.tags[index];
        next_color = index;

    }


}
