using System.Collections;
using UnityEngine;
using static GameConst;

/// <summary>
/// 強化制御クラス
/// </summary>
public class TrainingManager : MonoBehaviour
{
    public static TrainingManager Instance { get; private set; } //インスタンス

    public bool InTrainingFlag { get; private set; } //強化中フラグ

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

    /// <summary>
    /// フラグ設定処理
    /// </summary>
    /// <param name="flag"></param>
    public void SetInTrainingFlag(bool flag)
    {
        //強化中フラグを設定する
        InTrainingFlag = flag;
    }

    /// <summary>
    /// 各レベル保持処理
    /// </summary>
    public void HoldCurrentLevelText()
    {
        //レベルテキスト更新処理をする
        TrainingUIManager.Instance.UpdateCurrentLevelText(
            0, GameManager.Instance.jumpPowerLevel);
        TrainingUIManager.Instance.UpdateCurrentLevelText(
            1, GameManager.Instance.moveSpeedLevel);
        TrainingUIManager.Instance.UpdateCurrentLevelText(
            2, GameManager.Instance.attackPowerLevel);
        TrainingUIManager.Instance.UpdateCurrentLevelText(
            3, GameManager.Instance.batteryLevel);
    }

    /// <summary>
    /// 強化準備処理
    /// </summary>
    /// <param name="index"></param>
    public void StandbyTraining(int index)
    {
        if (TrainingUIManager.Instance == null) return;

        switch (index)
        {
            //インデックスが0だったら
            case 0:
                //ジャンプ力強化処理をする
                JumpPowerTraining(index);
                break;

            //インデックスが1だったら
            case 1:
                //移動速度強化処理をする
                MoveSpeedTraining(index);
                break;

            //インデックスが2だったら
            case 2:
                //攻撃力強化処理をする
                AttackPowerTraining(index);
                break;

            //インデックスが3だったら
            case 3:
                //充電強化処理をする
                BatteryTraining(index);
                break;

            //それ以外だったら
            default:
                //ロボット強化画面UI非表示処理をする
                TrainingUIManager.Instance.HiddenTrainingScreenUI();
                break;
        }
    }

    /// <summary>
    /// ジャンプ力強化処理
    /// </summary>
    private void JumpPowerTraining(int index)
    {
        if (ClampLevel(GameManager.Instance.jumpPowerLevel)
            || ClampTraining(JUMP_POWER_TRAINING_USE_BIS_COUNT)) return;

        //ビスを消費する
        GameManager.Instance.currentBisCount -= JUMP_POWER_TRAINING_USE_BIS_COUNT;
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        //ジャンプ力加算処理をする
        GameManager.Instance.playerStatusManager.AddJumpPower(JUMP_POWER_AMOUNT);
        //レベルが上がる前のレベルを取得する
        int beforeLevel = GameManager.Instance.jumpPowerLevel;
        //ジャンプ力レベルを1上げる
        GameManager.Instance.jumpPowerLevel++;
        //レベルが上がった後のレベルを取得する
        int afterLevel = GameManager.Instance.jumpPowerLevel;
        //レベルテキスト更新処理をする
        TrainingUIManager.Instance.UpdateCurrentLevelText(index, GameManager.Instance.jumpPowerLevel);
        //レベルアップUI表示処理をする
        TrainingUIManager.Instance.DisplayLevelUpUI();
        //レベルアップ時テキスト更新処理をする
        TrainingUIManager.Instance.UpdateLevelUpText(beforeLevel, afterLevel);
        //強化終了時用コルーチンを作動する
        StartCoroutine(EndTraining());
    }

    /// <summary>
    /// 移動速度強化処理
    /// </summary>
    private void MoveSpeedTraining(int index)
    {
        if (ClampLevel(GameManager.Instance.moveSpeedLevel)
            || ClampTraining(MOVE_SPEED_TRAINING_USE_BIS_COUNT)) return;

        //ビスを消費する
        GameManager.Instance.currentBisCount -= MOVE_SPEED_TRAINING_USE_BIS_COUNT;
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        //移動速度加算処理をする
        GameManager.Instance.playerStatusManager.AddMoveSpeed(MOVE_SPEED_AMOUNT);
        //レベルが上がる前のレベルを取得する
        int beforeLevel = GameManager.Instance.moveSpeedLevel;
        //移動速度レベルを1上げる
        GameManager.Instance.moveSpeedLevel++;
        //レベルが上がった後のレベルを取得する
        int afterLevel = GameManager.Instance.moveSpeedLevel;
        //レベルテキスト更新処理をする
        TrainingUIManager.Instance.UpdateCurrentLevelText(index, GameManager.Instance.moveSpeedLevel);
        //レベルアップUI表示処理をする
        TrainingUIManager.Instance.DisplayLevelUpUI();
        //レベルアップ時テキスト更新処理をする
        TrainingUIManager.Instance.UpdateLevelUpText(beforeLevel, afterLevel);
        //強化終了時用コルーチンを作動する
        StartCoroutine(EndTraining());
    }

