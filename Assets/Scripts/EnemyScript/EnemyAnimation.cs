using UnityEngine;

/// <summary>
/// 敵アニメーション設定クラス
/// </summary>
public class EnemyAnimation : MonoBehaviour
{
    private Animator enemyAnimator; //Animator参照用

    /// <summary>
    /// コンストラクター
    /// </summary>
    /// <param name="animator"></param>
    public EnemyAnimation(Animator animator)
    {
        this.enemyAnimator = animator;
    }

    /// <summary>
    /// 歩行アニメーション制御
    /// </summary>
    /// <param name="walkFlag"></param>
    public void SetWalk(bool walkFlag)
    {
        enemyAnimator.SetBool("isWalk", walkFlag);
    }

    /// <summary>
    /// 攻撃アニメーション制御
    /// </summary>
    /// <param name="attackFlag"></param>
    public void SetAttack(bool attackFlag)
    {
        enemyAnimator.SetBool("isAttack", attackFlag);
    }

    /// <summary>
    /// ダメージアニメーション制御
    /// </summary>
    public void SetDamage()
    {
        enemyAnimator.SetTrigger("damageTrigger");
    }

    /// <summary>
    /// 死亡アニメーション制御
    /// </summary>
    public void SetDie()
    {
        enemyAnimator.SetTrigger("dieTrigger");
    }
}
