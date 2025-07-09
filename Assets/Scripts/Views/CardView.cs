using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;

public class CardView : MonoBehaviour
{

    [SerializeField] private TMP_Text color_text;

    [SerializeField] private TMP_Text description;

    [SerializeField] private TMP_Text count;

    [SerializeField] private SpriteRenderer color;

    [SerializeField] private GameObject wrapper;

    [SerializeField] private LayerMask dropLayer;

    public Card Card { get; set; }

    private Vector3 dragStartPosition;

    private Quaternion dragStartRotation;
    public void Setup(Card card)
    {
        Card = card;
        color_text.text = card.Title;
        description.text = card.Description;
        count.text = card.Count.ToString();
        color.sprite = card.Image;

    }

    public void RenewCount(int new_count)
    {
        count.text = new_count.ToString();
    }

    private void OnMouseEnter()
    {
        if(!Interactions.Instance.PlayerCanHover()) return;
        wrapper.SetActive(false);
        Vector3 pos = new(transform.position.x, -2, 0);
        CardViewHoverSystem.Instance.Show(Card, pos);
    }

    private void OnMouseExit()
    {
        if(!Interactions.Instance.PlayerCanHover()) return ;
        CardViewHoverSystem.Instance.Hide();
        wrapper.SetActive(true);
    }

    private void OnMouseDown()
    {
        if(!Interactions.Instance.PlayerCanInteract()) return;
        if(Card.ManualTargetEffect != null)
        {
            ManualTargetSystem.Instance.StartTargeting(transform.position);
        }
        else
        {
            Interactions.Instance.PlayIsDragging = true;
            wrapper.SetActive(true);
            CardViewHoverSystem.Instance.Hide();
            dragStartPosition = transform.position;
            dragStartRotation = transform.rotation;
            transform.rotation = Quaternion.Euler(0, 0, 0);
            transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
        }
        

    }

    private void OnMouseDrag()
    {
        if (!Interactions.Instance.PlayerCanInteract()) return;
        if (Card.ManualTargetEffect != null) return;
        transform.position = MouseUtil.GetMousePositionInWorldSpace(-1);
    }

    private void OnMouseUp()
    {
        if (!Interactions.Instance.PlayerCanInteract()) return;
        if(Card.ManualTargetEffect != null)
        {
            EnermyView target = ManualTargetSystem.Instance.EndTargeting(MouseUtil.GetMousePositionInWorldSpace(-1));
            if (target != null)
            {
                PlayCardAG playCardAG = new(Card, target);
                ActionSystem.Instance.Perform(playCardAG);

                //int new_count = this.Card.Count - 1;
                this.Card.Count -= 1;
                count.text = Card.Count.ToString();
            }
        }
        else
        {
            if (Physics.Raycast(transform.position, Vector3.forward, out RaycastHit hit, 10f, dropLayer) && Card.Count == 1)
            {

                //Play card
                PlayCardAG playCardAG = new(Card);
                ActionSystem.Instance.Perform(playCardAG);
                this.Card.Count -= 1;

            }
            else if (Physics.Raycast(transform.position, Vector3.forward, out hit, 10f, dropLayer) && Card.Count > 1)
            {
                PlayCardAG playCardAG = new(Card);
                ActionSystem.Instance.Perform(playCardAG);
                transform.position = dragStartPosition;
                transform.rotation = dragStartRotation;
                this.Card.Count -= 1;
                count.text = Card.Count.ToString();

            }
            else
            {
                transform.position = dragStartPosition;
                transform.rotation = dragStartRotation;
            }
            Interactions.Instance.PlayIsDragging = false;
        }
        
    }
}
