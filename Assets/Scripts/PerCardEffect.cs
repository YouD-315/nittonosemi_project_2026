using UnityEngine;

/// <summary>
/// 「場のカード1枚につき数値が増える」効果。
/// 中身の効果（baseEffect）に、数値を増やしてから渡すだけ。
/// 例：baseEffect = Damage、墓地の攻撃カード、perCard = 1
///     → カードの Value が 2 なら「2 ＋ 墓地の攻撃カードの枚数」ダメージ
/// </summary>
[CreateAssetMenu(fileName = "NewPerCardEffect", menuName = "Card Game/Effect/Per Card")]
public class PerCardEffect : CardEffect
{
    [SerializeField] CardEffect baseEffect;                         // 実際に起こす効果（Damage・Guard など）
    [SerializeField] CardCountQuery query = new CardCountQuery();   // 数えるカードの場所と条件
    [SerializeField] int perCard = 1;                               // 1枚につき足す量

    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (baseEffect == null)
        {
            Debug.LogWarning($"{name} の Base Effect が空欄です");
            return;
        }

        int count = query.Count(user, battleSystem);
        int finalValue = value + count * perCard;
        Debug.Log($"{query.Describe()}：{count} 枚 → 数値 {value} + {count * perCard} = {finalValue}");

        baseEffect.Execute(user, target, battleSystem, finalValue, turns);
    }
}
