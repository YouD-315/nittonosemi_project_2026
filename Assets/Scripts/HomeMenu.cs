using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ホーム画面のボタン処理。クエスト選び画面へ移動する。
/// （最初のデッキの設定は QuestSelectMenu に移した）
/// </summary>
public class HomeMenu : MonoBehaviour
{
    /// <summary>
    /// 「冒険開始」ボタンの OnClick から呼ぶ
    /// </summary>
    public void OnClickStart()
    {
        Debug.Log($"【シーン移動】HomeMenu → {SceneNames.QuestSelect}");
        SceneManager.LoadScene(SceneNames.QuestSelect);
    }
}
