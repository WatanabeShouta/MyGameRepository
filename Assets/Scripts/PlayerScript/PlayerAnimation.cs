using UnityEngine;

/// <summary>
/// プレイヤーアニメーション設定クラス
/// </summary>
public class PlayerAnimation : MonoBehaviour
{
    private Animator playerAnimator; //Animator参照用

    /// <summary>
    /// コンストラクター
    /// </summary>
    /// <param name="animator"></param>
    public PlayerAnimation(Animator animator)
    {
        this.playerAnimator = animator;
    }

    /// <summary>
    /// 歩行アニメーション制御
    /// </summary>
    /// <param name="walkFlag"></param>
    public void SetWalk(bool walkFlag)
    {
        playerAnimator.SetBool("isWalk", walkFlag);
    }

    /// <summary>
    /// ジャンプアニメーション制御
    /// </summary>
    /// <param name="jumpFlag"></param>
    public void SetJump(bool jumpFlag)
    {
        playerAnimator.SetBool("isJump", jumpFlag);
    }

    /// <summary>
    /// 攻撃アニメーション制御
    /// </summary>
    /// <param name="attackFlag"></param>
    public void SetAttack(bool attackFlag)
    {
        playerAnimator.SetBool("isAttack", attackFlag);
    }

    /// <summary>
    /// ダメージアニメーション制御
    /// </summary>
    public void SetDamage()
    {
        playerAnimator.SetTrigger("damageTrigger");
    }

    /// <summary>
    /// 死亡アニメーション制御
    /// </summary>
    public void SetDie()
    {
        playerAnimator.SetTrigger("dieTrigger");
    }
}
