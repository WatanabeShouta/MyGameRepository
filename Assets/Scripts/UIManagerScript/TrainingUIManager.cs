using System.Collections;
using TMPro;
using UnityEngine;
using static GameConst;

/// <summary>
/// 強化画面UI制御クラス
/// </summary>
public class TrainingUIManager : MonoBehaviour
{
    public static TrainingUIManager Instance { get; private set; } //インスタンス

    public TextMeshProUGUI getAllBisCountText;      //全獲得ビス数表示用テキスト
    public TextMeshProUGUI[] currentLevelTextArray; //レベル表示用テキスト
    public TextMeshProUGUI levelUpText;             //レベルアップ時表示用テキスト
    public GameObject trainingScreenUI;             //ロボット強化画面UI
    public GameObject jumpTrainingScreenUI;         //ジャンプ強化画面UI
    public GameObject speedTrainingScreenUI;        //移動速度強化画面UI
    public GameObject attackTrainingScreenUI;       //攻撃力強化画面UI
    public GameObject batteryTrainingScreenUI;      //充電強化画面UI
    public GameObject shortageBisUI;                //ビス不足UI
    public GameObject levelUpUI;                    //レベルアップUI
    public GameObject limitLevelUI;                 //レベル上限UI
    public GameObject[] hiddenUIArray;              //非表示対象UI

