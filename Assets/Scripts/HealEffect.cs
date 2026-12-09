using UnityEngine;

[CreateAssetMenu(fileName = "NewHealEffect", menuName = "Card Game/Effect/Heal")]
public class HealEffect : CardEffect
{
    // value ＝ 回復量（カード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (user == null)
        {
            Debug.LogWarning("使用者（User）が存在しません");
            return;
        }

        user.Hp += value;
        Debug.Log($"{user.name} のHPが {value} 回復！（現在HP: {user.Hp}）");
    }
}
