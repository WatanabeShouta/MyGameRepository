using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameConst;

/// <summary>
/// ゲーム管理クラス
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } //インスタンス

    public PlayerStatusManager playerStatusManager; //PlayerStatusManager参照用
    public TagData tagData;                         //タグ名データ
    public GameObject goalSpot;                     //ゴールスポットオブジェクト
    public bool inChargeSpotFlag;                   //チャージスポット立入フラグ
    public bool chargeBatteryFlag;                  //充電中フラグ
    public bool approachFlag;                       //プレイヤー敵接近フラグ
    public bool gameOverFlag;                       //ゲームオーバーフラグ
    public bool courseClearFlag;                    //コースクリアフラグ
    public bool gameClearFlag;                      //ゲームクリアフラグ
    public bool buttonPushFlag;                     //ボタン押下フラグ
    public int currentBisCount;                     //現在持っているビス数
    public int jumpPowerLevel;                      //ジャンプ力レベル
    public int moveSpeedLevel;                      //移動速度レベル
    public int attackPowerLevel;                    //攻撃力レベル
    public int batteryLevel;                        //充電レベル
    public int unlockCourseCount;                   //解放済みのコース数
    public int currentCourseIndex;                  //現在のコース番号
    public int killEnemyCount;                      //倒した敵の数
    public int previousBisCount;                    //前回のビス数

    private string previousSceneName; //前回のシーン名
    private string currentSceneName;  //現在のシーン名
    private bool removeFlag;          //削除可能フラグ

    //生成済みエフェクトリスト
    public List<GameObject> unUseEffectList = new List<GameObject>();

    //ゴールスポット生成位置
    private readonly Quaternion GOAL_SPOT_CREATE_POSITION = Quaternion.Euler(-90.0f, 0, 0);

    private void Awake()
    {
        //インスタンスがなかったら
        if (Instance == null)
        {
            //自身をインスタンスに設定する
            Instance = this;
            //削除しない
            DontDestroyOnLoad(this.gameObject);
            //初期化する
            playerStatusManager = new PlayerStatusManager();
            SetTrainingStatus();
            currentBisCount = 0;
            jumpPowerLevel = 1;
            moveSpeedLevel = 1;
            attackPowerLevel = 1;
            batteryLevel = 1;
            unlockCourseCount = 1;
            currentCourseIndex = 0;
            previousBisCount = 0;
        }
        //インスタンスがあったら
        else
        {
            //削除する
            Destroy(this.gameObject);
        }

        //初期化処理をする
        Initialize();
    }
    
    private void Update()
    {
        //ポーズ処理をする
        PauseProcess();

        //リストにエフェクトが追加された且つ、削除可能フラグがfalseだったら
        if (unUseEffectList.Count > 0 && !removeFlag)
        {
            //全生成済みエフェクト削除処理用コルーチンを作動する
            StartCoroutine(RemoveAllUnUseEffect());
        }
    }

    /// <summary>
    /// 初期化処理
    /// </summary>
    public void Initialize()
    {
        inChargeSpotFlag = false;
        chargeBatteryFlag = false;
        approachFlag = false;
        gameOverFlag = false;
        courseClearFlag = false;
        gameClearFlag = false;
        buttonPushFlag = false;
        removeFlag = false;
        killEnemyCount = 0;
    }

    /// <summary>
    /// タグ設定処理
    /// </summary>
    /// <param name="index"></param>
    /// <returns></returns>
    public string SetTag(int index)
    {
        //インデックスがタグの数を超えていたら
        if (index > tagData.tagArray.Length)
        {
            return tagData.tagArray.Length.ToString();
        }

        return tagData.tagArray[index];
    }

    /// <summary>
    /// 全オブジェクトリセット処理
    /// </summary>
    public void ResetAllObject()
    {
        //コース上にあるビスオブジェクトを取得する
        GameObject[] bisArray = GameObject.FindGameObjectsWithTag(SetTag(11));

        //すべてのビスオブジェクトを取得する
        foreach (GameObject bis in bisArray)
        {
            //ビスオブジェクトをすべて削除する
            if (bisArray.Length > 0) Destroy(bis);
        }

        //コース上にあるライフオブジェクトを取得する
        GameObject[] lifeArray = GameObject.FindGameObjectsWithTag(SetTag(12));

        //すべてのライフオブジェクトを取得する
        foreach (GameObject life in lifeArray)
        {
            //ライフオブジェクトをすべて削除する
            if (lifeArray.Length > 0 
                && life.GetComponent<ItemManager>().itemType != ItemType.LifeForBossBattle) Destroy(life);
        }

        //コース上にある敵オブジェクトを取得する
        GameObject[] enemyArray = GameObject.FindGameObjectsWithTag(SetTag(2));

        //すべての敵オブジェクトを取得する
        foreach (GameObject enemy in enemyArray)
        {
            //敵オブジェクトをすべて削除する
            if (enemyArray.Length > 0) Destroy(enemy);
        }

        //コース上にある敵生成トリガーを取得する
        CreateEnemyTrigger[] triggerArray = FindObjectsOfType<CreateEnemyTrigger>();

        //すべての敵生成トリガーを取得する
        foreach (var trigger in triggerArray)
        {
            //トリガーフラグをfalseにする
            if (triggerArray.Length > 0) trigger.triggerFlag = false;
        }
    }

    /// <summary>
    /// 全ギミックリセット処理
    /// </summary>
    public void ResetAllGimmick()
    {
        //参照する
        GimmickController[] gimmickArray = FindObjectsOfType<GimmickController>();

        //すべての参照元を取得する
        foreach (var gimmick in gimmickArray)
        {
            //ギミックリセット処理をする
            gimmick.ResetGimmick();
        }
    }

    /// <summary>
    /// シーン名記録処理
    /// </summary>
    /// <param name="sceneName"></param>
    public static void GetPreviousSceneName(string sceneName)
    {
        //前回のシーン名に記録する
        Instance.previousSceneName = sceneName;
    }

    /// <summary>
    /// シーン遷移開始処理
    /// </summary>
    /// <param name="sceneName"></param>
    public static void StartSceneTransition(string sceneName)
    {
        //シーン遷移用コルーチンを作動する
        Instance.StartCoroutine(Instance.SceneTransition(sceneName));
    }

    /// <summary>
    /// ゲームオーバー用コルーチン
    /// </summary>
    public IEnumerator GameOverProcess()
    {
        //ゲームオーバフラグをtrueにする
        gameOverFlag = true;
        //シーン遷移用コルーチンを作動する
        yield return StartCoroutine(SceneTransition(GAMEOVER));
    }

    /// <summary>
    /// ボス戦後処理用コルーチン
    /// </summary>
    public IEnumerator BossBattleAfterProcess(Vector3 createPos)
    {
        //ゲームクリアフラグをtrueにする
        gameClearFlag = true;
        //暫く待機する
        yield return new WaitForSeconds(GAME_CLEAR_WAIT_TIME);

        //取得できたら
        if (goalSpot != null)
        {
            //ゴールスポットを生成する
            Instantiate(goalSpot, createPos, GOAL_SPOT_CREATE_POSITION);
        }
        //取得できなかったら
        else
        {
            //シーン遷移用コルーチンを作動する
            StartCoroutine(SceneTransition(GAMECLEAR));
        }
    }

    /// <summary>
    /// イベント設定処理
    /// </summary>
    private void OnEnable()
    {
        //シーン遷移したらイベントを設定する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    /// <summary>
    /// イベント解除処理
    /// </summary>
    private void OnDisable()
    {
        //シーン遷移したらイベントを解除する
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// シーン遷移完了時処理
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="loadSceneMode"></param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        //現在のシーンの名前を取得する
        currentSceneName = scene.name;
        //初期化処理をする
        Initialize();
    }

    /// <summary>
    /// ポーズ処理
    /// </summary>
    private void PauseProcess()
    {
        //Qキーが押されたら
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (TrainingUIManager.Instance == null
                || buttonPushFlag
                || gameOverFlag
                || courseClearFlag) return;

            //スクリーン開閉SEを再生する
            SEManager.Instance.PlaySE(12);
            //ロボット強化画面UI表示非表示切替処理をする
            TrainingUIManager.Instance.ToggleTrainingScreenUI();
        }
        //Escapeキーが押されたら
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (TrainingManager.Instance.InTrainingFlag
                || buttonPushFlag
                || gameOverFlag
                || courseClearFlag
                || gameClearFlag) return;

            //現在のビス数をリセットする
            if (currentSceneName == COURSE1
                || currentSceneName == COURSE2
                || currentSceneName == COURSE3
                || currentSceneName == COURSE4) currentBisCount = previousBisCount;

            //ボタン押下SEを再生する
            SEManager.Instance.PlaySE(1);
            //シーン遷移開始処理をする
            StartSceneTransition(TITLE);
        }
    }

    /// <summary>
    /// レベルに応じたステータス設定処理
    /// </summary>
    private void SetTrainingStatus()
    {
        //ジャンプ力を設定する
        playerStatusManager.AddJumpPower(jumpPowerLevel * JUMP_POWER_AMOUNT);
        //移動速度を設定する
        playerStatusManager.AddMoveSpeed(moveSpeedLevel * MOVE_SPEED_AMOUNT);
        //攻撃力を設定する
        playerStatusManager.AddAttackPower(attackPowerLevel * ATTACK_POWER_AMOUNT);
        //充電増加間隔を設定する
        playerStatusManager.ReduceBatteryUpInterval(batteryLevel * BATTERY_UP_INTERVAL_AMOUNT);
        //攻撃時充電消費量を設定する
        playerStatusManager.ReduceAttackExpendBattery(batteryLevel * ATTACK_EXPEND_BATTERY_AMOUNT);
    }

    /// <summary>
    /// ゲーム終了処理
    /// </summary>
    private void EndGameProcess()
    {
        //ゲームを終了する
        #if UNITY_EDITOR
                        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    /// <summary>
    /// 全生成済みエフェクト削除処理用コルーチン
    /// </summary>
    private IEnumerator RemoveAllUnUseEffect()
    {
        //削除可能フラグをtrueにする
        removeFlag = true;

        //生成済みエフェクトの数分繰り返す
        for (int i = unUseEffectList.Count - 1; i >= 0; i--)
        {
            //エフェクトを取得する
            GameObject effect = unUseEffectList[i];
            //暫く待機する
            yield return new WaitForSeconds(REMOVE_EFFECT_WAIT_TIME);
            //エフェクトを削除する
            Destroy(effect);
            //リストから削除する
            unUseEffectList.RemoveAt(i);
        }

        //削除可能フラグをfalseにする
        removeFlag = false;
    }

    /// <summary>
    /// シーン遷移用コルーチン
    /// </summary>
    /// <param name="sceneName"></param>
    /// <returns></returns>
    private IEnumerator SceneTransition(string sceneName)
    {
        //ゲームを一時停止する
        Time.timeScale = 0;
        //暫く待機する
        yield return new WaitForSecondsRealtime(SCENE_TRANSITION_WAIT_TIME);
        //ゲームを再開する
        Time.timeScale = 1;

        //シーン名が「EndGame」だったら
        if (sceneName == END)
        {
            //ゲーム終了処理
            EndGameProcess();
        }
        //シーン名が「RetryGame」だったら
        else if (sceneName == RETRY)
        {
            //現在のシーンへ遷移する
            SceneManager.LoadScene(previousSceneName);
        }
        //それ以外だったら
        else
        {
            //指定のシーンへ遷移する
            SceneManager.LoadScene(sceneName);
        }
    }
}