    //通常テキスト色
    private readonly Color DEFAULT_TEXT_COLOR = Color.black;
    //強調テキスト色
    private readonly Color HIGHLIGHT_TEXT_COLOR = Color.red;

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
        //初期化する
        trainingScreenUI.SetActive(false);
        shortageBisUI.SetActive(false);
        levelUpUI.SetActive(false);
        limitLevelUI.SetActive(false);
        HiddenDetailTrainingScreenUI();
        jumpTrainingScreenUI.SetActive(true);
        UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        TrainingManager.Instance.HoldCurrentLevelText();
    }

    /// <summary>
    /// ロボット強化画面UI表示非表示切替処理
    /// </summary>
    public void ToggleTrainingScreenUI()
    {
        //ロボット強化画面UIが表示されていたら
        if (trainingScreenUI.activeSelf)
        {
            //ロボット強化画面UI非表示処理をする
            HiddenTrainingScreenUI();
        }
        //ロボット強化画面UIが表示されていなかったら
        else
        {
            //ロボット強化画面UI表示処理をする
            DisplayTrainingScreenUI();
        }
    }

    /// <summary>
    /// ロボット強化詳細画面切替処理
    /// </summary>
    /// <param name="index"></param>
    public void ToggleDetailTrainingScreenUI(int index)
    {
        //ロボット強化画面UI非表示処理をする
        HiddenDetailTrainingScreenUI();

        switch (index)
        {
            //インデックスが0の場合
            case 0:
                //ジャンプ強化画面を表示する
                jumpTrainingScreenUI.SetActive(true);
                break;

            //インデックスが1の場合
            case 1:
                //移動速度強化画面を表示する
                speedTrainingScreenUI.SetActive(true);
                break;

            //インデックスが2の場合
            case 2:
                //攻撃力強化画面を表示する
                attackTrainingScreenUI.SetActive(true);
                break;

            //インデックスが3の場合
            case 3:
                //充電強化画面を表示する
                batteryTrainingScreenUI.SetActive(true);
                break;

            //それ以外の場合
            default:
                //ジャンプ強化画面を表示する
                jumpTrainingScreenUI.SetActive(true);
                break;
        }
    }

    /// <summary>
    /// ロボット強化画面UI表示処理
    /// </summary>
    public void DisplayTrainingScreenUI()
    {
        //強化中フラグをtrueにする
        TrainingManager.Instance.SetInTrainingFlag(true);

        //非表示対象UIがあったら
        if (hiddenUIArray.Length != 0)
        {
            //すべての非表示対象UIを取得し、非表示にする
            foreach (GameObject UI in hiddenUIArray) UI.SetActive(false);
        }
        
        //ロボット強化画面UIを表示する
        trainingScreenUI.SetActive(true);
        //ゲームを一時停止する
        Time.timeScale = 0;
    }

    /// <summary>
    /// ロボット強化画面UI非表示処理
    /// </summary>
    public void HiddenTrainingScreenUI()
    {
        //強化中フラグをfalseにする
        TrainingManager.Instance.SetInTrainingFlag(false);

        //非表示対象UIがあったら
        if (hiddenUIArray.Length != 0)
        {
            //すべての非表示対象UIを取得し、表示する
            foreach (GameObject UI in hiddenUIArray) UI.SetActive(true);

            //インスタンスがあったら
            if (CourseSelectUIManager.Instance != null)
            {
                //コース特徴説明画面初期化処理をする
                CourseSelectUIManager.Instance.InitializeCourseFeatureScreen();
            }

            //インスタンスがあったら
            if (UIManager.Instance != null)
            {
                //コースクリアUIを非表示にする
                UIManager.Instance.courseClearUI.SetActive(false);
            }
        }
            
        //ロボット強化画面UIを非表示にする
        trainingScreenUI.SetActive(false);
        //ゲームを再開する
        Time.timeScale = 1;
    }

    /// <summary>
    /// 全獲得ビステキスト更新処理
    /// </summary>
    /// <param name="count"></param>
    public void UpdateGetAllBisCountText(int count)
    {
        //ビス数が0以下になったら
        if (count <= 0)
        {
            //0にする
            count = 0;
            //ビス数を更新する
            GameManager.Instance.currentBisCount = count;
        }

        //テキストにビス数を表示する
        getAllBisCountText.text = count.ToString();

        //ビスの最大獲得数以上になったら
        if (count >= BIS_MAX)
        {
            //テキストの色を更新する
            getAllBisCountText.color = HIGHLIGHT_TEXT_COLOR;
        }
        //ビスの最大獲得数以上になっていなかったら
        else
        {
            //テキストの色を更新する
            getAllBisCountText.color = DEFAULT_TEXT_COLOR;
        }
    }

    /// <summary>
    /// ビス不足UI表示処理
    /// </summary>
    public void DisplayShortageBisUI()
    {
        //警告SEを再生する
        SEManager.Instance.PlaySE(2);
        //ビス不足UIを表示する
        shortageBisUI.SetActive(true);
        //UI点滅用コルーチンを作動する
        StartCoroutine(BlinkUI(shortageBisUI));
    }

    /// <summary>
    /// レベルアップUI表示処理
    /// </summary>
    public void DisplayLevelUpUI()
    {
        //レベルアップSEを再生する
        SEManager.Instance.PlaySE(8);
        //レベルアップUIを表示する
        levelUpUI.SetActive(true);
        //UI点滅用コルーチンを作動する
        StartCoroutine(BlinkUI(levelUpUI));
    }

    /// <summary>
    /// レベルアップ時テキスト更新処理
    /// </summary>
    /// <param name="beforeLevel"></param>
    /// <param name="afterLevel"></param>
    public void UpdateLevelUpText(int beforeLevel, int afterLevel)
    {
        //テキストを更新する
        levelUpText.text = string.Format(LEVEL_UP_TEXT, beforeLevel, afterLevel);
    }

    /// <summary>
    /// レベル上限UI表示処理
    /// </summary>
    public void DisplayLimitLevelUI()
    {
        //警告SEを再生する
        SEManager.Instance.PlaySE(2);
        //レベル上限UIを表示する
        limitLevelUI.SetActive(true);
        //UI点滅用コルーチンを作動する
        StartCoroutine(BlinkUI(limitLevelUI));
    }

    /// <summary>
    /// レベルテキスト更新処理
    /// </summary>
    /// <param name="index"></param>
    /// <param name="level"></param>
    public void UpdateCurrentLevelText(int index, int level)
    {
        //インデックスが0以上且つ、レベルテキストの数より少なかったら
        if (index >= 0 && index < currentLevelTextArray.Length)
        {
            //テキストを更新する
            currentLevelTextArray[index].text = level.ToString();
        }

        //最大レベルになったら
        if (level >= LEVEL_MAX)
        {
            //テキストの色を更新する
            currentLevelTextArray[index].color = HIGHLIGHT_TEXT_COLOR;
        }
    }

    /// <summary>
    /// ロボット強化詳細画面非表示処理
    /// </summary>
    private void HiddenDetailTrainingScreenUI()
    {
        //ジャンプ強化画面を非表示にする
        jumpTrainingScreenUI.SetActive(false);
        //移動速度強化画面を非表示にする
        speedTrainingScreenUI.SetActive(false);
        //攻撃力強化画面を非表示にする
        attackTrainingScreenUI.SetActive(false);
        //充電強化画面を非表示にする
        batteryTrainingScreenUI.SetActive(false);
    }

    /// <summary>
    /// UI点滅用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator BlinkUI(GameObject UI)
    {
        //点滅する回数分繰り返す
        for (int i = 0; i < BLINK_COUNT; i++)
        {
            //暫く待機する
            yield return new WaitForSecondsRealtime(BLINK_TIME);
            //ビス不足UIを非表示にする
            UI.SetActive(false);
            //暫く待機する
            yield return new WaitForSecondsRealtime(BLINK_TIME);
            //ビス不足UIを表示する
            UI.SetActive(true);
        }

        //暫く待機する
        yield return new WaitForSecondsRealtime(BLINK_UI_WAIT_TIME);
        //ビス不足UIを非表示にする
        UI.SetActive(false);
    }
}
