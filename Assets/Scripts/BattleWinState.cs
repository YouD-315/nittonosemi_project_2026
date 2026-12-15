using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleWinState : BattleStateBase
{
    public BattleWinState(BattleSystem owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("===== 勝利！戦闘終了 =====");

        // 少し間を置いてから報酬画面へ（BattleStateBaseはMonoBehaviourではないので、Ownerにコルーチンを任せる）
        Owner.StartCoroutine(GoToRewardRoutine());
    }

    private IEnumerator GoToRewardRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        Debug.Log($"【シーン移動】BattleWinState → {SceneNames.Reward}");
        SceneManager.LoadScene(SceneNames.Reward);
    }
}
