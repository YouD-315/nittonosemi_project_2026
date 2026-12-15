using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// クエストクリア画面。クリアしたクエスト名を表示し、ホームに戻ると冒険のデータを消す。
/// </summary>
public class QuestClearMenu : MonoBehaviour
{
    [SerializeField] Text questNameText; // 「はじまりの森 クリア！」を表示する Text

    void Start()
    {
        if (RunData.CurrentQuest != null)
        {
            questNameText.text = $"{RunData.CurrentQuest.QuestName} クリア！";
        }
    }

    /// <summary>
    /// 「ホームに戻る」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickBackToHome()
    {
        RunData.Clear();
        Debug.Log($"【シーン移動】QuestClearMenu → {SceneNames.Home}");
        SceneManager.LoadScene(SceneNames.Home);
    }
}
