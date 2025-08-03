using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    public float rotationSpeed = 60f; // 旋转速度（度/秒）
    public float rotationSpeed2 = 20f; // 旋转速度（度/秒）
    public float rotationSpeed3 = 30f; // 旋转速度（度/秒）
    public Vector3 rotationAxis = Vector3.up; // 旋转轴（默认绕Y轴）
    public Vector3 rotationAxis2 = Vector3.forward; // 旋转轴（默认绕Y轴）
    public Vector3 rotationAxis3 = Vector3.right; // 旋转轴（默认绕Y轴）

    void Update()
    {
        // 绕自身中心旋转（Space.Self 表示局部坐标系）
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime, Space.Self);
        transform.Rotate(rotationAxis2 * rotationSpeed2 * Time.deltaTime, Space.Self);
        transform.Rotate(rotationAxis3 * rotationSpeed3 * Time.deltaTime, Space.Self);
    }
}
