using UnityEngine;
using static GameConst;

/// <summary>
/// アイテム種類列挙
/// </summary>
public enum ItemType
{
    Bis,              //ビス
    Life,             //ライフ
    LifeForBossBattle //ライフ（ボス戦用）
}

/// <summary>
/// アイテム制御クラス
/// </summary>
public class ItemManager : MonoBehaviour
{
    public ItemType itemType;  //アイテムの種類
    public float moveDistance; //移動距離
    public float rotateSpeed;  //回転速度

    private Vector3 currentPosition; //現在地

    private void Start()
    {
        //現在地を取得する
        currentPosition = this.transform.position;
    }

    private void Update()
    {
        //移動量を計算する
        float upDownAmount = currentPosition.y + Mathf.PingPong(Time.time, moveDistance);
        //上下に移動させる
        this.transform.position 
            = new Vector3(currentPosition.x, upDownAmount, currentPosition.z);
        //回転させる
        this.transform.Rotate(0, 0, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(GameManager.Instance.SetTag(0))) return;

        //アイテムの種類がビスだったら
        if (itemType == ItemType.Bis)
        {
            //ビス獲得時処理をする
            BisProcess();
        }
        //アイテムの種類がライフだったら
        else
        {
            //ライフ獲得時処理をする
            LifeProcess(other.gameObject);
        }
    }

    /// <summary>
    /// ビス獲得時処理
    /// </summary>
    private void BisProcess()
    {
        if (GameManager.Instance.currentBisCount >= BIS_MAX) return;

        //入手SEを再生する
        SEManager.Instance.PlaySE(5);
        //ビス数を増やす
        GameManager.Instance.currentBisCount++;
        //獲得ビスUI更新処理をする
        UIManager.Instance.UpdateGetBisUI();
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        //自身を削除する
        Destroy(this.gameObject);
    }

    /// <summary>
    /// ライフ獲得時処理
    /// </summary>
    /// <param name="player"></param>
    private void LifeProcess(GameObject player)
    {
        //回復SEを再生する
        SEManager.Instance.PlaySE(6);
        //参照する
        HPManager hpManager = player.GetComponent<HPManager>();
        //回復時HP処理をする
        hpManager.RecoveryExpendHP();
        //自身を削除する
        Destroy(this.gameObject);
    }
}
