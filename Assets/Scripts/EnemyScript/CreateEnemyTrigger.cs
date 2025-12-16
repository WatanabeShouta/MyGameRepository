using UnityEngine;

/// <summary>
/// 設定クラス
/// </summary>
[System.Serializable]
public class CreateEnemySetting
{
    public int createCount;           //生成する敵の数
    public float[] createProbability; //敵の生成確率
}

/// <summary>
/// 敵生成トリガー管理クラス
/// </summary>
public class CreateEnemyTrigger : MonoBehaviour
{
    public CreateEnemySetting createEnemySetting; //敵の生成設定用
    public bool triggerFlag;                      //トリガーフラグ

    private RandomEnemyCreator rEnemyCreator; //RandomEnemyCreator参照用

    private void Start()
    {
        //参照する
        rEnemyCreator = FindObjectOfType<RandomEnemyCreator>();
        //初期化する
        triggerFlag = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggerFlag) return;

        //Playerタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(0)))
        {
            //親オブジェクトの地面オブジェクトを渡す
            rEnemyCreator.SetGround(this.transform.parent.gameObject);
            //生成準備処理をする
            rEnemyCreator.StandbyCreate(createEnemySetting);
            //トリガーフラグをtrueにする
            triggerFlag = true;
        }
    }
}
