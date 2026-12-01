using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ホーム画面のボタン処理。冒険を始めてデッキ編成画面へ移動する。
/// </summary>
public class HomeMenu : MonoBehaviour
{
    [SerializeField] DeckData startingDeck;       // 冒険開始時のデッキ
    [SerializeField] DeckData startingCollection; // 冒険開始時に控えに持っているカード（空欄でもOK）
    [SerializeField] EnemyData firstEnemy;        // 最初に戦う敵

    /// <summary>
    /// 「冒険開始」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickStart()
    {
        RunData.StartNewRun(startingDeck, startingCollection, firstEnemy);
        SceneManager.LoadScene(SceneNames.DeckEdit);
    }
}
