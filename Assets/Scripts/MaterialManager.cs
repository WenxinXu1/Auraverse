using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.UI;


public class MaterialManager : MonoBehaviour
{
    public static List<string> tags = new List<string> { "Red", "Yellow", "Blue", "Green", "Violet", "Indigo", "Orange", "White" };
    public Button[] bottons;
    public Transform student;
    public Transform teacher;

    public static int select_count = 0;
    public static int[] select_index = new int[2];
    public static bool click_color = false;
    public static bool changed = false;

    private int index0 = 5;
    private int index1 = 5;
    private Transform student_color;
    private Transform teacher_color;
    private Collider stu_collider;
    private Collider tea_collider;
    private Rigidbody stu_rb;
    private Rigidbody tea_rb;
    private int stu_idx;
    private int tea_idx;
    private bool success = false;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < bottons.Length; i++)
        {
            int index = i; 
            bottons[i].onClick.AddListener(() => OnButtonClicked(index));
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void FixedUpdate()
    {
        if (select_count == 2)
        {
            Debug.Log("Change!");

            if (index0 < 3 && index1 >= 3)
            {
                StartCoroutine(SwapAndEnableColliders());
                SwapParents(student_color, teacher_color);

                int temp_item = Student.current[index0];
                Student.current[index0] = Teacher.current[index1 - 3];
                Teacher.current[index1 - 3] = temp_item;

            }
            else if (index0 >= 3 && index1 < 3)
            {

                StartCoroutine(SwapAndEnableColliders());
                SwapParents(student_color, teacher_color);

                int temp_item = Student.current[index1];
                Student.current[index1] = Teacher.current[index0 - 3];
                Teacher.current[index0 - 3] = temp_item;

            }

            select_count = 0;

            List<string> childTags = new List<string>();

            // 遍历所有子对象
            for (int i = 0; i < student.childCount; i++)
            {
                Transform child = student.GetChild(i);
                string tag = child.tag;

                if(i < 3)
                {
                    if (childTags.Contains(tag))
                    {
                        continue; // 找到重复标签后退出
                    }
                    childTags.Add(tag);
                }
                else
                {
                    if(childTags.Count != 3)
                    {
                        success = false;
                        break;
                    }
                    if (!childTags.Contains(tag))
                    {
                        success = false;
                        break;
                    }
                    success = true;
                }


            }

            if(success)
            {
                Debug.Log("Success!");
            }

        }
    }

    void OnButtonClicked(int buttonIndex)
    {

        
        if (select_count < 2 && !click_color)
        {
            Debug.Log("按钮 " + buttonIndex + " 被点击");
            select_index[select_count] = buttonIndex;
            select_count++;
        }
        click_color = false;

        if(select_count == 1)
        {
            changed = false;
            index0 = select_index[0];
            if(index0 < 3)
            {
                student_color = student.GetChild(index0);
                stu_collider = student_color.GetComponent<Collider>();
                stu_rb = student_color.GetComponent<Rigidbody>();
                stu_idx = index0;
            }
            else
            {
                teacher_color = teacher.GetChild(index0 - 3);
                tea_collider = teacher_color.GetComponent<Collider>();
                tea_rb = teacher_color.GetComponent <Rigidbody>();
                tea_idx = index0 - 3;
            }
        }

        if(select_count == 2)
        {
            index1 = select_index[1];
            if (index1 < 3)
            {
                student_color = student.GetChild(index1);
                stu_collider = student_color.GetComponent<Collider>();
                stu_rb = student_color.GetComponent<Rigidbody>();
                stu_idx = index1;
            }
            else
            {
                teacher_color = teacher.GetChild(index1 - 3);
                tea_collider = teacher_color.GetComponent<Collider>();
                tea_rb = teacher_color.GetComponent<Rigidbody>();
                tea_idx = index1 - 3;
            }
        }

    }

    IEnumerator SwapAndEnableColliders(float duration = 0.5f)
    {
        stu_collider.enabled = false;
        tea_collider.enabled = false;
        stu_rb.isKinematic = true;
        tea_rb.isKinematic = true;

        Vector3 startPos1 = student_color.position;
        Vector3 startPos2 = teacher_color.position;
        Vector3 targetPos1 = startPos2;
        Vector3 targetPos2 = startPos1;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            student_color.position = Vector3.Lerp(startPos1, targetPos1, elapsed / duration);
            teacher_color.position = Vector3.Lerp(startPos2, targetPos2, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        student_color.position = targetPos1;

        teacher_color.position = targetPos2;
        yield return null;

        stu_rb.isKinematic = true;
        tea_rb.isKinematic = true;
        stu_collider.enabled = true;
        tea_collider.enabled = true;

        
    }


    void SwapParents(Transform child1, Transform child2)
    {
        // 临时保存子对象的全局位置和旋转
        Vector3 child1OriginalPosition = child1.position;
        Quaternion child1OriginalRotation = child1.rotation;

        Vector3 child2OriginalPosition = child2.position;
        Quaternion child2OriginalRotation = child2.rotation;

        // 交换父级关系
        child1.SetParent(teacher);
        child2.SetParent(student);

        // 恢复子对象的全局位置和旋转
        child1.position = child1OriginalPosition;
        child1.rotation = child1OriginalRotation;
        child1.SetSiblingIndex(tea_idx);

        child2.position = child2OriginalPosition;
        child2.rotation = child2OriginalRotation;
        child2.SetSiblingIndex(stu_idx);

        Debug.Log("Parents swapped successfully!");
    }


}
