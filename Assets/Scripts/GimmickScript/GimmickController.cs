using UnityEngine;

/// <summary>
/// ギミック制御クラス
/// </summary>
public class GimmickController : MonoBehaviour
{
    public GimmickBase gimmickBase; //対象ギミック
    public Vector3 liftDeltaPos;    //リフトの移動差分

    private Vector3 previousPos; //前回の位置

    private void Start()
    {
        //現在地を取得する
        previousPos = this.transform.position;
    }

    private void Update()
    {
        if (gimmickBase == null) return;

        //対象のギミックがリフトだったら
        if (gimmickBase is Gimmick01_Lift)
        {
            //リフトの移動差分を計算する
            liftDeltaPos = this.transform.position - previousPos;
            //現在地を取得する
            previousPos = this.transform.position;
        }
        
        //ギミック挙動処理をする
        gimmickBase.Action(this.gameObject);
    }

    /// <summary>
    /// ギミックリセット処理
    /// </summary>
    public void ResetGimmick()
    {
        if (gimmickBase == null) return;

        //ギミックリセット処理をする
        gimmickBase.ResetGimmick(this.gameObject);
    }
}
