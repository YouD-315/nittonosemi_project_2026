using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 掲示板に貼るクエストの貼り紙1枚分。
/// クリックされたら QuestSelectMenu に知らせるだけで、選択中かどうかの管理は QuestSelectMenu がする。
/// </summary>
public class QuestBoardItem : MonoBehaviour
{
    [SerializeField] QuestData quest;             // この貼り紙のクエスト
    [SerializeField] QuestSelectMenu menu;        // 押されたことを知らせる先
    [SerializeField] Button button;               // 貼り紙のボタン
    [SerializeField] GameObject selectedMark;     // 選択中だけ表示するもの（枠など。空欄でもOK）
    [SerializeField] float selectedScale = 1.08f; // 選択中は少し大きくする

    Vector3 normalScale;

    public QuestData Quest
    {
        get { return quest; }
    }

    void Awake()
    {
        normalScale = transform.localScale;
        SetSelected(false);
    }

    void Start()
    {
        // ボタンの OnClick に、コードから処理を登録する
        button.onClick.AddListener(HandleClick);
    }

    void HandleClick()
    {
        menu.OnClickQuestItem(this);
    }

    /// <summary>
    /// 選択中の見た目にする／元に戻す
    /// </summary>
    public void SetSelected(bool selected)
    {
        transform.localScale = selected ? normalScale * selectedScale : normalScale;

        if (selectedMark != null)
        {
            selectedMark.SetActive(selected);
        }
    }
}
