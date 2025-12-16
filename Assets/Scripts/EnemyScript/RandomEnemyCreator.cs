using UnityEngine;

/// <summary>
/// 敵生成クラス
/// </summary>
public class RandomEnemyCreator : MonoBehaviour
{
    public GameObject[] enemy; //敵オブジェクト
    public GameObject player;  //プレイヤーオブジェクト

    private BoxCollider groundCollider; //地面のコライダー
    private GameObject createEnemy;     //生成する敵オブジェクト
    private GameObject createGround;    //生成する地面
    private Vector3 createPos;          //生成する位置
    private Vector3 groundPos;          //地面の位置
    private Vector3 groundSize;         //地面のサイズ
    private bool hitFlag;               //接触フラグ
    private bool canCreateFlag;         //生成可能フラグ

    /// <summary>
    /// 地面取得処理
    /// </summary>
    /// <param name="ground"></param>
    public void SetGround(GameObject ground)
    {
        //プレイヤーが接触している地面を取得する
        createGround = ground;
    }

    /// <summary>
    /// 生成準備処理
    /// </summary>
    public void StandbyCreate(CreateEnemySetting createEnemySetting)
    {
        //繰り返し生成する
        for (int i = 0; i < createEnemySetting.createCount; i++)
        {
            //敵オブジェクトの生成処理をする
            CreateEnemy(createEnemySetting);
        }
    }

    /// <summary>
    /// 敵オブジェクトの生成処理
    /// </summary>
    private void CreateEnemy(CreateEnemySetting createEnemySetting)
    {
        if (createGround == null) return;

        //地面のコライダーを参照する
        groundCollider = createGround.GetComponent<BoxCollider>();
        //地面のサイズを取得する
        groundSize = Vector3.Scale(groundCollider.size, createGround.transform.localScale);
        //地面の位置を取得する
        groundPos = createGround.transform.position;

        //複数回繰り返す
        for (int i = 0; i < 10; i++)
        {
            //初期化する
            createPos = Vector3.zero;
            hitFlag = false;
            canCreateFlag = false;
            //ランダムな値を取得する
            float posX = Random.Range(-groundSize.x / 2.0f, groundSize.x / 2.0f);
            float posZ = Random.Range(-groundSize.z / 2.0f, groundSize.z / 2.0f);
            //生成する位置を取得する
            createPos = groundPos + new Vector3(posX, groundSize.y / 2.0f, posZ);
            //サイズを設定する
            Vector3 rangeSize = new Vector3(2.0f, 2.0f, 2.0f);
            //コライダーの接触を確認する
            Collider[] hits = Physics.OverlapBox(createPos, rangeSize / 2.0f);

            //すべての接触したオブジェクトを取得する
            foreach (var hit in hits)
            {
                //チャージスポットオブジェクトを取得する
                GameObject chargeSpot = GameObject.Find(GameManager.Instance.SetTag(9));

                //接触したオブジェクトがチャージスポットだったら
                if (hit.gameObject == chargeSpot)
                {
                    //接触フラグをtrueにする
                    hitFlag = true;
                    break;
                }
            }

            //接触フラグがfalseだったら
            if (!hitFlag)
            {
                //生成可能フラグをtrueにする
                canCreateFlag = true;
                break;
            }
        }

        if (!canCreateFlag) return;

        //敵生成確率設定処理をする
        createEnemy = GetCreateProbability(createEnemySetting.createProbability);

        //生成する敵がボスミイラだったら
        if (createEnemy == enemy[3])
        {
            //地面の中心に生成する
            createPos = groundPos + new Vector3(0, groundSize.y / 2.0f, 0);
        }

        //選抜されたオブジェクトを生成する
        Instantiate(createEnemy, createPos, Quaternion.identity);
    }

    /// <summary>
    /// 敵生成確率設定処理
    /// </summary>
    /// <param name="probabilityArray"></param>
    /// <returns></returns>
    private GameObject GetCreateProbability(float[] probabilityArray)
    {
        float total = 0; //生成確率の合計値

        //すべての敵の生成確率を取得する
        foreach (float probability in probabilityArray)
        {
            //合計値に加算する
            total += probability;
        }

        //合計値の範囲内でランダムな値を取得する
        float value = Random.value * total;

        //敵の生成確率の数分繰り返す
        for (int i = 0; i < probabilityArray.Length; i++)
        {
            if (value < probabilityArray[i]) return enemy[i];

            //生成確率を計算する
            value -= probabilityArray[i];
        }

        //0番目の敵を返す
        return enemy[0];
    }
}
