using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrorView : MonoBehaviour
{
    [SerializeField] private GameObject arrorHead;
    [SerializeField] private LineRenderer lineRenderer;

    private Vector3 startPosition;

    private void Update()
    {
        Vector3 endPosition = MouseUtil.GetMousePositionInWorldSpace();
        Vector3 direction = -(startPosition - arrorHead.transform.position).normalized;
        lineRenderer.SetPosition(1, endPosition - direction * 0.5f);
        arrorHead.transform.position = endPosition;
        arrorHead.transform.right = direction;
    }

    public void SetupArrow(Vector3 startPosition)
    {
        this.startPosition = startPosition;
        lineRenderer.SetPosition(0, startPosition);
        lineRenderer.SetPosition(1, MouseUtil.GetMousePositionInWorldSpace());

    }
}