    /// <summary>
    /// 攻撃力強化処理
    /// </summary>
    private void AttackPowerTraining(int index)
    {
        if (ClampLevel(GameManager.Instance.attackPowerLevel)
            || ClampTraining(ATTACK_POWER_TRAINING_USE_BIS_COUNT)) return;

        //ビスを消費する
        GameManager.Instance.currentBisCount -= ATTACK_POWER_TRAINING_USE_BIS_COUNT;
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        //攻撃力加算処理をする
        GameManager.Instance.playerStatusManager.AddAttackPower(ATTACK_POWER_AMOUNT);
        //レベルが上がる前のレベルを取得する
        int beforeLevel = GameManager.Instance.attackPowerLevel;
        //攻撃力レベルを1上げる
        GameManager.Instance.attackPowerLevel++;
        //レベルが上がった後のレベルを取得する
        int afterLevel = GameManager.Instance.attackPowerLevel;
        //レベルテキスト更新処理をする
        TrainingUIManager.Instance.UpdateCurrentLevelText(index, GameManager.Instance.attackPowerLevel);
        //レベルアップUI表示処理をする
        TrainingUIManager.Instance.DisplayLevelUpUI();
        //レベルアップ時テキスト更新処理をする
        TrainingUIManager.Instance.UpdateLevelUpText(beforeLevel, afterLevel);
        //強化終了時用コルーチンを作動する
        StartCoroutine(EndTraining());
    }

    /// <summary>
    /// 充電強化処理
    /// </summary>
    private void BatteryTraining(int index)
    {
        if (ClampLevel(GameManager.Instance.batteryLevel)
            || ClampTraining(BATTERY_TRAINING_USE_BIS_COUNT)) return;

        //ビスを消費する
        GameManager.Instance.currentBisCount -= BATTERY_TRAINING_USE_BIS_COUNT;
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        //充電増加間隔減算処理をする
        GameManager.Instance.playerStatusManager.ReduceBatteryUpInterval(BATTERY_UP_INTERVAL_AMOUNT);
        //攻撃時充電消費量減算処理をする
        GameManager.Instance.playerStatusManager.ReduceAttackExpendBattery(ATTACK_EXPEND_BATTERY_AMOUNT);
        //レベルが上がる前のレベルを取得する
        int beforeLevel = GameManager.Instance.batteryLevel;
        //充電レベルを1上げる
        GameManager.Instance.batteryLevel++;
        //レベルが上がった後のレベルを取得する
        int afterLevel = GameManager.Instance.batteryLevel;
        //レベルテキスト更新処理をする
        TrainingUIManager.Instance.UpdateCurrentLevelText(index, GameManager.Instance.batteryLevel);
        //レベルアップUI表示処理をする
        TrainingUIManager.Instance.DisplayLevelUpUI();
        //レベルアップ時テキスト更新処理をする
        TrainingUIManager.Instance.UpdateLevelUpText(beforeLevel, afterLevel);
        //強化終了時用コルーチンを作動する
        StartCoroutine(EndTraining());
    }

    /// <summary>
    /// 強化制限処理
    /// </summary>
    /// <param name="useBisCount"></param>
    /// <returns></returns>
    private bool ClampTraining(int useBisCount)
    {
        //現在のビス数が強化に必要なビス数より少なかったら
        if (GameManager.Instance.currentBisCount < useBisCount)
        {
            //ビス不足UI表示処理をする
            TrainingUIManager.Instance.DisplayShortageBisUI();
            //制限する
            return true;
        }

        //制限しない
        return false;
    }

    /// <summary>
    /// レベル制限処理
    /// </summary>
    /// <param name="level"></param>
    /// <returns></returns>
    private bool ClampLevel(int level)
    {
        //レベルが上限を超えていたら
        if (level >= LEVEL_MAX)
        {
            //レベル上限UI表示処理をする
            TrainingUIManager.Instance.DisplayLimitLevelUI();
            //制限する
            return true;
        }

        //制限しない
        return false;
    }

    /// <summary>
    /// 強化終了時用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator EndTraining()
    {
        //暫く待機する
        yield return new WaitForSecondsRealtime(TRAINING_TIME);
        //押下フラグをfalseにする
        GameManager.Instance.buttonPushFlag = false;

        //インスタンスがある且つ、現在のタスクが「ロボットを強化する」だったら
        if (TutorialManager.Instance != null
            && TutorialManager.Instance.currentTaskType == TutorialTaskType.TrainingRobot)
        {
            //テキスト更新処理をする
            TutorialManager.Instance.UpdateNavigatorText();
            //暫く待機する
            yield return new WaitForSecondsRealtime(TEXT_UPDATE_TIME);
            //テキスト更新処理をする
            TutorialManager.Instance.UpdateNavigatorText();
        }
    }
}
