using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 「場に○○があるときだけ発動する」効果。条件は複数並べられる。
/// 条件を満たしたら、中身の効果（baseEffect）をそのまま発動する（カードは見るだけで動かさない）。
/// 例：baseEffect = Damage、Match Mode = All、
///     条件1：墓地に「攻撃」1枚以上 / 条件2：墓地に「連続切り」1枚以上
///     → 両方そろっていれば、カードの Value のダメージ
/// </summary>
[CreateAssetMenu(fileName = "NewConditionalEffect", menuName = "Card Game/Effect/Conditional")]
public class ConditionalEffect : CardEffect
{
    // 条件のつなぎ方
    public enum MatchMode
    {
        All,  // 全部満たしたら発動（AND）
        Any   // どれか1つでも満たしたら発動（OR）
    }

    /// <summary>
    /// 条件1つ分：「どこの・どのカードが」「何枚以上あるか」
    /// </summary>
    [System.Serializable]
    public class CountCondition
    {
        public CardCountQuery query = new CardCountQuery();
        public int minCount = 1;
    }

    [SerializeField] CardEffect baseEffect;                                   // 条件を満たしたときに起こす効果
    [SerializeField] MatchMode matchMode = MatchMode.All;                     // AND か OR か
    [SerializeField] List<CountCondition> conditions = new List<CountCondition>();

    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (baseEffect == null)
        {
            Debug.LogWarning($"{name} の Base Effect が空欄です");
            return;
        }

        if (!IsSatisfied(user, battleSystem))
        {
            Debug.Log($"{name}：条件を満たしていないので発動しない");
            return;
        }

        Debug.Log($"{name}：条件を満たした → 発動！");
        baseEffect.Execute(user, target, battleSystem, value, turns);
    }

    /// <summary>
    /// 条件を全部（All）またはどれか（Any）満たしているか調べる
    /// </summary>
    bool IsSatisfied(Character user, BattleSystem battleSystem)
    {
        // 条件が1つもないときは、いつでも発動する
        if (conditions.Count == 0)
        {
            return true;
        }

        foreach (CountCondition condition in conditions)
        {
            int count = condition.query.Count(user, battleSystem);
            bool ok = count >= condition.minCount;
            Debug.Log($"  {condition.query.Describe()}：{count} 枚（{condition.minCount} 枚以上？）→ {(ok ? "○" : "×")}");

            // All：1つでも × なら、その時点で不成立
            if (matchMode == MatchMode.All && !ok)
            {
                return false;
            }

            // Any：1つでも ○ なら、その時点で成立
            if (matchMode == MatchMode.Any && ok)
            {
                return true;
            }
        }

        // ここまで来たら、All は全部 ○、Any は全部 ×
        return matchMode == MatchMode.All;
    }
}
