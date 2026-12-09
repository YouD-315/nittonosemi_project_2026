using UnityEngine;

[CreateAssetMenu(fileName = "NewAttackBuffEffect", menuName = "Card Game/Effect/Attack Buff")]
public class AttackBuffEffect : CardEffect
{
    // value ＝ 攻撃ダメージの上昇量 / turns ＝ 続くターン数（どちらもカード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (user == null)
        {
            Debug.LogWarning("使用者（User）が存在しません");
            return;
        }

        // バフは自分にかける
        user.AddAttackBuff(value, turns);
    }
}
