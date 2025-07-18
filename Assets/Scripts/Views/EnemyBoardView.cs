using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyBoardView : MonoBehaviour
{
    [SerializeField] private List<Transform> slots;

    public List<EnermyView> EnermyViews { get; private set; } = new();

    public void AddEnemy(Enemy enemy)
    {
        Transform slot = slots[EnermyViews.Count];
        EnermyView enermyView = EnemyViewCreator.Instance.CreateEnemyView(enemy, slot.position, slot.rotation);
        enermyView.transform.parent = slot;
        EnermyViews.Add(enermyView);
    }

    public IEnumerator RemoveEnemy(EnermyView enemyView)
    {
        if (enemyView == null)
        {
            yield return null;
        }
        else
        {
            EnermyViews.Remove(enemyView);
            Tween tween = enemyView.transform.DOScale(Vector3.zero, 0.25f);
            yield return tween.WaitForCompletion();
            Destroy(enemyView.gameObject);
        }
    }

    public IEnumerator DisplaceEnemy(Enemy enemy, EnermyView enemyView)
    {
        if (enemyView == null)
        {
            yield return null;
        }
        else
        {
            EnermyViews.Remove(enemyView);
            Transform slot = enemyView.transform.parent;
            Tween tween = enemyView.transform.DOScale(Vector3.zero, 0.25f);
            yield return tween.WaitForCompletion();
            Destroy(enemyView.gameObject);
            EnermyView new_enemyView = EnemyViewCreator.Instance.CreateEnemyView(enemy, slot.position, slot.rotation);
            new_enemyView.transform.parent = slot;
            EnermyViews.Add(new_enemyView);
        }
    }

    public EnermyView GetEnermyView(Enemy enemy)
    {
        return EnermyViews.Where(enermyView => enermyView.Enemy == enemy).FirstOrDefault(); 
    }
}
