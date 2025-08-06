using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TargetBoardView : MonoBehaviour
{
    [SerializeField] private List<Transform> slots;

    public List<EnermyView> EnermyViews { get; private set; } = new();

    public void AddTarget(Enemy enemy)
    {
        
        Transform slot = slots[EnermyViews.Count];
        EnermyView enermyView = EnemyViewCreator.Instance.CreateEnemyView(enemy, slot.position, slot.rotation);
        enermyView.transform.parent = slot;
        enermyView.gameObject.layer = 4;
        EnermyViews.Add(enermyView);
    }

    public IEnumerator RemoveTarget(EnermyView enemyView)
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

    public EnermyView GetTargetView(Enemy enemy)
    {
        return EnermyViews.Where(enermyView => enermyView.Enemy == enemy).FirstOrDefault();
    }

}
