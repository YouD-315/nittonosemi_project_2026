using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// デッキ編成画面の「デッキ」側の1行分。
/// [色帯] (コスト) カード名 ×枚数 − の形で表示する。
/// クリックされたら、渡された処理（onClick）を呼ぶだけで、何をするかは DeckEditMenu が決める。
/// </summary>
public class DeckEditRow : MonoBehaviour
{
    [SerializeField] Image typeStripe;   // 左端の色帯（カードの種類で色が変わる）
    [SerializeField] Text costText;      // コストの丸の中の数字
    [SerializeField] Text nameText;      // カード名
    [SerializeField] Text countText;     // 「×3」
    [SerializeField] Button button;

    [Header("種類ごとの色帯の色")]
    [SerializeField] Color attackColor = new Color32(216, 90, 48, 255);  // 攻撃：赤
    [SerializeField] Color healColor = new Color32(99, 153, 34, 255);    // 回復：緑
    [SerializeField] Color guardColor = new Color32(55, 138, 221, 255);  // 防御：青

    CardData card;
    Action<CardData> onClick;

    /// <summary>
    /// 行の表示内容と、クリックされたときの処理を設定する
    /// </summary>
    public void Setup(CardData card, int count, Action<CardData> onClick)
    {
        this.card = card;
        this.onClick = onClick;

        costText.text = card.cost.ToString();
        nameText.text = card.cardName;
        countText.text = $"×{count}";
        typeStripe.color = GetTypeColor(card.cardType);

        // ボタンのOnClickに、コードから処理を登録する
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(HandleClick);
    }

    /// <summary>
    /// カードの種類に応じた色を返す
    /// </summary>
    Color GetTypeColor(CardType type)
    {
        switch (type)
        {
            case CardType.Attack: return attackColor;
            case CardType.Heal: return healColor;
            case CardType.Guard: return guardColor;
            default: return Color.gray;
        }
    }

    void HandleClick()
    {
        onClick?.Invoke(card);
    }
}
