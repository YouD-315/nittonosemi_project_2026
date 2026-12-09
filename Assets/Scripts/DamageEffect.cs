using UnityEngine;

[CreateAssetMenu(fileName = "NewDamageEffect", menuName = "Card Game/Effect/Damage")]
public class DamageEffect : CardEffect
{
    // value ＝ 与えるダメージ量（カード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (target == null)
        {
            Debug.LogWarning("対象（Target）が存在しません");
            return;
        }

        // 使った人に攻撃力アップがかかっていれば、その分ダメージを足す
        int bonus = user != null ? user.AttackBonus : 0;
        target.TakeDamage(value + bonus);
    }
}
