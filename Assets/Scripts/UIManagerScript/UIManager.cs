using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static GameConst;

/// <summary>
/// UI制御クラス
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; } //インスタンス

    public TextMeshProUGUI batteryText;        //充電の残量表示用テキスト
    public TextMeshProUGUI getBisCountText;    //獲得ビス数表示用テキスト
    public TextMeshProUGUI lostBisCountText;   //損失ビス数表示用テキスト
    public TextMeshProUGUI clearTimeText;      //クリアタイム表示用テキスト
    public TextMeshProUGUI remainBatteryText;  //充電残量表示用テキスト
    public TextMeshProUGUI KillEnemyCountText; //倒した敵の数表示用テキスト
    public TextMeshProUGUI RankText;           //ランク表示用テキスト
    public TextMeshProUGUI rankRewardText;     //ランク報酬表示用テキスト
    public Slider batteryGauge;                //充電の残量表示用スライダー
    public GameObject getBisUI;                //ビス獲得UI
    public GameObject lostBisUI;               //ビス損失UI
    public GameObject entryCheckPointUI;       //チェックポイント登録UI
    public GameObject courseClearUI;           //コースクリアUI
    public GameObject rankRewardUI;            //ランク報酬UI

    private Coroutine hiddenCoroutine; //UI非表示用コルーチン
    private Image batteryImage;        //参照用
    private int bisCount;              //ビス数

    //UI非表示用コルーチン状態保持用辞書
    private Dictionary<GameObject, Coroutine> hiddenCoroutineDictionary = new Dictionary<GameObject, Coroutine>();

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
        if (Instance == null) return;

        //参照する
        batteryImage = batteryGauge.fillRect.GetComponent<Image>();
        //初期化する
        bisCount = 0;
        batteryImage.color = Color.yellow;
        getBisUI.SetActive(false);
        lostBisUI.SetActive(false);
        entryCheckPointUI.SetActive(false);
        courseClearUI.SetActive(false);
        rankRewardUI.SetActive(false);
    }

    /// <summary>
    /// 充電UI更新処理
    /// </summary>
    public void UpdateBatteryUI()
    {
        //テキストに充電の残量を表示させる
        batteryText.text = BatteryManager.Instance.GetBattery().ToString();
        //スライダーに充電の残量を反映させる
        batteryGauge.value = BatteryManager.Instance.GetBattery();
        //HPの色を変更する
        batteryImage.color
            = BatteryManager.Instance.GetBattery() < BATTERY_VERGE ? Color.red : Color.yellow;
    }

    /// <summary>
    /// 獲得ビスUI更新処理
    /// </summary>
    public void UpdateGetBisUI()
    {
        if (GameManager.Instance.currentBisCount > BIS_MAX) return;

        //ビス数を増やす
        bisCount++;
        //テキストにビス数を表示する
        getBisCountText.text = bisCount.ToString();
        //他UI非表示処理をする
        HiddenOtherUI(getBisUI);
        //UI非表示用コルーチン開始処理
        StartHiddenUICoroutine(getBisUI);
    }

    /// <summary>
    /// 損失ビスUI更新処理
    /// </summary>
    /// <param name="lostBisCount"></param>
    public void UpdateLostBisUI(int lostBisCount)
    {
        if (GameManager.Instance.currentBisCount <= 0) return;

        //テキストにビス数を表示する
        lostBisCountText.text = lostBisCount.ToString();
        //他UI非表示処理をする
        HiddenOtherUI(lostBisUI);
        //UI非表示用コルーチン開始処理をする
        StartHiddenUICoroutine(lostBisUI);
    }

    /// <summary>
    /// チェックポイント登録UI更新処理
    /// </summary>
    public void UpdateEntryCheckPointUI()
    {
        //他UI非表示処理をする
        HiddenOtherUI(entryCheckPointUI);
        //UI非表示用コルーチン開始処理をする
        StartHiddenUICoroutine(entryCheckPointUI);
    }

    /// <summary>
    /// リザルト用テキスト表示処理①
    /// </summary>
    /// <param name="clearTime"></param>
    public void DisplayClearTimeText(float clearTime)
    {
        //計算して整数に変換する
        int minutes = Mathf.FloorToInt(clearTime / 60.0f);
        int seconds = Mathf.FloorToInt(clearTime % 60.0f);
        //クリアタイムをテキストに表示する
        clearTimeText.text = string.Format(CLEAR_TIME_TEXT, minutes, seconds);
    }

    /// <summary>
    /// リザルト用テキスト表示処理②
    /// </summary>
    /// <param name="remainBattery"></param>
    public void DisplayRemainBatteryText(int remainBattery)
    {
        //充電の残量をテキストに表示する
        remainBatteryText.text = string.Format(REMAIN_BATTERY_TEXT, remainBattery);
    }

    /// <summary>
    /// リザルト用テキスト表示処理③
    /// </summary>
    /// <param name="killEnemyCount"></param>
    public void DisplayKillEnemyCountText(int killEnemyCount)
    {
        //倒した敵の数をテキストに表示する
        KillEnemyCountText.text = string.Format(KILL_ENEMY_COUNT_TEXT, killEnemyCount);
    }

    /// <summary>
    /// ランクテキスト表示処理
    /// </summary>
    /// <param name="rank"></param>
    public void DisplayRankText(string rank)
    {
        //テキストの色を設定する
        RankText.color = UpdateRankTextColor(rank);
        //ランクをテキストに表示する
        RankText.text = string.Format(RANK_TEXT, rank);
    }

    /// <summary>
    /// ランク報酬UI更新処理
    /// </summary>
    /// <param name="rank"></param>
    /// <param name="bisCount"></param>
    public void UpdateRankRewardUI(string rank, int bisCount)
    {
        //ランク報酬UIを表示する
        rankRewardUI.SetActive(true);
        //ランク報酬をテキストに表示する
        rankRewardText.text = string.Format(RANK_REWARD_TEXT, rank, bisCount);

        //UI非表示用コルーチンが作動していたら
        if (hiddenCoroutine != null)
        {
            //コルーチンを停止する
            StopCoroutine(hiddenCoroutine);
        }

        //UI非表示用コルーチンを作動する
        hiddenCoroutine = StartCoroutine(HiddenUI(rankRewardUI));
    }

    /// <summary>
    /// ステージクリアUI表示処理
    /// </summary>
    public void DisplayCourseClearUI()
    {
        //コースクリアUIを表示する
        courseClearUI.SetActive(true);
        //ゲームを一時停止する
        Time.timeScale = 0;
    }

    /// <summary>
    /// ランクテキスト色設定処理
    /// </summary>
    /// <param name="rank"></param>
    /// <returns></returns>
    private Color UpdateRankTextColor(string rank)
    {
        switch (rank)
        {
            //Sランクの場合
            case RANK_S_TEXT:
                //黄色を返す
                return Color.yellow;

            //Aランクの場合
            case RANK_A_TEXT:
                //赤を返す
                return Color.red;

            //Bランクの場合
            case RANK_B_TEXT:
                //緑を返す
                return Color.green;

            //Cランクの場合
            case RANK_C_TEXT:
                //青を返す
                return Color.blue;

            //Dランクの場合
            case RANK_D_TEXT:
                //黒を返す
                return Color.black;

            //それ以外の場合
            default:
                //黒を返す
                return Color.black;
        }
    }

    /// <summary>
    /// UI非表示用コルーチン開始処理
    /// </summary>
    /// <param name="UI"></param>
    private void StartHiddenUICoroutine(GameObject UI)
    {
        //辞書に既に追加されている且つ、コルーチンが開始されていたら
        if (hiddenCoroutineDictionary.ContainsKey(UI) && hiddenCoroutineDictionary[UI] != null)
        {
            //コルーチンを停止させる
            StopCoroutine(hiddenCoroutineDictionary[UI]);
        }

        //UI非表示用コルーチンを作動する
        hiddenCoroutineDictionary[UI] = StartCoroutine(HiddenUI(UI));
    }

    /// <summary>
    /// 他UI非表示処理
    /// </summary>
    /// <param name="targetUI"></param>
    private void HiddenOtherUI(GameObject targetUI)
    {
        //対象UIをすべて取得する
        GameObject[] UIArray = { getBisUI, lostBisUI, entryCheckPointUI };

        //すべての対象UIを取得する
        foreach (GameObject UI in UIArray)
        {
            if (UI == targetUI || !UI.activeSelf) return;

            //UIを表示する
            UI.SetActive(false);

            //辞書に既に追加されていたら
            if (hiddenCoroutineDictionary.ContainsKey(UI))
            {
                //コルーチンを停止させる
                StopCoroutine(hiddenCoroutineDictionary[UI]);
                //辞書から削除する
                hiddenCoroutineDictionary.Remove(UI);
            }
        }
    }

    /// <summary>
    /// UI非表示用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator HiddenUI(GameObject UI)
    {
        //UIを表示する
        UI.SetActive(true);
        //暫く待機する
        yield return new WaitForSecondsRealtime(HIDDEN_UI_WAIT_TIME);
        //UIを非表示にする
        UI.SetActive(false);
        //ビス数をリセットする
        bisCount = 0;
        //コルーチンを設定しない
        hiddenCoroutine = null;
    }
}
