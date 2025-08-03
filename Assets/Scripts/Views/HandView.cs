using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class HandView : MonoBehaviour
{

    [SerializeField] private SplineContainer splineContainer;
    [SerializeField] private SplineContainer splineContainer1;
    [SerializeField] private SplineContainer splineContainer2;
    [SerializeField] private SplineContainer splineContainer3;

    private readonly List<CardView> cards = new();
    private readonly List<CardView> cards1 = new();
    private readonly List<CardView> endCard = new();

    public IEnumerator AddCard(CardView cardView)
    {
        if(TurnManageSystem.state == 0)
        {
            cards.Add(cardView);
        }
        else if(TurnManageSystem.state == -1)
        {
            cards1.Add(cardView);
        }
        else
        {
            endCard.Add(cardView);
        }

        yield return UpdateCardPositions(0.15f);
    }

    public CardView RemoveCard(Card card)
    {
        CardView cardView = GetCardView(card);
        if(cardView == null) return null;
        cards.Remove(cardView);
        StartCoroutine(UpdateCardPositions(0.15f));
        return cardView;
    }

    public CardView GetCardView(Card card)
    {
        //CardView cardview = cards.Where(cardView => cardView.Card == card).FirstOrDefault();
        return cards.Where(cardView => cardView.Card == card).FirstOrDefault();
    }

    private IEnumerator UpdateCardPositions(float duration)
    {
        if(TurnManageSystem.state == 0)
        {
            if (cards.Count == 0) yield break;
            float cardSpacing = 1f / 7f;
            float firstCardPosition = 0.5f - (cards.Count - 1)* cardSpacing / 2;
            Spline spline = splineContainer.Spline;
            for (int i = 0; i < cards.Count; i++)
            {
                float p = firstCardPosition + i * cardSpacing;
                Vector3 splinePosition = spline.EvaluatePosition(p);
                Vector3 forward = spline.EvaluateTangent(p);
                Vector3 up = spline.EvaluateUpVector(p);
                Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(-up, forward).normalized, up);
                cards[i].transform.DOMove(splinePosition + transform.position + 0.01f * i * Vector3.back, duration);
                cards[i].transform.DORotate(rotation.eulerAngles, duration);
            }
        }
        else if(TurnManageSystem.state == -1)
        {
            if (cards1.Count == 0) yield break;
            float cardSpacing = 1f / 5f;
            float firstCardPosition = 0.5f - (cards1.Count - 1) * cardSpacing / 2;
            Spline spline = splineContainer1.Spline;
            for (int i = 0; i < cards1.Count; i++)
            {
                float p = firstCardPosition + i * cardSpacing;
                Vector3 splinePosition = spline.EvaluatePosition(p);
                Vector3 forward = spline.EvaluateTangent(p);
                Vector3 up = spline.EvaluateUpVector(p);
                Quaternion rotation = Quaternion.LookRotation(Vector3.Cross(-up, forward).normalized, up);
                cards1[i].transform.DOMove(splinePosition + transform.position + 0.01f * i * Vector3.back, duration);
                cards1[i].transform.DORotate(rotation.eulerAngles, duration);
            }
        }

        yield return new WaitForSeconds(duration);
        
    }
}
