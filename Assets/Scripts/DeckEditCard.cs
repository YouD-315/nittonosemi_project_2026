using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// デッキ編成画面の「所持カード」側に並べる、カード絵1枚分。
/// 見た目は戦闘のカード（CardObj）と同じだが、クリックしてもマナは使わず、
/// 渡された処理（onClick）を呼ぶだけ。何をするかは DeckEditMenu が決める。
/// </summary>
public class DeckEditCard : MonoBehaviour
{
    [SerializeField] Text cardName;
    [SerializeField] Text cardDescription;
    [SerializeField] Image cardImage;
    [SerializeField] Text cardCost;
    [SerializeField] Text countText;   // 右上の「×3」バッジの文字
    [SerializeField] GameObject countBadge; // バッジ全体（枚数0のときは非表示にする）
    [SerializeField] Button button;

    CardData card;
    Action<CardData> onClick;

    /// <summary>
    /// カードの表示内容と、クリックされたときの処理を設定する
    /// </summary>
    public void Setup(CardData card, int count, Action<CardData> onClick)
    {
        this.card = card;
        this.onClick = onClick;

        cardName.text = card.cardName;
        cardDescription.text = card.description;
        cardCost.text = card.cost.ToString();
        cardImage.sprite = card.cardImage;
        countText.text = $"×{count}";
        if (countBadge != null)
        {
            countBadge.SetActive(count > 0); // 報酬画面では 0 を渡してバッジを隠す
        }

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(HandleClick);
    }

    void HandleClick()
    {
        onClick?.Invoke(card);
    }
}
