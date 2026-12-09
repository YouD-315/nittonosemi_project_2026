using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// クエスト1つ分の設定。上から順番に敵と戦い、全員倒したらクエストクリア。
/// </summary>
[CreateAssetMenu(fileName = "NewQuest", menuName = "Card Game/Quest")]
public class QuestData : ScriptableObject
{
    [SerializeField] string questName = "はじまりの森";
    [TextArea]
    [SerializeField] string description;
    [SerializeField] List<EnemyData> enemies = new List<EnemyData>(); // 戦う順番に並べる

    public string QuestName { get { return questName; } }
    public string Description { get { return description; } }
    public List<EnemyData> Enemies { get { return enemies; } }
}
