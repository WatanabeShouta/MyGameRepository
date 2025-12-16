using System.Collections;
using UnityEngine;
using static GameConst;

/// <summary>
/// 花火エフェクト生成クラス
/// </summary>
public class FireFlowerCreator : MonoBehaviour
{
    public GameObject[] fireFlowerEffectArray; //花火エフェクト

    private bool createFlag; //生成可能フラグ

    private void Start()
    {
        //生成可能フラグをtrueにする
        createFlag = true;
        //花火エフェクト生成処理用コルーチンを作動する
        StartCoroutine(CreateFireFlowerEffect());
    }

    /// <summary>
    /// 花火エフェクト生成処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator CreateFireFlowerEffect()
    {
        //花火エフェクトを繰り返し生成する
        for (int i = 0; i < FIRE_FLOWER_CREATE_COUNT; i++)
        {
            if (!createFlag) yield break;

            //ランダムな値を取得する
            int index = Random.Range(0, fireFlowerEffectArray.Length);
            //選抜されたエフェクトを取得する
            GameObject pickupEffect = fireFlowerEffectArray[index];
            //生成する
            Instantiate(pickupEffect, this.transform.position, Quaternion.Euler(-90.0f, 0, 0));
            //生成可能フラグをfalseにする
            createFlag = false;
            //暫く待機する
            yield return new WaitForSeconds(FIRE_FLOWER_CREATE_INTERVAL);
            //生成フラグをtrueにする
            createFlag = true;
        }
    }
}
