using System.Collections.Generic;
using UnityEngine;

// どこのカードを数えるか
public enum CardZone
{
    Hand,  // 手札（このターンに使うために選んだカードは数えない）
    Deck,  // 山札
    Boti   // 墓地
}

// どのカードを数えるか
public enum CardFilter
{
    All,          // 全部
    CardType,     // 指定した種類（攻撃・回復・防御）だけ
    SpecificCard  // 指定したカードだけ
}

/// <summary>
/// 「墓地にある攻撃カードの枚数」のように、場所と条件を決めてカードを数える設定。
/// カードの EffectEntry の中で使う。
/// </summary>
[System.Serializable]
public class CardCountQuery
{
    public CardZone zone = CardZone.Boti;
    public CardFilter filter = CardFilter.All;

    [Tooltip("filter が CardType のときだけ使う")]
    public CardType cardType;

    [Tooltip("filter が SpecificCard のときだけ使う")]
    public CardData specificCard;

    /// <summary>
    /// 条件に合うカードの枚数を数える
    /// </summary>
    public int Count(Character user, BattleSystem battleSystem)
    {
        // 手札・山札・墓地を持っているのはプレイヤーだけ
        if (!(user is Player))
        {
            return 0;
        }

        int count = 0;
        foreach (CardData card in GetZoneCards(battleSystem))
        {
            if (Matches(card))
            {
                count++;
            }
        }
        return count;
    }

    // 指定した場所にあるカードの一覧を取ってくる
    List<CardData> GetZoneCards(BattleSystem battleSystem)
    {
        switch (zone)
        {
            case CardZone.Deck:
                return battleSystem.Deck.GetCardDataList();

            case CardZone.Boti:
                return battleSystem.Boti.GetCardDataList();

            case CardZone.Hand:
                List<CardData> handCards = new List<CardData>();
                foreach (CardObj card in battleSystem.Deck.Hand.GetComponentsInChildren<CardObj>())
                {
                    // このターンに使うカードは、まだ手札に残っているが数えない
                    if (!battleSystem.SelectedCards.Contains(card))
                    {
                        handCards.Add(card.Data);
                    }
                }
                return handCards;

            default:
                return new List<CardData>();
        }
    }

    // 1枚のカードが条件に合うか
    bool Matches(CardData card)
    {
        switch (filter)
        {
            case CardFilter.CardType:
                return card.cardType == cardType;

            case CardFilter.SpecificCard:
                return card == specificCard;

            default:
                return true;
        }
    }

    /// <summary>
    /// ログ用の説明（例：「墓地の攻撃カード」）
    /// </summary>
    public string Describe()
    {
        string zoneName = zone == CardZone.Hand ? "手札" : zone == CardZone.Deck ? "山札" : "墓地";

        switch (filter)
        {
            case CardFilter.CardType:
                return $"{zoneName}の{cardType}カード";
            case CardFilter.SpecificCard:
                return $"{zoneName}の「{(specificCard != null ? specificCard.cardName : "未設定")}」";
            default:
                return $"{zoneName}のカード";
        }
    }
}
