using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static GameConst;

/// <summary>
/// タスク種類列挙
/// </summary>
public enum TutorialTaskType
{
    None,          //なし
    KillEnemy,     //敵を倒す
    ChargeBattery, //充電を回復する
    OnLiftGround,  //動く床に乗る
    OnFallGround,  //落ちる床に乗る
    OnSlipGround,  //滑る床に乗る
    TrainingRobot, //ロボットを強化する
    GameRule,      //ゲームルール
    EndTutorial,   //チュートリアル終了
}

/// <summary>
/// チュートリアル管理クラス
/// </summary>
public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance { get; private set; } //インスタンス

    public TutorialTextData tutorialTextData; //誘導用テキストデータ
    public TextMeshProUGUI navigatorText;     //誘導用テキスト
    public TextMeshProUGUI detailText;        //詳細用テキスト
    public GameObject clearUI;                //クリア時表示用UI
    public Image[] iconImageArray;            //アイコン画像
    public TutorialTaskType currentTaskType;  //現在のタスク

    private int currentIndex; //現在のインデックス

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
        currentIndex = 0;
        clearUI.SetActive(false);

        //アイコン画像の数分繰り返す
        for (int i = 0; i < iconImageArray.Length; i++)
        {
            //アイコン画像を非表示にする
            iconImageArray[i].gameObject.SetActive(false);
        }

        //タスク設定処理をする
        SetTask();
        //テキストを表示する
        navigatorText.text = tutorialTextData.navigatorTextArray[currentIndex];
        detailText.text = tutorialTextData.detailTextArray[currentIndex];

        //表示できるアイコン画像があったら
        if (currentIndex < iconImageArray.Length)
        {
            //今回のアイコン画像を表示する
            iconImageArray[currentIndex].gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// テキスト更新処理
    /// </summary>
    public void UpdateNavigatorText()
    {
        //現在のインデックスより誘導用テキストが多かったら
        if (currentIndex < tutorialTextData.navigatorTextArray.Length - 1)
        {
            //インデックスを増やす
            currentIndex++;
            //タスク設定処理をする
            SetTask();
            //UI表示用コルーチンを作動する
            StartCoroutine(DisplayNavigatorUI());
        }
    }

    /// <summary>
    /// タスク設定処理
    /// </summary>
    private void SetTask()
    {
        switch (currentIndex)
        {
            //インデックスが0だったら
            case 0:
                //現在のタスクを「敵を倒す」に設定する
                currentTaskType = TutorialTaskType.KillEnemy;
                break;
            //インデックスが1だったら
            case 1:
                //現在のタスクを「充電を回復する」に設定する
                currentTaskType = TutorialTaskType.ChargeBattery;
                break;
            //インデックスが2だったら
            case 2:
                //現在のタスクを「動く床に乗る」に設定する
                currentTaskType = TutorialTaskType.OnLiftGround;
                break;
            //インデックスが3だったら
            case 3:
                //現在のタスクを「落ちる床に乗る」に設定する
                currentTaskType = TutorialTaskType.OnFallGround;
                break;
            //インデックスが4だったら
            case 4:
                //現在のタスクを「滑る床に乗る」に設定する
                currentTaskType = TutorialTaskType.OnSlipGround;
                break;
            //インデックスが5だったら
            case 5:
                //現在のタスクを「ロボットを強化する」に設定する
                currentTaskType = TutorialTaskType.TrainingRobot;
                break;
            //インデックスが6だったら
            case 6:
                //現在のタスクを「ゲームルール」に設定する
                currentTaskType = TutorialTaskType.GameRule;
                break;
            //インデックスが7だったら
            case 7:
                //現在のタスクを「チュートリアル終了」に設定する
                currentTaskType = TutorialTaskType.EndTutorial;
                break;
            //それ以外だったら
            default:
                //設定しない
                currentTaskType = TutorialTaskType.None;
                break;
        }
    }

    /// <summary>
    /// UI表示用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator DisplayNavigatorUI()
    {
        //チュートリアルクリアSEを再生する
        if (currentTaskType != TutorialTaskType.EndTutorial) SEManager.Instance.PlaySE(13);
        //クリア時表示用UIを表示する
        if (currentTaskType != TutorialTaskType.EndTutorial) clearUI.SetActive(true);
        //暫く待機する
        yield return new WaitForSecondsRealtime(HIDDEN_UI_WAIT_TIME);
        //クリア時表示用UIを非表示にする
        if (currentTaskType != TutorialTaskType.EndTutorial) clearUI.SetActive(false);

        //前回のアイコン画像があったら
        if (currentIndex - 1 >= 0 && currentIndex - 1 < iconImageArray.Length)
        {
            //前回のアイコン画像を非表示にする
            iconImageArray[currentIndex - 1].gameObject.SetActive(false);
        }

        //現在のインデックスより誘導用テキストが多かったら
        if (currentIndex < tutorialTextData.navigatorTextArray.Length)
        {
            //テキストを表示する
            navigatorText.text = tutorialTextData.navigatorTextArray[currentIndex];
            detailText.text = tutorialTextData.detailTextArray[currentIndex];

            //表示できるアイコン画像があったら
            if (currentIndex < iconImageArray.Length)
            {
                //今回のアイコン画像を表示する
                iconImageArray[currentIndex].gameObject.SetActive(true);
            }
        }
    }
}
