using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// クエスト選び画面。
/// 貼り紙をクリック → 選択中にする（もう一度押すと解除）→「出発」ボタンで冒険を始めてデッキ編成画面へ。
/// </summary>
public class QuestSelectMenu : MonoBehaviour
{
    [SerializeField] DeckData startingDeck;       // 冒険開始時のデッキ
    [SerializeField] DeckData startingCollection; // 冒険開始時に控えに持っているカード（空欄でもOK）
    [SerializeField] Button departButton;         // 出発ボタン（選択中のクエストがあるときだけ押せる）
    [SerializeField] Text selectedQuestText;      // 「選択中：始まりの森」の表示（空欄でもOK）

    QuestBoardItem selectedItem; // 今選択中の貼り紙（なければ null）

    void Start()
    {
        UpdateView();
    }

    /// <summary>
    /// 貼り紙（QuestBoardItem）がクリックされたときに呼ばれる
    /// </summary>
    public void OnClickQuestItem(QuestBoardItem item)
    {
        if (item == selectedItem)
        {
            // 同じ貼り紙をもう一度押した → 選択解除（手札の選択と同じ）
            item.SetSelected(false);
            selectedItem = null;
        }
        else
        {
            // 前に選んでいた貼り紙は元に戻して、新しい方を選択中にする
            if (selectedItem != null)
            {
                selectedItem.SetSelected(false);
            }
            selectedItem = item;
            selectedItem.SetSelected(true);
        }

        UpdateView();
    }

    // 出発ボタンと「選択中」の表示を、今の選択に合わせる
    void UpdateView()
    {
        departButton.interactable = selectedItem != null;

        if (selectedQuestText != null)
        {
            selectedQuestText.text = selectedItem != null
                ? $"選択中：{selectedItem.Quest.QuestName}"
                : "クエストを選んでください";
        }
    }

    /// <summary>
    /// 「出発」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickDepart()
    {
        if (selectedItem == null)
        {
            return;
        }

        QuestData quest = selectedItem.Quest;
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
