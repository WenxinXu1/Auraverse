using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermySystem : Singleton<EnermySystem>
{
    [SerializeField] private EnemyBoardView enemyBoardView;

    public List<EnermyView> Enemies => enemyBoardView.EnermyViews;

    private readonly List<Enemy> enemyPile = new();

    private readonly List<Enemy> discardPile = new();

    private readonly List<Enemy> hand = new();

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<EnermyTurnAG>(EnemyTurnPerformer);
        ActionSystem.AttachPerformer<AttackHeroAG>(AttackHeroPerformer);
        ActionSystem.AttachPerformer<KillEnemyAG>(KillEnemyPerformer);
        ActionSystem.AttachPerformer<NewEnemyAG>(NewEnemyPerformer);
        ActionSystem.AttachPerformer<DiscardAllEnemiesAG>(DiscardAllEnemyPerformer);
        ActionSystem.AttachPerformer<ChangeThisEnemyAG>(ChangeThisEnemyPerformer);
        ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPreReaction, ReactionTiming.PRE);
        ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPostReaction, ReactionTiming.POST);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<EnermyTurnAG>();
        ActionSystem.DetachPerformer<AttackHeroAG>();
        ActionSystem.DetachPerformer<KillEnemyAG>();
        ActionSystem.DetachPerformer<NewEnemyAG>();
        ActionSystem.DetachPerformer<DiscardAllEnemiesAG>();
        ActionSystem.DetachPerformer<ChangeThisEnemyAG>();
        ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPreReaction, ReactionTiming.PRE);
        ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPostReaction, ReactionTiming.POST);


    }

    public void Setup(List<EnermyData> enermyDatas)
    {
        foreach(var enermyData in enermyDatas)
        {
            Enemy enemy = new(enermyData);
            enemyPile.Add(enemy);
            //Debug.Log(enemyPile.Count);
            //enemyBoardView.AddEnemy(enermyData);
        }
        for(int i = 0; i < 3; i++)
        {
            StartCoroutine(DrawEnemy());
        }
    }

    private IEnumerator NewEnemyPerformer(NewEnemyAG newEnemyAG)
    {
        //Debug.Log("run");
        int actualAmount = Mathf.Min(newEnemyAG.Amount, enemyPile.Count);
        int notDrawnAmount = newEnemyAG.Amount - actualAmount;
        for(int i = 0; i < actualAmount; i++)
        {
            yield return DrawEnemy();
        }
        if(notDrawnAmount > 0)
        {
            RefillDeck();
            for(int i = 0;i < notDrawnAmount; i++)
            {
                yield return DrawEnemy();
            }
        }
        //DrawCardAG drawCardAG = new(5);
        //ActionSystem.Instance.AddReaction(drawCardAG);
    }

    private IEnumerator ChangeThisEnemyPerformer(ChangeThisEnemyAG changeThisEnemyAG)
    {
        Enemy enemy = enemyPile[changeThisEnemyAG.MyIdx];
        hand.Add(enemy);

        Enemy enemy1 = changeThisEnemyAG.Target.Enemy;
        hand.Remove(enemy1);
        yield return enemyBoardView.DisplaceEnemy(enemy, changeThisEnemyAG.Target);

        
    }

    private IEnumerator DiscardAllEnemyPerformer(DiscardAllEnemiesAG discardAllEnemiesAG)
    {
        foreach(var enemy in hand)
        {
            discardPile.Add(enemy);
            EnermyView enermyView = enemyBoardView.GetEnermyView(enemy);
            yield return enemyBoardView.RemoveEnemy(enermyView);
        }
        hand.Clear();
    }

    private IEnumerator EnemyTurnPerformer(EnermyTurnAG enermyTurnAG)
    {
        //Debug.Log("Enemy turn");
        //yield return new WaitForSeconds(2f);
        //Debug.Log("End Enemy Turn");
        foreach (var enemy in enemyBoardView.EnermyViews)
        {
            AttackHeroAG attackHeroAG = new(enemy);
            //ActionSystem.Instance.AddReaction(attackHeroAG);
        }
        yield return null;
    }

    private IEnumerator AttackHeroPerformer(AttackHeroAG attackHeroAG)
    {
        EnermyView attacker = attackHeroAG.Attacker;
        Tween tween = attacker.transform.DOMoveX(attacker.transform.position.x - 1f, 0.15f);
        yield return tween.WaitForCompletion();
        attacker.transform.DOMoveX(attacker.transform.position.x + 1f, 0.25f);
        DealDamageAG dealDamageAG = new(attacker.AttackPower, new(1));
        ActionSystem.Instance.AddReaction(dealDamageAG);
    }

    private IEnumerator KillEnemyPerformer(KillEnemyAG killEnemyAG)
    {
        yield return enemyBoardView.RemoveEnemy(killEnemyAG.EnermyView);
    }

    private void EnemyTurnPreReaction(EnermyTurnAG enemyTurnAG)
    {
        DiscardAllEnemiesAG discardAllEnemiesAG = new();
        ActionSystem.Instance.AddReaction(discardAllEnemiesAG);
    }

    private void EnemyTurnPostReaction(EnermyTurnAG enemyTurnAG)
    {
        NewEnemyAG newEnemyAG = new(3);
        ActionSystem.Instance.AddReaction(newEnemyAG);
    }


    private IEnumerator DrawEnemy()
    {
        Enemy enemy = enemyPile.Draw();
        hand.Add(enemy);
        enemyBoardView.AddEnemy(enemy);
        yield return enemyBoardView;

    }

    private void RefillDeck()
    {
        enemyPile.AddRange(discardPile);
        discardPile.Clear();
    }
}
