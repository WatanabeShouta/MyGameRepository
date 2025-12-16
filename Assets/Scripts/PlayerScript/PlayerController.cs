using System.Collections;
using UnityEngine;
using static GameConst;

/// <summary>
/// プレイヤー制御クラス
/// </summary>
public class PlayerController : MonoBehaviour
{
    public GameObject hitEffect;               //ヒットエフェクト
    public GameObject chargeEffect;            //充電エフェクト
    public float rotateSpeed;                  //回転速度
    public float friction;                     //慣性の減衰率
    public float turnResistance;               //方向転換時の速度抑制率

    private HPManager hpManager;               //HPManager参照用
    private Rigidbody rbody;                   //Rigidbody参照用
    private Animator playerAnimator;           //Animator参照用
    private PlayerAnimation playerAnimation;   //PlayerAnimation参照用
    private Renderer playerRenderer;           //Renderer参照用
    private Material playerMaterial;           //Material参照用
    private BoxCollider attackTrigger;         //攻撃トリガー
    private GameObject hitEffectObject;        //ヒットエフェクトオブジェクト
    private GameObject chargeEffectObject;     //充電エフェクトオブジェクト
    private GimmickController currentLift;     //現在乗っているリフト
    private PlayerStatusManager currentStatus; //現在のステータス
    private Vector3 playerPos;                 //現在地
    private Vector3 startPos;                  //スタート地点
    private Vector3 slipVelocity;              //滑る時の速度
    private Vector3 resetPos;                  //リセット位置
    private Vector3 previousLiftPos;           //前回のリフトの位置
    private Color defaultColor;                //元の色
    private bool moveFlag;                     //移動フラグ
    private bool attackFlag;                   //攻撃フラグ
    private bool damageFlag;                   //被ダメージフラグ
    private bool dieFlag;                      //死亡フラグ
    private bool groundFlag;                   //着地フラグ
    private bool onSlipGroundFlag;             //滑る床着地フラグ
    private bool recordResetPosFlag;           //リセット位置記録フラグ
    private bool onLiftFlag;                   //リフトフラグ
    private bool fallFlag;                     //落下フラグ
    private bool chargeFlag;                   //充電可能フラグ
    private float moveX;                       //移動量（X軸）
    private float moveZ;                       //移動量（Z軸）
    private int damageCounter;                 //被ダメージ回数

    private void Start()
    {
        //参照する
        rbody = this.GetComponent<Rigidbody>();
        attackTrigger = this.GetComponentInChildren<BoxCollider>();
        playerAnimator = this.GetComponent<Animator>();
        playerAnimation = new PlayerAnimation(playerAnimator);
        hpManager = this.GetComponent<HPManager>();
        playerRenderer = this.transform.GetChild(1).GetComponent<Renderer>();
        playerMaterial = playerRenderer.materials[1];
        //初期化する
        moveX = 0;
        moveZ = 0;
        damageCounter = 0;
        moveFlag = false;
        attackFlag = false;
        damageFlag = false;
        dieFlag = false;
        groundFlag = false;
        onSlipGroundFlag = false;
        recordResetPosFlag = false;
        onLiftFlag = false;
        fallFlag = false;
        chargeFlag = false;
        playerPos = Vector3.zero;
        startPos = Vector3.zero;
        slipVelocity = Vector3.zero;
        resetPos = Vector3.zero;
        defaultColor = playerMaterial.color;
        currentStatus = GameManager.Instance.playerStatusManager;
        //当たり判定を無効にする
        attackTrigger.enabled = false;
        //スタート地点を取得する
        startPos = this.transform.position;
        //リセット位置を記録する
        resetPos = startPos;
        //最大HPを設定する
        hpManager.InitializeHP(PLAYER_HP_MAX);
    }

