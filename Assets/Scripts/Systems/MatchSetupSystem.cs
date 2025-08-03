using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MatchSetupSystem : MonoBehaviour
{

    [SerializeField] private List<EnermyData> enermyDatas;

    private void Start()
    {
        Debug.Log("Setup");
        EnermySystem.Instance.Setup(enermyDatas);
        //NewEnemyAG newEnemyAG = new(3);   
        //ActionSystem.Instance.Perform(newEnemyAG);
    }
}
