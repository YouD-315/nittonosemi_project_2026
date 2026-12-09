using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCard", menuName = "Card Game/Card")]
public class CardData : ScriptableObject
{
    public string cardName;

    [TextArea]
    public string description;

    public int cost;

    // ▼ ここから追加
    [SerializeField] int speed = 0;

    public int Speed
    {
        get { return speed; }
    }
    // ▲ ここまで追加

    public Sprite cardImage;

    public CardType cardType;

    /// <summary>
    /// 効果1つ分：「何をするか（effect）」と「どれくらいするか（value）」の組
    /// </summary>
    [System.Serializable]
    public class EffectEntry
    {
        public CardEffect effect;
        public int value = 3;

        [Tooltip("毒・バフなど、続く効果のターン数。それ以外の効果では使わない")]
        public int turns = 0;
    }

    [Header("効果（上から順に発動）")]
    [SerializeField] List<EffectEntry> effectEntries = new List<EffectEntry>();

    public List<EffectEntry> EffectEntries
    {
        get { return effectEntries; }
    }
}