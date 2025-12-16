using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 動く床処理実行クラス
/// </summary>
[CreateAssetMenu(fileName = "Lift", menuName = "Gimmick/Lift")]
public class Gimmick01_Lift : GimmickBase
{
    public Vector3 direction; //移動方向
    public float speed;       //移動速度
    public float distance;    //可動域

    //時間管理用辞書
    private Dictionary<GameObject, float> timeDictionary = new Dictionary<GameObject, float>();
    //開始位置管理用辞書
    private Dictionary<GameObject, Vector3> startPosDictionary = new Dictionary<GameObject, Vector3>();

    /// <summary>
    /// 水平移動リフトの処理
    /// </summary>
    /// <param name="target"></param>
    public override void Action(GameObject target)
    {
        //時間管理用辞書に対象が追加されていなかったら
        if (!timeDictionary.ContainsKey(target))
        {
            //初期化する
            timeDictionary[target] = 0;
            startPosDictionary[target] = target.transform.position;
        }

        //時間を計測する
        timeDictionary[target] += Time.deltaTime;
        //前回の位置を取得する
        Vector3 previousPos = target.transform.position;
        //移動量を計算する
        Vector3 moveAmount 
            = direction.normalized * Mathf.Sin(timeDictionary[target] * speed) * distance;
        //移動させる
        target.transform.position = startPosDictionary[target] + moveAmount;
    }

    /// <summary>
    /// ギミックリセット処理
    /// </summary>
    /// <param name="target"></param>
    public override void ResetGimmick(GameObject target)
    {
        //時間管理用辞書に対象が追加されていたら
        if (timeDictionary.ContainsKey(target))
        {
            //時間をリセットする
            timeDictionary[target] = 0;
        }
        
        //開始位置管理用辞書に対象が追加されていたら
        if (startPosDictionary.ContainsKey(target))
        {
            //開始位置に移動させる
            target.transform.position = startPosDictionary[target];
        }
    }
}
