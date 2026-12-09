using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [SerializeField] int hp = 20;
    int guard = 0;

    // ▼ HPバー用：最大HP（Inspectorで設定したhpの初期値を最大値として記憶する）
    int maxHp;

    public int MaxHp
    {
        get { return maxHp; }
    }

    // protected virtual：子クラス（Enemyなど）が override して処理を足せるようにする
    protected virtual void Awake()
    {
        maxHp = hp;
    }

    /// <summary>
    /// 最大HPを設定し、現在HPも満タンにする（EnemyDataなど外部データから初期化する用）
    /// </summary>
    protected void SetMaxHp(int value)
    {
        maxHp = value;
        hp = value;
    }
    // ▲ ここまで追加

    public int Hp
    {
        get { return hp; }
        // 0未満・最大HP超えにならないように制限（回復しすぎ防止）
        set { hp = Mathf.Clamp(value, 0, maxHp); }
    }

    public int Guard
    {
        get { return guard; }
        set { guard = value; }
    }

    // ▼ ここから追加
    /// <summary>
    /// ガードを優先消費し、余ったダメージをHPから引く処理
    /// </summary>
    public void TakeDamage(int damage)
    {
        int remainingDamage = damage;

        // 1. ガードがある場合はガードでダメージを軽減
        if (guard > 0)
        {
            if (guard >= remainingDamage)
            {
                // ガードだけでダメージを全額防ぎきった場合
                guard -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                // ガードが割れ、余りダメージが残る場合
                remainingDamage -= guard;
                guard = 0;
            }
        }

        // 2. ガードを貫通したダメージがあればHPを減らす
        if (remainingDamage > 0)
        {
            hp -= remainingDamage;
            if (hp < 0)
            {
                hp = 0; // HPがマイナスにならないよう安全対策
            }
        }

        Debug.Log($"{name} が {damage} ダメージを受けた！（消費後Guard: {guard}, 残りHP: {hp}）");
    }
    // ▲ ここまで追加

    // ===== 状態異常（毒など、数ターン続く効果） =====

    /// <summary>
    /// 数ターン続く効果1つ分：「量」と「残りターン数」
    /// </summary>
    class TimedStatus
    {
        public int amount;
        public int turnsLeft;

        public TimedStatus(int amount, int turnsLeft)
        {
            this.amount = amount;
            this.turnsLeft = turnsLeft;
        }
    }

    // かかっている毒（重ねがけしたら1つずつ別々に数える）
    List<TimedStatus> poisons = new List<TimedStatus>();

    // かかっている攻撃力アップ（こちらも1つずつ別々に数える）
    List<TimedStatus> attackBuffs = new List<TimedStatus>();

    /// <summary>
    /// 今の毒の合計（＝次のターン終わりに受けるダメージ）
    /// </summary>
    public int PoisonDamage
    {
        get { return SumAmount(poisons); }
    }

    /// <summary>
    /// 今の攻撃力アップの合計（＝攻撃ダメージに足される量）
    /// </summary>
    public int AttackBonus
    {
        get { return SumAmount(attackBuffs); }
    }

    // リストの中の amount を全部足す
    int SumAmount(List<TimedStatus> list)
    {
        int total = 0;
        foreach (TimedStatus status in list)
        {
            total += status.amount;
        }
        return total;
    }

    // リストの中の残りターンを1ずつ減らし、0になったものを消す
    void TickDown(List<TimedStatus> list)
    {
        foreach (TimedStatus status in list)
        {
            status.turnsLeft--;
        }
        list.RemoveAll(status => status.turnsLeft <= 0);
    }

    /// <summary>
    /// 攻撃力アップを受ける：turns ターンの間、攻撃ダメージが amount 増える
    /// </summary>
    public void AddAttackBuff(int amount, int turns)
    {
        if (amount <= 0 || turns <= 0)
        {
            return;
        }

        attackBuffs.Add(new TimedStatus(amount, turns));
        Debug.Log($"{name} の攻撃力が {amount} 上がった！（{turns} ターン）");
    }

    /// <summary>
    /// 毒を受ける：ターンの終わりに damage ずつ、turns ターンの間ダメージ
    /// </summary>
    public void AddPoison(int damage, int turns)
    {
        if (damage <= 0 || turns <= 0)
        {
            return;
        }

        poisons.Add(new TimedStatus(damage, turns));
        Debug.Log($"{name} は毒を受けた！（毎ターン {damage} ダメージ × {turns} ターン）");
    }

    /// <summary>
    /// シールドを無視して、HPに直接ダメージを与える（毒用）
    /// </summary>
    public void TakeDirectDamage(int damage)
    {
        Hp -= damage; // Hp の set で 0 未満にならないよう制限される
        Debug.Log($"{name} は {damage} の直接ダメージを受けた！（残りHP: {hp}）");
    }

    /// <summary>
    /// ターンの終わりに呼ぶ：毒のダメージを受けて、毒・バフの残りターンを1減らす
    /// </summary>
    public void OnTurnEnd()
    {
        int poisonDamage = PoisonDamage;
        if (poisonDamage > 0)
        {
            Debug.Log($"{name} は毒で苦しんでいる…");
            TakeDirectDamage(poisonDamage);
        }

        TickDown(poisons);
        if (poisonDamage > 0)
        {
            Debug.Log($"{name} の毒：残り {poisons.Count} 個（次のダメージ {PoisonDamage}）");
        }

        int bonusBefore = AttackBonus;
        TickDown(attackBuffs);
        if (bonusBefore > 0 && AttackBonus < bonusBefore)
        {
            Debug.Log($"{name} の攻撃力アップが切れた（今の上昇量: {AttackBonus}）");
        }
    }
}