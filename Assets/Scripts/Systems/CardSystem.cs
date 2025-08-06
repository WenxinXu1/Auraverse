using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CardSystem : Singleton<CardSystem>
{
    [SerializeField] private HandView handView;

    [SerializeField] private Transform drawPilePoint;

    [SerializeField] private Transform discardPilePoint;

    [SerializeField] private List<GameObject> pollutionIcon;

    private readonly List<Card> drawPile = new();

    private readonly List<Card> discardPile = new();

    private static readonly List<Card> hand = new();

    private static readonly List<Card> initHand = new();

    private int totalCount = 30;
    int newCount = 0;

    private void OnEnable()
    {
        ActionSystem.AttachPerformer<DrawCardAG>(DrawCardsPerformer);
        ActionSystem.AttachPerformer<DiscardAllCardAG>(DiscardAllCardsPerformer);
        ActionSystem.AttachPerformer<PlayCardAG>(PlayCardPerformer);
        ActionSystem.AttachPerformer<DrawThisCardAG>(DrawThisCardPerformer);
        //ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPreReation, ReactionTiming.PRE);
        //ActionSystem.SubscribeReaction<EnermyTurnAG>(EnemyTurnPostReation, ReactionTiming.POST);
    }

    private void OnDisable()
    {
        ActionSystem.DetachPerformer<DrawCardAG>();
        ActionSystem.DetachPerformer<DiscardAllCardAG>();
        ActionSystem.DetachPerformer<PlayCardAG>();
        ActionSystem.DetachPerformer<DrawThisCardAG>();
        //ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPreReation, ReactionTiming.PRE);
        //ActionSystem.UnsubscribeReaction<EnermyTurnAG>(EnemyTurnPostReation, ReactionTiming.POST);
    }

    public void Setup(List<CardData> deckData)
    {
        foreach(var cardData in deckData)
        {
            Card card = new(cardData);
            drawPile.Add(card);
        }
    }

    //Performer

    private IEnumerator DrawCardsPerformer(DrawCardAG drawCardAG)
    {
        int actualAmount = Mathf.Min(drawCardAG.Amount, drawPile.Count);
        int notDrawnAmount = drawCardAG.Amount - actualAmount;
        for(int i = 0; i < actualAmount; i++)
        {
            if(i == actualAmount - 1)
            {
                newCount = totalCount;
            }
            else
            {
                newCount = UnityEngine.Random.Range(1, (int)(totalCount / 3 * 2));
            }
            totalCount -= newCount;
            yield return DrawCard();
        }
        if(notDrawnAmount > 0)
        {
            RefillDeck();
            for(int i = 0; i < notDrawnAmount; i++)
            {
                yield return DrawCard();
            }
        }
    }

    private IEnumerator DrawThisCardPerformer(DrawThisCardAG drawThisCardAG)
    {
        yield return DrawThisCard(drawThisCardAG.SpriteIdx);
    }

    private IEnumerator DiscardAllCardsPerformer(DiscardAllCardAG discardAllCardAG)
    {
        foreach(var card in hand)
        {
            //discardPile.Add(card);
            CardView cardView = handView.RemoveCard(card);
            yield return DiscardCard(cardView);
        }
        hand.Clear();
    }

    private IEnumerator PlayCardPerformer(PlayCardAG playCardAG)
    {
        if (playCardAG.Card.Count < 1)
        {
            hand.Remove(playCardAG.Card);
            CardView cardView = handView.RemoveCard(playCardAG.Card);
            yield return DiscardCard(cardView);
        }

        if (playCardAG.Card.ManualTargetEffect != null)
        {
            PerformEffectAG performEffectAG = new(playCardAG.Card.ManualTargetEffect[ChangeModeButtonUI.mode], new() {playCardAG.ManualTarget});
            ActionSystem.Instance.AddReaction(performEffectAG);
        }
        
        //Perform effects
        foreach(var effectWrapper in playCardAG.Card.OtherEffects)
        {
            List<EnermyView> targets = effectWrapper.TargetMode.GetTargets();
            PerformEffectAG performEffectAG = new(effectWrapper.Effect, targets);
            ActionSystem.Instance.AddReaction(performEffectAG);
        }

        yield return null;

        
    }

    //Reaction

    private void EnemyTurnPreReation(EnermyTurnAG enermyTurnAG)
    {
        DiscardAllCardAG discardAllCardAG = new();
        ActionSystem.Instance.AddReaction(discardAllCardAG);
    }

    private void EnemyTurnPostReation(EnermyTurnAG enermyTurnAG)
    {
        DrawCardAG drawCardAG = new(5);
        ActionSystem.Instance.AddReaction(drawCardAG);
    }


    private IEnumerator DrawCard()
    {
        Card card = drawPile.Draw();
        int index = hand.IndexOf(card);

        while (index != -1)
        {
            card = drawPile.Draw();
            index = hand.IndexOf(card);
        }
        if (card.Count == 0)
        {
            card.Count = 1;
        }
        if (index == -1)
        {
            card.Count = newCount;
            hand.Add(card);
            initHand.Add(card);
            CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);
            yield return handView.AddCard(cardView);
        }
        //else
        //{
        //    hand[index].Count += 1;
        //    int new_count = hand[index].Count;
        //    CardView cardView = handView.GetCardView(hand[index]);
        //    cardView.RenewCount(new_count);
        //}

    }

    public IEnumerator ShowHand()
    {
        foreach(Card card in hand)
        {
            CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);
            yield return handView.AddCard(cardView);
        }
    }

    public IEnumerator ShowFinalCard()
    {
        int i = 0;
        foreach(Card card in hand)
        {
            CardView cardView = CardViewCreator.Instance.ShowEndCardView(card, i);
            i++;
            yield return handView.AddCard(cardView);
        }
    }

    public static int CountDiversity()
    {
        double totalNum = 0;
        double targetNum = 0;
        foreach(Card card in hand)
        {
            totalNum += card.Count;
            foreach (Card card1 in initHand)
            {
                if(card.Image == card1.Image)
                {
                    targetNum += card1.Count;
                    break;
                }
            }
        }
        Debug.Log(targetNum + " target");
        Debug.Log(totalNum + " target");
        double diversity = targetNum / totalNum * 100;
        Debug.Log(diversity + "diversity");
        return ((int)diversity);
    }

    public IEnumerator DetectPollution()
    {
        int count = 0;
        foreach(Card card in hand)
        {
            if (!initHand.Contains(card))
            {
                count++;
            }
        }
        for (int i = 0; i < count; i++)
        {
            pollutionIcon[i].SetActive(true);
        }
        yield return null;
    }

    private IEnumerator DrawThisCard(int idx)
    {
        Card card = drawPile[idx];
        int index = hand.IndexOf(card);
        if (card.Count == 0)
        {
            card.Count = 1;
        }
        if (index == -1)
        {
            hand.Add(card);
            CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);
            yield return handView.AddCard(cardView);
        }
        else
        {
            hand[index].Count += 1;
            int new_count = hand[index].Count;
            CardView cardView = handView.GetCardView(hand[index]);
            cardView.RenewCount(new_count);
        }
        yield return DetectPollution();
        //hand.Add(card);
        //CardView cardView = CardViewCreator.Instance.CreateCardView(card, drawPilePoint.position, drawPilePoint.rotation);
        //yield return handView.AddCard(cardView);
    }

    private void RefillDeck()
    {
        drawPile.AddRange(discardPile);
        discardPile.Clear();
    }

    private IEnumerator DiscardCard(CardView cardView)
    {
        discardPile.Add(cardView.Card);
        cardView.transform.DOScale(Vector3.zero, 0.15f);
        Tween tween = cardView.transform.DOMove(discardPilePoint.position, 0.15f);
        yield return tween.WaitForCompletion();
        Destroy(cardView.gameObject);
    }


}
