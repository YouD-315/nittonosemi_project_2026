using UnityEngine;

[CreateAssetMenu(fileName = "NewDamageEffect", menuName = "Card Game/Effect/Damage")]
public class DamageEffect : CardEffect
{
    // value ＝ 与えるダメージ量（カード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value)
    {
        if (target == null)
        {
            Debug.LogWarning("対象（Target）が存在しません");
            return;
        }

        target.TakeDamage(value);
    }
}
