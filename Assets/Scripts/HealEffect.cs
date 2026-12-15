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

        // 【調査用】HP 0 から回復した（倒れたはずのキャラが生き返った）ら目立つように出す
        if (user.Hp <= 0)
        {
            Debug.LogWarning($"【調査】HP 0 の {user.name} が回復しようとしている！");
        }

        user.Hp += value;
        Debug.Log($"{user.name} のHPが {value} 回復！（現在HP: {user.Hp}）");
    }
}
