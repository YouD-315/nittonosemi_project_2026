using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 報酬画面。倒した敵（EnemyData）の報酬カードの候補からランダムに何枚か選び、
/// 全部を控え（所持カード）に加えて、手に入れたカードを並べて見せる。
/// </summary>
public class RewardMenu : MonoBehaviour
{
    [SerializeField] DeckEditCard cardPrefab;   // 編成画面と同じカード絵のプレハブ
    [SerializeField] Transform rewardParent;    // 手に入れたカードを並べる親（Horizontal Layout Group付き）

    void Start()
    {
        GiveRewards();
    }

    /// <summary>
    /// 倒した敵の候補から、1枚ずつランダムに引いて控えに加える（同じカードが2枚出ることもある）
    /// </summary>
    void GiveRewards()
    {
        // 「次へ」を押すまでは BattleIndex を進めないので、CurrentEnemy ＝ さっき倒した敵
        EnemyData defeatedEnemy = RunData.CurrentEnemy;
        if (defeatedEnemy == null)
        {
            Debug.LogWarning("倒した敵の情報がありません（Homeから始めてください）");
            return;
        }

        List<CardData> pool = defeatedEnemy.RewardPool;
        if (pool.Count == 0)
        {
            Debug.LogWarning($"{defeatedEnemy.EnemyName} の Reward Pool が空です");
            return;
        }

        for (int i = 0; i < defeatedEnemy.RewardCount; i++)
        {
            CardData card = pool[Random.Range(0, pool.Count)];
            RunData.AddToCollection(card);

            // 見せるだけなので、クリックしたときの処理は null（何もしない）
            DeckEditCard cardView = Instantiate(cardPrefab, rewardParent);
            cardView.Setup(card, 0, null); // 枚数0 → ×バッジを出さない
        }
    }

    /// <summary>
    /// 「次へ」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickNextBattle()
    {
        RunData.AdvanceToNextBattle();

        // 敵を全員倒したらクエストクリア、まだ残っていればデッキ編成へ
        if (RunData.IsQuestCleared)
        {
            Debug.Log($"【シーン移動】RewardMenu → {SceneNames.QuestClear}");
            SceneManager.LoadScene(SceneNames.QuestClear);
        }
        else
        {
            Debug.Log($"【シーン移動】RewardMenu → {SceneNames.DeckEdit}");
            SceneManager.LoadScene(SceneNames.DeckEdit);
        }
    }

    /// <summary>
    /// 「ホームに戻る」ボタンの OnClick から呼ぶ（冒険をやめる）
    /// </summary>
    public void OnClickBackToHome()
    {
        RunData.Clear();
        Debug.Log($"【シーン移動】RewardMenu → {SceneNames.Home}");
        SceneManager.LoadScene(SceneNames.Home);
    }
}
