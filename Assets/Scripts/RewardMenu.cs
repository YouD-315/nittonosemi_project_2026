using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 報酬画面のボタン処理（今は仮。段階3でカード報酬を選べるようにする）
/// </summary>
public class RewardMenu : MonoBehaviour
{
    /// <summary>
    /// 「次の戦いへ」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickNextBattle()
    {
        // 戦闘の前にデッキ編成を挟む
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
