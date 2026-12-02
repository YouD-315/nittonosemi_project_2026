using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 1回の冒険（ラン）の間だけ保持するデータ置き場。
/// static クラスなので、シーンを切り替えても中身が消えない。
/// 負けたら Clear() で全部リセットする（ローグライク方式）。
/// </summary>
public static class RunData
{
    // デッキ枚数のルール（下限・上限）
    public const int MinDeckSize = 15;
    public const int MaxDeckSize = 25;

    // 冒険中かどうか
    public static bool IsActive { get; private set; }

    // 今のデッキ（1枚1要素）。戦闘ではこれが山札になる
    public static List<CardData> Deck { get; private set; } = new List<CardData>();

    // 控え（持っているけどデッキに入れていないカード）。報酬で手に入れたカードもここに入る
    public static List<CardData> Collection { get; private set; } = new List<CardData>();

    // 次に戦う敵
    public static EnemyData NextEnemy { get; set; }

    // デッキ枚数がルールの範囲内か
    public static bool IsDeckSizeValid
    {
        get { return Deck.Count >= MinDeckSize && Deck.Count <= MaxDeckSize; }
    }

    /// <summary>
    /// 新しい冒険を始める（ホーム画面から呼ぶ）
    /// startingCollection は最初から控えに持っているカード（なければ null でOK）
    /// </summary>
    public static void StartNewRun(DeckData startingDeck, DeckData startingCollection, EnemyData firstEnemy)
    {
        Deck = startingDeck.ToCardList();
        Collection = startingCollection != null ? startingCollection.ToCardList() : new List<CardData>();
        NextEnemy = firstEnemy;
        IsActive = true;

        Debug.Log($"【冒険開始】デッキ {Deck.Count} 枚 / 控え {Collection.Count} 枚 / 最初の敵：{firstEnemy.EnemyName}");
    }

    /// <summary>
    /// 控えからデッキへ1枚移す。上限を超える・控えにないときは false
    /// </summary>
    public static bool MoveToDeck(CardData card)
    {
        if (Deck.Count >= MaxDeckSize)
        {
            return false;
        }

        if (!Collection.Remove(card))
        {
            return false;
        }

        Deck.Add(card);
        return true;
    }

    /// <summary>
    /// デッキから控えへ1枚移す。デッキにないときは false
    /// </summary>
    public static bool MoveToCollection(CardData card)
    {
        if (!Deck.Remove(card))
        {
            return false;
        }

        Collection.Add(card);
        return true;
    }

    /// <summary>
    /// 報酬などで手に入れたカードを控えに1枚加える
    /// </summary>
    public static void AddToCollection(CardData card)
    {
        Collection.Add(card);
        Debug.Log($"【報酬】{card.cardName} を手に入れた！（控え {Collection.Count} 枚）");
    }

    /// <summary>
    /// 冒険のデータを全部消す（負けたとき・ホームに戻ったとき）
    /// </summary>
    public static void Clear()
    {
        Deck = new List<CardData>();
        Collection = new List<CardData>();
        NextEnemy = null;
        IsActive = false;
    }

    // このプロジェクトは「再生時にドメインをリロードしない」設定なので、
    // static変数が前回の再生の値を持ち越さないよう、再生開始のたびに初期化する
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Clear();
    }
}
