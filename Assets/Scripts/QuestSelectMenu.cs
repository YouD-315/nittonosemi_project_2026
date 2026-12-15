using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// クエスト選び画面（仮）。クエストのボタンを押すと冒険を始めて、デッキ編成画面へ移動する。
/// </summary>
public class QuestSelectMenu : MonoBehaviour
{
    [SerializeField] DeckData startingDeck;       // 冒険開始時のデッキ
    [SerializeField] DeckData startingCollection; // 冒険開始時に控えに持っているカード（空欄でもOK）

    /// <summary>
    /// 各クエストのボタンの OnClick から呼ぶ。
    /// 引数の QuestData は、ボタンの OnClick 欄でボタンごとに指定する
    /// </summary>
    public void OnClickQuest(QuestData quest)
    {
        if (quest == null || quest.Enemies.Count == 0)
        {
            Debug.LogWarning("クエストが未設定か、敵が1体も入っていません");
            return;
        }

        RunData.StartNewRun(startingDeck, startingCollection, quest);
        Debug.Log($"【シーン移動】QuestSelectMenu → {SceneNames.DeckEdit}");
        SceneManager.LoadScene(SceneNames.DeckEdit);
    }

    /// <summary>
    /// 「戻る」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickBack()
    {
        Debug.Log($"【シーン移動】QuestSelectMenu → {SceneNames.Home}");
        SceneManager.LoadScene(SceneNames.Home);
    }
}
