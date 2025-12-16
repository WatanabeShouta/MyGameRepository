using UnityEngine;
using UnityEngine.SceneManagement;
using static GameConst;

/// <summary>
/// 充電制御クラス
/// </summary>
public class BatteryManager : MonoBehaviour
{
    public static BatteryManager Instance { get; private set; } //インスタンス

    private PlayerController playerController; //PlayerController参照用
    private PlayerStatusManager currentStatus; //現在のステータス
    private bool chargeFlag;                   //充電完了フラグ（チュートリアル用）
    private float interval;                    //充電の増減間隔
    private float timer;                       //タイマー
    private int currentBattery;                //充電の残量
    private int battery;                       //充電の残量（チュートリアル用）

    private void Awake()
    {
        //インスタンスがなかったら
        if (Instance == null)
        {
            //自身をインスタンスに設定する
            Instance = this;
        }
        //インスタンスがあったら
        else
        {
            //削除する
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
        //参照する
        playerController = FindObjectOfType<PlayerController>();
        //初期化する
        currentBattery = BATTERY_MAX;
        timer = 0;
        battery = 0;
        chargeFlag = false;
        currentStatus = GameManager.Instance.playerStatusManager;
    }

    private void Update()
    {
        //充電の増減間隔を設定する
        interval = GameManager.Instance.inChargeSpotFlag 
            ? currentStatus.batteryUpInterval : BATTERY_DOWN_INTERVAL;
        //時間を計測する
        timer += Time.deltaTime;

        //タイマーが経過したら
        if (timer >= interval)
        {
            //充電の増減処理をする
            ControllBattery();
            //タイマーをリセットする
            timer = 0;
        }

        //充電UI更新処理をする
        UIManager.Instance.UpdateBatteryUI();
    }

    /// <summary>
    /// 充電の残量取得処理
    /// </summary>
    /// <returns></returns>
    public int GetBattery()
    {
        return currentBattery;
    }

    /// <summary>
    /// 攻撃時の充電減少処理
    /// </summary>
    /// <param name="battery"></param>
    public void AttackExpendBattery(int battery)
    {
        //充電を指定の量減らす
        currentBattery -= battery;
        //充電が無くなる時の処理をする
        LostBatteryProcess();
    }

    /// <summary>
    /// 充電の増減処理
    /// </summary>
    private void ControllBattery()
    {
        //充電フラグがtrueだったら
        if (GameManager.Instance.chargeBatteryFlag)
        {
            if (currentBattery >= BATTERY_MAX) return;

            //チュートリアル時処理をする
            TutorialProcess();
            //毎秒充電を増やす
            currentBattery++;
        }
        //充電フラグがfalseだったら
        else
        {
            if (GameManager.Instance.inChargeSpotFlag) return;

            //毎秒充電を減らす
            currentBattery--;
        }

        //充電が無くなる時の処理をする
        LostBatteryProcess();
    }

    /// <summary>
    /// 充電が無くなる時の処理
    /// </summary>
    private void LostBatteryProcess()
    {
        //充電が最小値まで減ったら
        if (currentBattery <= BATTERY_MIN)
        {
            //充電を最小値にする
            currentBattery = BATTERY_MIN;
            //シーン名記録処理をする
            GameManager.GetPreviousSceneName(SceneManager.GetActiveScene().name);
            //死亡時の処理をする
            playerController.DieProcess();
        }
    }

    /// <summary>
    /// チュートリアル時処理
    /// </summary>
    private void TutorialProcess()
    {
        //インスタンスがある且つ、現在のタスクが「充電を回復する」且つ、充電フラグがfalseだったら
        if (TutorialManager.Instance != null
            && TutorialManager.Instance.currentTaskType == TutorialTaskType.ChargeBattery
            && !chargeFlag)
        {
            //毎秒充電を増やす
            battery++;

            //充電がある程度増えたら
            if (battery >= BATTERY_MINIMUM)
            {
                //充電フラグをtrueにする
                chargeFlag = true;
                //テキスト更新処理をする
                TutorialManager.Instance.UpdateNavigatorText();
            }
        }
    }
}
