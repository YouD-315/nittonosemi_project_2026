using UnityEngine;

[CreateAssetMenu(fileName = "NewPoisonEffect", menuName = "Card Game/Effect/Poison")]
public class PoisonEffect : CardEffect
{
    // value ＝ 毎ターンのダメージ量 / turns ＝ 続くターン数（どちらもカード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (target == null)
        {
            Debug.LogWarning("対象（Target）が存在しません");
            return;
        }

        target.AddPoison(value, turns);
    }
}
