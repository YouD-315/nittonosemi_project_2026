using UnityEngine;

[CreateAssetMenu(fileName = "NewDrawEffect", menuName = "Card Game/Effect/Draw")]
public class DrawEffect : CardEffect
{
    // value ＝ 引く枚数（カード側で決める）
    public override void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns)
    {
        // 山札（Deck）を持っているのはプレイヤーだけなので、敵が使った場合は何もしない
        if (!(user is Player))
        {
            Debug.Log($"{user.name} は山札を持たないため、ドロー効果は発動しません");
            return;
        }

        for (int i = 0; i < value; i++)
        {
            battleSystem.Deck.DrawToHand();
        }

        Debug.Log($"{user.name} はカードを {value} 枚引いた！");
    }
}
