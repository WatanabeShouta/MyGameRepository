using System.Collections;
using UnityEngine;

/// <summary>
/// 落ちる床制御クラス
/// </summary>
public class FallGroundController : MonoBehaviour
{
    public bool fallFlag; //落下可能フラグ

    private Rigidbody rbody;  //Rigidbody参照用
    private Vector3 startPos; //初期位置

    private void Start()
    {
        //参照する
        rbody = this.GetComponent<Rigidbody>();

        //参照できなかったら
        if(rbody == null)
        {
            //追加する
            rbody = this.gameObject.AddComponent<Rigidbody>();
        }

        //初期化する
        rbody.isKinematic = true;
        fallFlag = false;
        startPos = this.transform.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Playerタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(0)))
        {
            //落下可能フラグをtrueにする
            fallFlag = true;
        }
    }

    /// <summary>
    /// 落下処理
    /// </summary>
    /// <param name="waitTime"></param>
    public void FallGround(float waitTime, float resetPosTime)
    {
        if (!fallFlag) return;

        //落下待機用コルーチンを作動する
        StartCoroutine(WaitFall(waitTime, resetPosTime));
    }

    /// <summary>
    /// 落下待機用コルーチン
    /// </summary>
    /// <param name="target"></param>
    /// <returns></returns>
    private IEnumerator WaitFall(float waitTime, float resetPosTime)
    {
        //暫く待機する
        yield return new WaitForSeconds(waitTime);
        //物理挙動を有効にする
        rbody.isKinematic = false;
        //落下可能フラグをfalseにする
        fallFlag = false;
        //初期位置帰還用コルーチンを作動する
        StartCoroutine(ResetPosition(resetPosTime));
    }

    /// <summary>
    /// 初期位置帰還用コルーチン
    /// </summary>
    /// <param name="waitTime"></param>
    /// <returns></returns>
    private IEnumerator ResetPosition(float waitTime)
    {
        //暫く待機する
        yield return new WaitForSeconds(waitTime);
        //物理挙動を無効にする
        rbody.isKinematic = true;
        //初期位置に移動させる
        this.transform.position = startPos;
    }
}
