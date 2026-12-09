using UnityEngine;

[CreateAssetMenu(fileName = "NewGuardEffect", menuName = "Card Game/Effect/Guard")]
public class GuardEffect : CardEffect
{
    // value ＝ 得るシールドの量（カード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        if (user == null)
        {
            Debug.LogWarning("使用者（User）が存在しません");
            return;
        }

        user.Guard += value;
        Debug.Log($"{user.name} がシールドを {value} 獲得！（現在Guard: {user.Guard}）");
    }
}
