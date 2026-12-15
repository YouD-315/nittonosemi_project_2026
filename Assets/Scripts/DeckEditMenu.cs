using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// デッキ編成画面。
/// 控えの行をクリック → デッキへ1枚移す / デッキの行をクリック → 控えへ1枚戻す。
/// </summary>
public class DeckEditMenu : MonoBehaviour
{
    [SerializeField] DeckEditRow rowPrefab;        // デッキ側の1行分のプレハブ
    [SerializeField] DeckEditCard cardPrefab;      // 所持カード側のカード絵1枚分のプレハブ
    [SerializeField] Transform deckListParent;     // デッキの行を並べる親（Vertical Layout Group付き）
    [SerializeField] Transform collectionListParent; // 所持カードを並べる親（Grid Layout Group付き）
    [SerializeField] Text countText;               // 「デッキ 20 枚（15〜25枚）」の表示
    [SerializeField] Button departButton;          // 出発ボタン
    [SerializeField] Text breakdownText;           // デッキ欄の下の「攻撃 11 / 回復 9 / 防御 5」

    [Header("枚数表示の色")]
    [SerializeField] Color validCountColor = Color.white;                       // 枚数がルール内
    [SerializeField] Color invalidCountColor = new Color32(226, 75, 74, 255);   // 枚数がルール外（赤）

    void Start()
    {
        Refresh();
    }

    /// <summary>
    /// 画面の表示を、RunDataの今の中身に合わせて作り直す
    /// </summary>
    void Refresh()
    {
        BuildRows(deckListParent, RunData.Deck, OnClickDeckCard);
        BuildCards(collectionListParent, RunData.Collection, OnClickCollectionCard);

        countText.text = $"デッキ {RunData.Deck.Count} 枚（{RunData.MinDeckSize}〜{RunData.MaxDeckSize}枚）";

        // 枚数がルール外なら、文字を赤にして出発できないようにする
        countText.color = RunData.IsDeckSizeValid ? validCountColor : invalidCountColor;
        departButton.interactable = RunData.IsDeckSizeValid;

        breakdownText.text = BuildBreakdown(RunData.Deck);
    }

    /// <summary>
    /// デッキの中身を種類ごとに数えて「攻撃 11 / 回復 9 / 防御 5」の文字を作る。
    /// 色はデッキの行の色帯と同じ色（Rich Text の color タグ）。
    /// </summary>
    string BuildBreakdown(List<CardData> cards)
    {
        int attack = 0;
        int heal = 0;
        int guard = 0;

        foreach (CardData card in cards)
        {
            switch (card.cardType)
            {
                case CardType.Attack: attack++; break;
                case CardType.Heal: heal++; break;
                case CardType.Guard: guard++; break;
            }
        }

        return $"<color=#D85A30>攻撃 {attack}</color>  /  " +
               $"<color=#639922>回復 {heal}</color>  /  " +
               $"<color=#378ADD>防御 {guard}</color>";
    }

    /// <summary>
    /// 親の下にある古い行を消して、カードの種類ごとに1行ずつ作り直す
    /// </summary>
    void BuildRows(Transform parent, List<CardData> cards, System.Action<CardData> onClick)
    {
        ClearChildren(parent);

        Dictionary<CardData, int> counts = CountCards(cards, out List<CardData> order);
        foreach (CardData card in order)
        {
            DeckEditRow row = Instantiate(rowPrefab, parent);
            row.Setup(card, counts[card], onClick);
        }
    }

    /// <summary>
    /// 親の下にある古いカード絵を消して、カードの種類ごとに1枚ずつ作り直す
    /// </summary>
    void BuildCards(Transform parent, List<CardData> cards, System.Action<CardData> onClick)
    {
        ClearChildren(parent);

        Dictionary<CardData, int> counts = CountCards(cards, out List<CardData> order);
        foreach (CardData card in order)
        {
            DeckEditCard cardView = Instantiate(cardPrefab, parent);
            cardView.Setup(card, counts[card], onClick);
        }
    }

    void ClearChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }
    }

    /// <summary>
    /// カードごとの枚数を数える。order には、最初に出てきた順でカードの種類が入る
    /// </summary>
    Dictionary<CardData, int> CountCards(List<CardData> cards, out List<CardData> order)
    {
        Dictionary<CardData, int> counts = new Dictionary<CardData, int>();
        order = new List<CardData>();

        foreach (CardData card in cards)
        {
            if (counts.ContainsKey(card))
            {
                counts[card]++;
            }
            else
            {
                counts[card] = 1;
                order.Add(card);
            }
        }
        return counts;
    }

    // デッキの行がクリックされた → 控えへ1枚戻す
    void OnClickDeckCard(CardData card)
    {
        RunData.MoveToCollection(card);
        Refresh();
    }

    // 控えの行がクリックされた → デッキへ1枚移す
    void OnClickCollectionCard(CardData card)
    {
        if (!RunData.MoveToDeck(card))
        {
            Debug.Log($"デッキは最大 {RunData.MaxDeckSize} 枚までです");
        }
        Refresh();
    }

    /// <summary>
    /// 「出発」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickDepart()
    {
        if (!RunData.IsDeckSizeValid)
        {
            return;
        }

        Debug.Log($"【シーン移動】DeckEditMenu → {SceneNames.Battle}");

        SceneManager.LoadScene(SceneNames.Battle);
    }
}