    private void Update()
    {
        //死亡フラグがtrue且つ、落ちる床またはリフトに乗っていなかったら
        if (dieFlag && !CheckOnFallGroundAndLiftGround())
        {
            //速度を0にする
            rbody.velocity = Vector3.zero;
            return;
        }

        //現在地を取得する
        playerPos = this.transform.position;
        //移動量をリセットする
        moveX = 0;
        moveZ = 0;
        //キー押下判定処理をする
        InputProcess();
        //Enemyタグを持つオブジェクトを取得する
        GameObject[] enemyArray = GameObject.FindGameObjectsWithTag(GameManager.Instance.SetTag(2));

        //敵が存在したら
        if (enemyArray.Length != 0)
        {
            //敵対面時処理をする
            EncountEnemy(enemyArray);
        }
    }

    private void FixedUpdate()
    {
        //死亡フラグがtrue且つ、落ちる床またはリフトに乗っていなかったら
        if (dieFlag && !CheckOnFallGroundAndLiftGround())
        {
            //速度を0にする
            rbody.velocity = Vector3.zero;
            return;
        }

        //地面検知処理をする
        groundFlag = CheckOnGround();
        //滑る床検知処理をする
        onSlipGroundFlag = CheckOnSlipGround();
        //移動ベクトルを作成する
        Vector3 moveVector = new Vector3(moveX, 0, moveZ).normalized;
        //空中での移動量を抑制する
        float currentMoveSpeed = groundFlag ? currentStatus.moveSpeed : currentStatus.moveSpeed * MOVE_RESTRAINT_RATE;

        //滑る床着地フラグがtrueだったら
        if (onSlipGroundFlag)
        {
            //滑る処理をする
            SlipAction(moveVector, currentMoveSpeed);
        }
        //滑る床着地フラグがfalseだったら
        else
        {
            //移動処理をする
            MoveAction(moveVector, currentMoveSpeed);
        }

        //速度が0ではなかったら、回転処理をする
        if (moveVector != Vector3.zero) RotateAction(moveVector);

        //滑る床着地フラグがtrue且つ、着地フラグがfalse且つ、
        //空中にいなかったら、ジャンプ終了処理をする
        if (onSlipGroundFlag && !groundFlag && Mathf.Abs(rbody.velocity.y) < 0.01f) EndJumpAction();

        //着地フラグがtrue且つ、リフトフラグがtrue且つ、リフトに乗っていたら
        if (groundFlag && onLiftFlag && currentLift != null)
        {
            //リフト上での移動処理をする
            OnLiftMoveAction();
            //飛び跳ね防止処理をする
            PreventBounce();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //Groundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(4)))
        {
            //ジャンプ終了処理をする
            EndJumpAction();
        }
        //SlipGroundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(7)))
        {
            //チュートリアル時処理をする
            TutorialProcess(TutorialTaskType.OnSlipGround);
            //ジャンプ終了処理をする
            EndJumpAction();
        }
        //FallGroundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(6)))
        {
            //チュートリアル時処理をする
            TutorialProcess(TutorialTaskType.OnFallGround);
            //ジャンプ終了処理をする
            EndJumpAction();
        }
        //LiftGroundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(5)))
        {
            //リフトフラグをtrueにする
            onLiftFlag = true;
            //参照する
            currentLift = collision.gameObject.GetComponent<GimmickController>();
            //リフトの位置を取得する
            previousLiftPos = currentLift.transform.position;
            //チュートリアル時処理をする
            TutorialProcess(TutorialTaskType.OnLiftGround);
            //ジャンプ終了処理をする
            EndJumpAction();
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        //Groundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(4)))
        {
            //着地フラグをfalseにする
            groundFlag = false;
        }
        //SlipGroundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(7)))
        {
            //滑る床着地フラグをfalseにする
            onSlipGroundFlag = false;
            //滑る時の速度を0にする
            slipVelocity = Vector3.zero;
        }
        //LiftGroundタグを持つオブジェクトに接触したら
        if (collision.gameObject.CompareTag(GameManager.Instance.SetTag(5)))
        {
            //リフトフラグをfalseにする
            onLiftFlag = false;
            //リフトを設定しない
            currentLift = null;
            //リフトの位置を0にする
            previousLiftPos = Vector3.zero;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //UnderGroundタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(8)))
        {
            //落下時処理用コルーチンを作動する
            StartCoroutine(FallProcess());
        }
        //EnemyATriggerタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(3)))
        {
            //被ダメージ処理用コルーチンを作動する
            StartCoroutine(DamageProcess(other));
        }
        //ChargeSpotタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(9)))
        {
            //立入フラグをtrueにする
            GameManager.Instance.inChargeSpotFlag = true;
            //充電可能フラグをtrueにする
            chargeFlag = true;
            //リセット位置記録フラグをtrueにする
            recordResetPosFlag = true;
            //リセット位置を記録する
            resetPos = other.transform.position;
            //落下フラグがfalseだったら、チェックポイント登録UI更新処理をする
            if (!fallFlag) UIManager.Instance.UpdateEntryCheckPointUI();
        }
        //GoalSpotタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(10)))
        {
            //ゴール時処理をする
            GoalProcess();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //ChargeSpotタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(9)))
        {
            //立入フラグをfalseにする
            GameManager.Instance.inChargeSpotFlag = false;
        }
    }

    /// <summary>
    /// 足音再生処理
    /// </summary>
    public void FootStepOfPlayer()
    {
        //足音SEを再生する
        SEManager.Instance.PlaySE(4);
    }

    /// <summary>
    /// 攻撃トリガー有効処理
    /// </summary>
    public void ValidAttackTriggerOfPlayer()
    {
        //当たり判定を有効にする
        attackTrigger.enabled = true;
    }

    /// <summary>
    /// 攻撃アニメーション終了処理
    /// </summary>
    public void EndAttackAnimationOfPlayer()
    {
        //攻撃アニメーションを終了する
        playerAnimation.SetAttack(false);
        //歩行アニメーションを終了する
        playerAnimation.SetWalk(false);
        //当たり判定を無効にする
        attackTrigger.enabled = false;
    }

    /// <summary>
    /// 死亡時処理
    /// </summary>
    public void DieProcess()
    {
        if (TutorialManager.Instance != null) return;

        //死亡アニメーションを開始する
        playerAnimation.SetDie();
        //死亡後処理用コルーチンを作動する
        StartCoroutine(AfterDieProcess());
    }

    /// <summary>
    /// キー押下判定処理
    /// </summary>
    private void InputProcess()
    {
        if (GameManager.Instance.courseClearFlag
            || TrainingManager.Instance.InTrainingFlag
            || attackFlag || damageFlag || dieFlag) return;

        //WASDキー押下時処理をする
        Process_WASD();

        if (!groundFlag) return;

        //Enterキー押下時処理をする
        Process_Enter();
        //Spaceキー押下時処理をする
        Process_Space();
        //Eキー押下時処理をする
        Process_E();
    }

    /// <summary>
    /// WASDキー押下時処理
    /// </summary>
    private void Process_WASD()
    {
        //移動フラグをfalseにする
        moveFlag = false;

        //Wキーが押されたら奥に移動させ、移動フラグをtrueにする
        if (Input.GetKey(KeyCode.W)) { moveZ = currentStatus.moveSpeed; moveFlag = true; }
        //Aキーが押されたら左に移動させ、移動フラグをtrueにする
        if (Input.GetKey(KeyCode.A)) { moveX = -currentStatus.moveSpeed; moveFlag = true; }
        //Sキーが押されたら手前に移動させ、移動フラグをtrueにする
        if (Input.GetKey(KeyCode.S)) { moveZ = -currentStatus.moveSpeed; moveFlag = true; }
        //Dキーが押されたら右に移動させ、移動フラグをtrueにする
        if (Input.GetKey(KeyCode.D)) { moveX = currentStatus.moveSpeed; moveFlag = true; }

        //移動フラグがtrueだったら歩行アニメーションを開始する
        if (moveFlag) { playerAnimation.SetWalk(true); }

        //WASDキーを離されたら
        if (Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.A)
            || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.D))
        {
            //歩行アニメーションを終了する
            playerAnimation.SetWalk(false);
        }
    }

    /// <summary>
    /// Enterキー押下時処理
    /// </summary>
    private void Process_Enter()
    {
        //Enterキーを押された且つ、被ダメージフラグがfalse且つ、
        //チャージスポット立入フラグがfalseだったら
        if (Input.GetKeyDown(KeyCode.Return)
            && !damageFlag
            && !GameManager.Instance.inChargeSpotFlag)
        {
            //攻撃処理用コルーチンを作動する
            StartCoroutine(AttackProcess());
        }
    }

    /// <summary>
    /// Spaceキー押下時処理
    /// </summary>
    private void Process_Space()
    {
        //Spaceキーを押された且つ、被ダメージフラグがfalse且つ、
        //チャージスポット立入フラグがfalseだったら
        if (Input.GetKeyDown(KeyCode.Space)
            && !damageFlag
            && !GameManager.Instance.inChargeSpotFlag)
        {
            //ジャンプ処理をする
            JumpAction(currentStatus.jumpPower);
        }
    }

    /// <summary>
    /// Eキー押下時処理
    /// </summary>
    private void Process_E()
    {
        //Eキーを押された且つ、立入フラグがtrueだったら
        if (Input.GetKey(KeyCode.E) && GameManager.Instance.inChargeSpotFlag)
        {
            //充電が最大値になっていたら
            if (BatteryManager.Instance.GetBattery() >= BATTERY_MAX)
            {
                //充電エフェクトを削除する
                if (chargeEffectObject != null) Destroy(chargeEffectObject);
                return;
            }

            //充電フラグをtrueにする
            GameManager.Instance.chargeBatteryFlag = true;

            //充電可能フラグがtrueだったら
            if (chargeFlag)
            {
                //充電可能フラグをfalseにする
                chargeFlag = false;
                //充電SEを再生する
                SEManager.Instance.PlaySE(3);
                //充電エフェクトを生成する
                chargeEffectObject = Instantiate(
                    chargeEffect, resetPos - new Vector3(0, 1.75f, 0), Quaternion.Euler(90.0f, 0, 0));
            }
        }
        //Eキーを離された且つ、立入フラグがfalseだったら
        if (Input.GetKeyUp(KeyCode.E) || !GameManager.Instance.inChargeSpotFlag)
        {
            //充電フラグをfalseにする
            GameManager.Instance.chargeBatteryFlag = false;
            //充電可能フラグをtrueにする
            chargeFlag = true;
            //充電エフェクトを削除する
            if (chargeEffectObject != null) Destroy(chargeEffectObject);
        }
    }

    /// <summary>
    /// 敵対面時処理
    /// </summary>
    private void EncountEnemy(GameObject[] enemyArray)
    {
        //最も近い距離
        float nearestDistance = Mathf.Infinity;
        //最も近い敵オブジェクト
        GameObject nearestEnemy = null;

        //すべての敵オブジェクトを取得する
        foreach (GameObject enemy in enemyArray)
        {
            //プレイヤー敵接近フラグをfalseにする
            GameManager.Instance.approachFlag = false;
            //敵オブジェクト間の距離を取得する
            float distance = Vector3.Distance(playerPos, enemy.transform.position);

            //最も近い距離になったら
            if (distance < nearestDistance)
            {
                //最も近い距離に設定する
                nearestDistance = distance;
                //最も近い敵オブジェクトに設定する
                nearestEnemy = enemy;
            }

            //参照する
            HPManager enemyHPManager = enemy.GetComponent<HPManager>();
            //UIを非表示にする
            enemyHPManager.HPUI.SetActive(false);
        }

        //敵との距離が一定数以下だったら
        if (nearestDistance <= POSSIBLE_ATTACK_DISTANCE)
        {
            if (nearestEnemy == null) return;

            //プレイヤー敵接近フラグをtrueにする
            GameManager.Instance.approachFlag = true;
            //敵の現在地を取得する
            Vector3 enemyPos = nearestEnemy.transform.position;

            //移動フラグがfalse且つ、チャージスポット立入フラグがfalseだったら
            if (!moveFlag && !GameManager.Instance.inChargeSpotFlag)
            {
                //敵の方向を向かせる
                this.transform.LookAt(new Vector3(enemyPos.x, playerPos.y, enemyPos.z));
            }
            
            //参照する
            HPManager targetHPManager = nearestEnemy.GetComponent<HPManager>();
            //UIを表示する
            targetHPManager.HPUI.SetActive(true);
        }
    }

    /// <summary>
    /// 地面検知処理
    /// </summary>
    /// <returns></returns>
    private bool CheckOnGround()
    {
        //レイが検知したら
        if (Physics.Raycast(
            playerPos, Vector3.down, out RaycastHit hit, CHECK_GROUND_RAY_DISTANCE))
        {
            //GroundまたはSlipGroundまたはFallGroundまたはLiftGroundタグを持つオブジェクトを返す
            return hit.collider.CompareTag(GameManager.Instance.SetTag(4))
                || hit.collider.CompareTag(GameManager.Instance.SetTag(5))
                || hit.collider.CompareTag(GameManager.Instance.SetTag(6))
                || hit.collider.CompareTag(GameManager.Instance.SetTag(7));
        }

        return false;
    }

    /// <summary>
    /// 滑る床検知処理
    /// </summary>
    /// <returns></returns>
    private bool CheckOnSlipGround()
    {
        //レイが検知したら
        if (Physics.Raycast(
            playerPos, Vector3.down, out RaycastHit hit, CHECK_GROUND_RAY_DISTANCE))
        {
            //SlipGroundタグを持つオブジェクトを返す
            return hit.collider.CompareTag(GameManager.Instance.SetTag(7));
        }

        return false;
    }

    /// <summary>
    /// 落ちる床とリフト検知処理
    /// </summary>
    /// <returns></returns>
    private bool CheckOnFallGroundAndLiftGround()
    {
        //レイが検知したら
        if (Physics.Raycast(
            playerPos, Vector3.down, out RaycastHit hit, CHECK_GROUND_RAY_DISTANCE))
        {
            //FallGroundまたはLiftGroundタグを持つオブジェクトを返す
            return hit.collider.CompareTag(GameManager.Instance.SetTag(5))
                || hit.collider.CompareTag(GameManager.Instance.SetTag(6));
        }

        return false;
    }

    /// <summary>
    /// 移動処理
    /// </summary>
    private void MoveAction(Vector3 moveVector, float currentMoveSpeed)
    {
        //移動量を取得する
        Vector3 moveAmount = moveVector * currentMoveSpeed;
        //移動させる
        rbody.velocity = new Vector3(moveAmount.x, rbody.velocity.y, moveAmount.z);
    }

    /// <summary>
    /// 回転処理
    /// </summary>
    /// <param name="moveVector"></param>
    private void RotateAction(Vector3 moveVector)
    {
        //向く方向を取得する
        Quaternion direction = Quaternion.LookRotation(moveVector);
        //回転させる
        transform.rotation
            = Quaternion.RotateTowards(this.transform.rotation, direction, rotateSpeed * Time.fixedDeltaTime);
    }

    /// <summary>
    /// 滑る処理
    /// </summary>
    private void SlipAction(Vector3 moveVector, float currentMoveSpeed)
    {
        //移動していたら
        if (moveVector != Vector3.zero)
        {
            //滑る挙動をさせる
            float angleDiff = Vector3.Angle(slipVelocity, moveVector);
            float resistance = Mathf.Lerp(1.0f, turnResistance, angleDiff / 180.0f);
            slipVelocity += moveVector * currentMoveSpeed * resistance * Time.fixedDeltaTime;
        }

        //慣性を加える
        rbody.velocity = new Vector3(slipVelocity.x, rbody.velocity.y, slipVelocity.z);
        //減速させる
        slipVelocity = new Vector3(slipVelocity.x * friction, 0, slipVelocity.z * friction);
    }

    /// <summary>
    /// ジャンプ処理
    /// </summary>
    /// <param name="power"></param>
    private void JumpAction(float power)
    {
        //ジャンプSEを再生する
        SEManager.Instance.PlaySE(7);
        //ジャンプアニメーションを開始する
        playerAnimation.SetJump(true);
        //ジャンプさせる
        rbody.velocity = new Vector3(rbody.velocity.x, power, rbody.velocity.z);
    }

    /// <summary>
    /// ジャンプ終了処理
    /// </summary>
    private void EndJumpAction()
    {
        //ジャンプアニメーションを終了する
        playerAnimation.SetJump(false);
    }

    /// <summary>
    /// リフト上での移動処理
    /// </summary>
    private void OnLiftMoveAction()
    {
        //リフトの位置を取得する
        Vector3 currentLiftPos = currentLift.transform.position;

        //リフトが移動していたら
        if (previousLiftPos != Vector3.zero)
        {
            //リフトの移動量を取得する
            Vector3 liftMoveAmount = currentLiftPos - previousLiftPos;
            //リフトの移動量を加算する
            this.transform.position += liftMoveAmount;
        }

        //リフトの位置を更新する
        previousLiftPos = currentLiftPos;
    }

    /// <summary>
    /// 飛び跳ね防止処理
    /// </summary>
    private void PreventBounce()
    {
        //現在の速度を取得する
        Vector3 currentVelocity = rbody.velocity;

        //Y方向の速度が0未満だったら
        if (currentVelocity.y < 0)
        {
            //Y方向の速度を0にする
            currentVelocity.y = 0;
            //速度を更新する
            rbody.velocity = currentVelocity;
        }
    }

    /// <summary>
    /// チュートリアル時処理
    /// </summary>
    /// <param name="taskType"></param>
    private void TutorialProcess(TutorialTaskType taskType)
    {
        //インスタンスがある且つ、現在のタスクだったら
        if (TutorialManager.Instance != null
            && TutorialManager.Instance.currentTaskType == taskType)
        {
            //テキスト更新処理をする
            TutorialManager.Instance.UpdateNavigatorText();
        }
    }

    /// <summary>
    /// ゴール時処理
    /// </summary>
    private void GoalProcess()
    {
        //コースクリアフラグをtrueにする
        GameManager.Instance.courseClearFlag = true;
        //コースクリアBGM再生処理をする
        BGMManager.Instance.PlayCourseClearBGM();
        //次のコース番号を取得する
        int nextCourseIndex = GameManager.Instance.currentCourseIndex + 1;

        //解放済みコース数が最大コース数未満且つ、次のコースが未解放だったら
        if (nextCourseIndex < COURSE_MAX
            && GameManager.Instance.unlockCourseCount <= nextCourseIndex)
        {
            //解放済みコース数を加算する
            GameManager.Instance.unlockCourseCount++;
        }

        //全オブジェクトリセット処理をする
        GameManager.Instance.ResetAllObject();
        //クリアタイムを取得する
        float clearTime = FindObjectOfType<CountDownTimer>().GetElapsedTime();
        //充電の残量を取得する
        int remainBattery = BatteryManager.Instance.GetBattery();
        //倒した敵の数を取得する
        int killEnemyCount = GameManager.Instance.killEnemyCount;
        //リザルト用テキスト表示処理をする
        UIManager.Instance.DisplayClearTimeText(clearTime);
        UIManager.Instance.DisplayRemainBatteryText(remainBattery);
        UIManager.Instance.DisplayKillEnemyCountText(killEnemyCount);
        //ランク設定処理をする
        ResultManager.Instance.SetRank(
            GameManager.Instance.currentCourseIndex, clearTime, remainBattery, killEnemyCount);
        //ステージクリアUI表示処理をする
        UIManager.Instance.DisplayCourseClearUI();
    }

    /// <summary>
    /// 被ダメージ時点滅処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator BlinkDamageColor()
    {
        //点滅する回数分繰り返す
        for (int i = 0; i < BLINK_COUNT; i++)
        {
            //暫く待機する
            yield return new WaitForSeconds(BLINK_TIME);
            //被ダメージ時の色を設定する
            playerMaterial.color = Color.red;
            //暫く待機する
            yield return new WaitForSeconds(BLINK_TIME);
            //元の色を設定する
            playerMaterial.color = defaultColor;
        }
    }

    /// <summary>
    /// 落下時処理用コルーチン
    /// </summary>
    private IEnumerator FallProcess()
    {
        //落下フラグをtrueにする
        fallFlag = true;

        //最小限のビス数があったら
        if (GameManager.Instance.currentBisCount >= BIS_MINIMUM)
        {
            //減らすビス数を取得する
            int lostBisCount = Random.Range(1, 4);
            //ビス数を減らす
            GameManager.Instance.currentBisCount -= lostBisCount;
            //損失ビスUI更新処理をする
            UIManager.Instance.UpdateLostBisUI(lostBisCount);
            //全獲得ビステキスト更新処理をする
            TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
        }

        //インスタンスがなかったら、全オブジェクトリセット処理をする
        if (TutorialManager.Instance == null) GameManager.Instance.ResetAllObject();

        //全ギミックリセット処理をする
        GameManager.Instance.ResetAllGimmick();
        //リセット位置に移動させる
        this.transform.position = recordResetPosFlag ? resetPos : startPos;
        //暫く待機する
        yield return new WaitForSeconds(FALL_WAIT_TIME);
        //落下フラグをfalseにする
        fallFlag = false;
    }

    /// <summary>
    /// 攻撃処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator AttackProcess()
    {
        //素振りSEを再生する
        SEManager.Instance.PlaySE(9);
        //攻撃アニメーションを開始する
        playerAnimation.SetAttack(true);
        //攻撃フラグをtrueにする
        attackFlag = true;
        //暫く待機する
        yield return new WaitForSeconds(PLAYER_ATTACK_COOL_DOWN_TIME);
        //攻撃フラグをfalseにする
        attackFlag = false;
    }

    /// <summary>
    /// 被ダメージ処理用コルーチン
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    private IEnumerator DamageProcess(Collider other)
    {
        //被ダメージフラグをtrueにする
        damageFlag = true;
        //被ダメージ回数を加算する
        damageCounter++;
        //攻撃SEを再生する
        SEManager.Instance.PlaySE(0);
        //ヒットエフェクトを生成する
        hitEffectObject = Instantiate(hitEffect, this.transform.position, Quaternion.identity);
        //生成済みエフェクトリストに追加する
        GameManager.Instance.unUseEffectList.Add(hitEffectObject);
        //歩行アニメーションを終了する
        playerAnimation.SetWalk(false);
        //ダメージアニメーションを開始する
        playerAnimation.SetDamage();
        //被ダメージ時点滅処理用コルーチンを作動する
        StartCoroutine(BlinkDamageColor());
        //参照する
        EnemyController enemyController = other.GetComponentInParent<EnemyController>();

        //参照できたら
        if (enemyController != null)
        {
            //敵の攻撃力を取得する
            int damage = enemyController.attackPower;
            //被ダメージ時HP処理をする
            hpManager.DamageExpendHP(damage);
        }

        //暫く待機する
        yield return new WaitForSeconds(PLAYER_DAMAGE_COOL_DOWN_TIME);
        //被ダメージ回数を減算する
        damageCounter--;

        //被ダメージ回数が0以下だったら
        if (damageCounter <= 0)
        {
            //被ダメージ回数を0にする
            damageCounter = 0;
            //被ダメージフラグをfalseにする
            damageFlag = false;
        }
    }

    /// <summary>
    /// 死亡後処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator AfterDieProcess()
    {
        //死亡フラグをtrueにする
        dieFlag = true;
        //ロボット故障SEを再生する
        SEManager.Instance.PlaySE(11);
        //暫く待機する
        yield return new WaitForSeconds(DIE_COOL_DOWN_TIME);
        //死亡フラグをfalseにする
        dieFlag = false;
        //リセット位置記録フラグをfalseにする
        recordResetPosFlag = false;
        //プレイヤー敵接近フラグをfalseにする
        GameManager.Instance.approachFlag = false;
        //ゲームオーバー用コルーチンを作動する
        StartCoroutine(GameManager.Instance.GameOverProcess());
    }
}