using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyViewCreator : Singleton<EnemyViewCreator>
{
    [SerializeField] private EnermyView enermyViewPrefab;

    public EnermyView CreateEnemyView(Enemy enemy, Vector3 position, Quaternion rotation)
    {
        EnermyView enemyView = Instantiate(enermyViewPrefab, position, rotation);
        enemyView.Setup(enemy);
        return enemyView;
    }
}
