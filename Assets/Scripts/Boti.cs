using System.Collections.Generic;
using UnityEngine;

public class Boti : MonoBehaviour
{
    /// <summary>
    /// 墓地にあるカードの枚数を返す
    /// （BotiImageなどカード以外の子オブジェクトは数えない）
    /// </summary>
    public int CardCount
    {
        get { return GetComponentsInChildren<CardObj>(true).Length; }
    }

    /// <summary>
    /// 墓地にある全てのCardObjを回収してリストで返す
    /// </summary>
    public List<CardObj> CollectAllCards()
    {
        List<CardObj> collectedCards = new List<CardObj>();

        // 墓地（Boti）の子オブジェクトにあるCardObj（非アクティブ含む）を全取得
        CardObj[] botiCards = GetComponentsInChildren<CardObj>(true);

        foreach (CardObj card in botiCards)
        {
            collectedCards.Add(card);
        }

        return collectedCards;
    }

    /// <summary>
    /// 墓地にあるカードの中身（CardData）を一覧で返す（カードは動かさない）
    /// </summary>
    public List<CardData> GetCardDataList()
    {
        List<CardData> list = new List<CardData>();
        foreach (CardObj card in GetComponentsInChildren<CardObj>(true))
        {
            list.Add(card.Data);
        }
        return list;
    }
}