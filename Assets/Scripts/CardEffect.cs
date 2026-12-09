using UnityEngine;

/// <summary>
/// カード効果の土台。「何をするか」だけを決める。
/// 「どれくらいするか（ダメージ量・引く枚数など）」はカード側（CardData）が value として渡す。
/// </summary>
public abstract class CardEffect : ScriptableObject
{
    public abstract void Execute(Character user, Character target, BattleSystem battleSystem, int value, int turns);
}
