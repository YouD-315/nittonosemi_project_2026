using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleLoseState : BattleStateBase
{
    public BattleLoseState(BattleSystem owner) : base(owner)
    {
    }

    public override void OnEnter()
    {
        Debug.Log("===== 敗北...ゲームオーバー =====");

        // ローグライク方式：負けたら冒険のデータを全部リセット
        RunData.Clear();

        Owner.StartCoroutine(GoToHomeRoutine());
    }

    private IEnumerator GoToHomeRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        Debug.Log($"【シーン移動】BattleLoseState → {SceneNames.Home}");
        SceneManager.LoadScene(SceneNames.Home);
    }
}
