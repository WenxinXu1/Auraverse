using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnermySystem : Singleton<EnermySystem>
{
    [SerializeField] private EnemyBoardView enemyBoardView;
    [SerializeField] private TargetBoardView targetBoardView;

    public List<EnermyView> Enemies => enemyBoardView.EnermyViews;
    public List<EnermyView> Targets => targetBoardView.EnermyViews;

    private readonly List<Enemy> enemyPile = new();

    private readonly List<Enemy> discardPile = new();

    private readonly List<Enemy> hand = new();

    private readonly List<Enemy> target = new();

    private readonly List<int> target_idx = new();

    private readonly List<int> current_target = new();

    private int class_num = 1;

    private void Start()
    {
        class_num = GameData.classValue;
    }

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<EnermyTurnAG>(EnemyTurnPerformer);
        ActionSystem.AttachPerformer<AttackHeroAG>(AttackHeroPerformer);
        ActionSystem.AttachPerformer<KillEnemyAG>(KillEnemyPerformer);
        ActionSystem.AttachPerformer<NewEnemyAG>(NewEnemyPerformer);
        ActionSystem.AttachPerformer<DiscardAllEnemiesAG>(DiscardAllEnemyPerformer);
        ActionSystem.AttachPerformer<CheckFinishAG>(CheckFinishPerformer);
        ActionSystem.AttachPerformer<ChangeThisEnemyAG>(ChangeThisEnemyPerformer);

        //ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPreReaction, ReactionTiming.PRE);
        //ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPostReaction, ReactionTiming.POST);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<EnermyTurnAG>();
        ActionSystem.DetachPerformer<AttackHeroAG>();
        ActionSystem.DetachPerformer<KillEnemyAG>();
        ActionSystem.DetachPerformer<NewEnemyAG>();
        ActionSystem.DetachPerformer<DiscardAllEnemiesAG>();
        ActionSystem.DetachPerformer<ChangeThisEnemyAG>();
        ActionSystem.DetachPerformer<CheckFinishAG>();

        //ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPreReaction, ReactionTiming.PRE);
        //ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPostReaction, ReactionTiming.POST);


    }

    public void Setup(List<EnermyData> enermyDatas)
    {
        
        if (class_num == 1)
        {
            target_idx.Add(7);
            target_idx.Add(4);
            target_idx.Add(1);
        }
        else if (class_num == 2)
        {
            target_idx.Add(5);
            target_idx.Add(2);
            target_idx.Add(3);
        }
        else if (class_num == 3)
        {
            target_idx.Add(0);
            target_idx.Add(6);
            target_idx.Add(5);
        }

        foreach (var enermyData in enermyDatas)
        {
            Enemy enemy = new(enermyData);
            enemyPile.Add(enemy);
            //Debug.Log(enemyPile.Count);
            //enemyBoardView.AddEnemy(enermyData);
        }

        StartCoroutine(DrawTarget());

        StartCoroutine(DrawEnemy());
        
        //for (int i = 0; i < 3; i++)
        //{
        //    StartCoroutine(DrawEnemy());
        //}
    }

    private IEnumerator NewEnemyPerformer(NewEnemyAG newEnemyAG)
    {
        //Debug.Log("run");
        int actualAmount = Mathf.Min(newEnemyAG.Amount, enemyPile.Count);
        int notDrawnAmount = newEnemyAG.Amount - actualAmount;
        yield return DrawTarget();

        yield return DrawEnemy();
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
        CheckFinishAG checkFinishAG = new();
        ActionSystem.Instance.AddReaction(checkFinishAG);



    }

    private IEnumerator DiscardAllEnemyPerformer(DiscardAllEnemiesAG discardAllEnemiesAG)
    {
        foreach(var enemy in hand)
        {
            discardPile.Add(enemy);
            EnermyView enermyView = enemyBoardView.GetEnermyView(enemy);
            yield return enemyBoardView.RemoveEnemy(enermyView);
        }
        foreach(var enemy in target)
        {
            EnermyView enermyView = targetBoardView.GetTargetView(enemy);
            yield return targetBoardView.RemoveTarget(enermyView);
        }
        hand.Clear();
        target.Clear();
        RenewTextAG renewTextAG = new();
        ActionSystem.Instance.AddReaction(renewTextAG);
        TurnManageSystem.studentCount -= 1;
        RenewTurnAG renewTurnAG = new();
        ActionSystem.Instance.AddReaction(renewTurnAG);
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
        DiscardAllEnemiesAG discardAllEnemiesAG = new();
        ActionSystem.Instance.AddReaction(discardAllEnemiesAG);
        NewEnemyAG newEnemyAG = new(3);
        ActionSystem.Instance.AddReaction(newEnemyAG);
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

    private IEnumerator CheckFinishPerformer(CheckFinishAG checkFinishAG)
    {
        bool finish = true;
        foreach(var enemy in target)
        {
            if (!hand.Contains(enemy))
            {
                finish = false;
            }
        }
        if (finish)
        {
            HealthSystem.money += 200;
            HealthSystem.grade += 100;
            RenewTextAG renewTextAG = new();
            ActionSystem.Instance.AddReaction(renewTextAG);
            EnermyTurnAG enermyTurnAG = new();
            ActionSystem.Instance.AddReaction(enermyTurnAG);


        }
        else
        {
            yield return null;
        }
    }

    /*
    private void EnemyTurnPostReaction(EnermyTurnAG enemyTurnAG)
    {
        NewEnemyAG newEnemyAG = new(3);
        ActionSystem.Instance.AddReaction(newEnemyAG);
    }
    */
    private IEnumerator DrawTarget()
    {
        int dff = Random.Range(0, 4);
        Enemy enemy = enemyPile.Draw();
        if (dff == 3)
        {
            for(int i = 0; i < 3; i++)
            {
                enemy = enemyPile[target_idx[i]];
                target.Add(enemy);
                current_target.Add(enemy.SpriteIdx);
                targetBoardView.AddTarget(enemy);
                yield return targetBoardView;
            }
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                if(i != dff)
                {
                    enemy = enemyPile[target_idx[i]];
                }
                else
                {
                    while (target_idx.Contains(enemy.SpriteIdx))
                    {
                        enemy = enemyPile.Draw();
                    }
                }
                target.Add(enemy);
                current_target.Add(enemy.SpriteIdx);
                targetBoardView.AddTarget(enemy);
                yield return targetBoardView;
            }
        }

    }


    private IEnumerator DrawEnemy()
    {
        int dif = Random.Range(0, 3);
        Enemy enemy = enemyPile.Draw();
        for (int i = 0; i < 3; i++)
        {
            if(i != dif)
            {
                enemy = target[i];
            }
            else
            {
                while(target.Contains(enemy) || target_idx.Contains(enemy.SpriteIdx) || current_target.Contains(enemy.SpriteIdx))
                {
                    enemy = enemyPile.Draw();
                }
            }
            
            hand.Add(enemy);
            enemyBoardView.AddEnemy(enemy);
            yield return enemyBoardView;
        }

    }

    private void RefillDeck()
    {
        enemyPile.AddRange(discardPile);
        discardPile.Clear();
    }
}
