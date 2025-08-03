using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManualTargetSystem : Singleton<ManualTargetSystem>
{
    [SerializeField] private ArrorView arrorView;

    [SerializeField] private LayerMask targetLayerMask;

    public void StartTargeting(Vector3 startPosition)
    {
        arrorView.gameObject.SetActive(true);
        arrorView.SetupArrow(startPosition);
    }

    public EnermyView EndTargeting(Vector3 endPosition)
    {
        arrorView.gameObject.SetActive(false);
        if (Physics.Raycast(endPosition, Vector3.forward, out RaycastHit hit, 1000f, targetLayerMask)
            && hit.collider != null
            && hit.transform.TryGetComponent(out EnermyView enermyView)
            )
        {
            return enermyView;
        }
        return null;
    }
}
