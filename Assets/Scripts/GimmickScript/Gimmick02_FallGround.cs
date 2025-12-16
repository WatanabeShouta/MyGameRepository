using UnityEngine;

/// <summary>
/// 落ちる床処理実行クラス
/// </summary>
[CreateAssetMenu(fileName = "FallGround", menuName = "Gimmick/FallGround")]
public class Gimmick02_FallGround : GimmickBase
{
    public float waitFallTime; //落下待機時間
    public float resetPosTime; //初期位置帰還時間

    /// <summary>
    /// 落ちる床の処理
    /// </summary>
    /// <param name="target"></param>
    public override void Action(GameObject target)
    {
        //参照できなかったら
        if (target.GetComponent<FallGroundController>() == null)
        {
            //追加する
            target.AddComponent<FallGroundController>();
        }

        //参照する
        FallGroundController fallGroundController = target.GetComponent<FallGroundController>();

        //参照できた且つ、落下可能フラグがtrueだったら
        if (fallGroundController != null && fallGroundController.fallFlag)
        {
            //FallGroundメソッドへ、待機時間を設定する
            fallGroundController.FallGround(waitFallTime, resetPosTime);
        }
    }
}
