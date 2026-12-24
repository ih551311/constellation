using System;
using System.Collections.Generic;
using UnityEngine;

// 요정 카드 한 줄. 넘치면 넘겨 본다.
public class CardRow : MonoBehaviour
{
    public FairyCard[] cards;
    public Pager pager;

    public void Connect(Action<FairyData> onPick, Action onTurn)
    {
        pager.Connect(cards.Length, onTurn);
        foreach (var card in cards) card.button.onClick.AddListener(() => onPick(card.Fairy));
    }

    public void Show(List<FairyData> fairies, Func<FairyData, bool> marked)
    {
        int first = pager.Show(fairies.Count);
        for (int i = 0; i < cards.Length; i++)
        {
            bool used = first + i < fairies.Count;
            cards[i].gameObject.SetActive(used);
            if (used) cards[i].Show(fairies[first + i], marked(fairies[first + i]));
        }
    }
}
