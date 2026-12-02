using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 報酬画面。候補の中からランダムに3枚並べ、1枚選ぶと控え（所持カード）に加えてデッキ編成へ進む。
/// </summary>
public class RewardMenu : MonoBehaviour
{
    [SerializeField] List<CardData> rewardPool = new List<CardData>(); // 報酬に出てくる可能性のあるカード
    [SerializeField] int choiceCount = 3;                              // 並べる枚数
    [SerializeField] DeckEditCard cardPrefab;                          // 編成画面と同じカード絵のプレハブ
    [SerializeField] Transform choiceParent;                           // カードを並べる親（Horizontal Layout Group付き）

    bool hasChosen = false; // 2回押されて2枚もらえないようにする

    void Start()
    {
        ShowChoices();
    }

    /// <summary>
    /// 候補からランダムに choiceCount 枚選んで並べる（同じカードは重ならない）
    /// </summary>
    void ShowChoices()
    {
        // 元のリストを崩さないようにコピーしてからシャッフルする
        List<CardData> pool = new List<CardData>(rewardPool);
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            CardData temp = pool[i];
            pool[i] = pool[j];
            pool[j] = temp;
        }

        int count = Mathf.Min(choiceCount, pool.Count);
        for (int i = 0; i < count; i++)
        {
            DeckEditCard cardView = Instantiate(cardPrefab, choiceParent);
            cardView.Setup(pool[i], 0, OnChooseCard); // 枚数0 → ×バッジを出さない
        }
    }

    // カードが選ばれた → 控えに加えてデッキ編成へ
    void OnChooseCard(CardData card)
    {
        if (hasChosen)
        {
            return;
        }
        hasChosen = true;

        RunData.AddToCollection(card);
        SceneManager.LoadScene(SceneNames.DeckEdit);
    }

    /// <summary>
    /// 「スキップ」ボタンの OnClick から呼ぶ（何ももらわずに進む）
    /// </summary>
    public void OnClickNextBattle()
    {
        SceneManager.LoadScene(SceneNames.DeckEdit);
    }

    /// <summary>
    /// 「ホームに戻る」ボタンの OnClick から呼ぶ（冒険をやめる）
    /// </summary>
    public void OnClickBackToHome()
    {
        RunData.Clear();
        SceneManager.LoadScene(SceneNames.Home);
    }
}
