using static GameConst;

/// <summary>
/// プレイヤー能力値制御クラス
/// </summary>
public class PlayerStatusManager
{
    public float moveSpeed { get; private set; }         //移動速度
    public float jumpPower { get; private set; }         //ジャンプ力
    public float batteryUpInterval { get; private set; } //充電増加間隔
    public int attackPower { get; private set; }         //攻撃力
    public int attackExpendBattery { get; private set; } //攻撃時充電消費量

    /// <summary>
    /// コンストラクター
    /// </summary>
    public PlayerStatusManager()
    {
        //ステータス初期化処理をする
        InitializeStatus();
    }

    /// <summary>
    /// ステータス初期化処理
    /// </summary>
    public void InitializeStatus()
    {
        //各ステータスを初期化する
        moveSpeed = INITIAL_MOVE_SPEED;
        jumpPower = INITIAL_JUMP_POWER;
        batteryUpInterval = INITIAL_BATTERY_UP_INTERVAL;
        attackPower = INITIAL_ATTACK_POWER;
        attackExpendBattery = INITIAL_ATTACK_EXPEND_BATTERY;
    }

    /// <summary>
    /// 移動速度加算処理
    /// </summary>
    /// <param name="amount"></param>
    public void AddMoveSpeed(float amount)
    {
        moveSpeed += amount;
    }

    /// <summary>
    /// ジャンプ力加算処理
    /// </summary>
    /// <param name="amount"></param>
    public void AddJumpPower(float amount)
    {
        jumpPower += amount;
    }

    /// <summary>
    /// 充電増加間隔減算処理
    /// </summary>
    /// <param name="amount"></param>
    public void ReduceBatteryUpInterval(float amount)
    {
        batteryUpInterval -= amount;
    }

    /// <summary>
    /// 攻撃力加算処理
    /// </summary>
    /// <param name="amount"></param>
    public void AddAttackPower(int amount)
    {
        attackPower += amount;
    }

    /// <summary>
    /// 攻撃時充電消費量減算処理
    /// </summary>
    /// <param name="amount"></param>
    public void ReduceAttackExpendBattery(int amount)
    {
        attackExpendBattery -= amount;
    }
}
