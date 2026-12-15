using UnityEngine;

public class TurnEndButton : MonoBehaviour
{
    BattleSystem battleSystem;

    private void Start()
    {
        battleSystem = FindAnyObjectByType<BattleSystem>();
    }

    public void OnClickTurnEnd()
    {
        // 【調査用】いつ押されたかを記録する
        string stateName = battleSystem.CurrentState != null ? battleSystem.CurrentState.GetType().Name : "なし";
        Debug.Log($"【調査】選択決定が押された（今の状態：{stateName}）");

        // カード選択中以外（解決中・勝敗が決まったあと）は、押しても何もしない
        if (!battleSystem.IsCardSelectPhase)
        {
            return;
        }

        battleSystem.ChangeState(
            battleSystem.ResolveState
        );
    }
}
