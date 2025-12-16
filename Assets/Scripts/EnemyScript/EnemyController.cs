using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static GameConst;

/// <summary>
/// 敵の種類列挙
/// </summary>
public enum EnemyType
{
    Slime,    //スライム
    Turtle,   //カメ
    Mummy,    //ミイラ
    BossMummy //ボスミイラ
}

/// <summary>
/// 敵制御クラス
/// </summary>
public class EnemyController : MonoBehaviour
{
    public GameObject lifeObject;     //ライフ
    public GameObject bisObject;      //ビス
    public GameObject hitEffect;      //ヒットエフェクト
    public GameObject smokeEffect;    //煙エフェクト
    public EnemyType enemyType;       //敵の種類
    public Vector3 bossMummyStartPos; //ボスミイラの初期位置
    public float moveSpeed;           //移動速度
    public int attackPower;           //攻撃力

    private HPManager hpManager;               //HPManager参照用
    private EnemyAnimation enemyAnimation;     //EnemyAnimation参照用
    private Rigidbody rbody;                   //Rigidbody参照用
    private Animator enemyAnimator;            //Animator参照用
    private NavMeshAgent navMeshAgent;         //NavMeshAgent参照用
    private Renderer[] enemyRenderer;          //Renderer参照用
    private BoxCollider attackTrigger;         //攻撃トリガー
    private PlayerStatusManager currentStatus; //現在のステータス
    private Coroutine attackCoroutine;         //攻撃処理用コルーチン
    private GameObject hitEffectObject;        //ヒットエフェクトオブジェクト
    private GameObject smokeEffectObject;      //煙エフェクトオブジェクト
    private Vector3 playerPos;                 //プレイヤーの位置
    private Color defaultColor;                //元の色
    private bool attackFlag;                   //攻撃フラグ
    private bool damageFlag;                   //被ダメージフラグ
    private bool dieFlag;                      //死亡フラグ
    private int minBisCount;                   //最小ビス数
    private int maxBisCount;                   //最大ビス数

    //マテリアルリスト
    private List<Material> enemyMaterialList = new List<Material>();

    //ドロップ位置
    private readonly Vector3 DROP_POSITION = new Vector3(0, 0.25f, 0);
    //ドロップ回転
    private readonly Quaternion DROP_ROTATION = Quaternion.Euler(-90.0f, 0, -90.0f);

    private void Start()
    {
        //参照する
        hpManager = this.GetComponent<HPManager>();
        rbody = this.GetComponent<Rigidbody>();
        enemyAnimator = this.GetComponent<Animator>();
        enemyAnimation = new EnemyAnimation(enemyAnimator);
        navMeshAgent = this.GetComponent<NavMeshAgent>();
        enemyRenderer = this.GetComponentsInChildren<Renderer>();
        attackTrigger = this.GetComponentInChildren<BoxCollider>();
        currentStatus = GameManager.Instance.playerStatusManager;
        enemyMaterialList.Clear();

        //すべての参照元を取得する
        foreach (Renderer renderer in enemyRenderer)
        {
            //リストに追加する
            enemyMaterialList.Add(renderer.material);
        }

        //元の色を取得する
        if (enemyMaterialList.Count > 0) defaultColor = enemyMaterialList[0].color;

        //初期化する
        attackFlag = false;
        damageFlag = false;
        dieFlag = false;
        rbody.isKinematic = true;
        attackTrigger.enabled = false;
        navMeshAgent.speed = moveSpeed;
        navMeshAgent.stoppingDistance = FOLLOW_STOP_DISTANCE;
        //敵の種類に応じた最大HPを設定する
        hpManager.InitializeHP(GetHPByEnemyType(enemyType));

        //敵の種類がボスミイラだったら
        if (enemyType == EnemyType.BossMummy)
        {
            //ボス戦BGM再生処理をする
            BGMManager.Instance.PlayBossBattleBGM();
            //初期位置を取得する
            bossMummyStartPos = this.transform.position;
        }
    }

    private void Update()
    {
        if (dieFlag) return;

        //プレイヤーの位置を取得する
        playerPos = GameObject.FindGameObjectWithTag(GameManager.Instance.SetTag(0)).transform.position;
        //プレイヤー間の距離を取得する
        float distance = Vector3.Distance(this.transform.position, playerPos);
        //向きを取得する
        Vector3 direction = (playerPos - this.transform.position).normalized;
        //検知範囲内フラグを設定する
        bool inDetectionFlag = distance <= DETECTION_PLAYER_DISTANCE;
        //追従範囲内フラグを設定する
        bool inFollowFlag = distance > FOLLOW_STOP_DISTANCE && inDetectionFlag;
        //攻撃範囲内フラグを設定する
        bool inAttackFlag = distance <= navMeshAgent.stoppingDistance;
        //検知範囲内フラグがtrue且つ、攻撃フラグがfalseだったら、プレイヤーの方向を向かせる
        if (inDetectionFlag && !attackFlag) LookAtPlayer(direction);
        //状況に応じた挙動処理をする
        ActionProcess(inDetectionFlag, inFollowFlag, inAttackFlag);
    }

    private void OnTriggerEnter(Collider other)
    {
        //PlayerATriggerタグを持つオブジェクトに接触したら
        if (other.gameObject.CompareTag(GameManager.Instance.SetTag(1))
            && !damageFlag)
        {
            //被ダメージ処理用コルーチンを作動する
            StartCoroutine(DamageProcess());
        }
    }

    /// <summary>
    /// 攻撃トリガー有効処理
    /// </summary>
    public void ValidAttackTriggerOfEnemy()
    {
        //当たり判定を有効にする
        attackTrigger.enabled = true;
    }

    /// <summary>
    /// 攻撃アニメーション終了処理
    /// </summary>
    public void EndAttackAnimationOfEnemy()
    {
        //攻撃アニメーションを終了する
        enemyAnimation.SetAttack(false);
        //当たり判定を無効にする
        attackTrigger.enabled = false;
    }

    /// <summary>
    /// 死亡時処理
    /// </summary>
    public void DieProcess()
    {
        //死亡アニメーションを開始する
        enemyAnimation.SetDie();
        //死亡後処理用コルーチンを作動する
        StartCoroutine(AfterDieProcess());
    }

    /// <summary>
    /// 敵の種類に応じた最大HPの取得処理
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private int GetHPByEnemyType(EnemyType type)
    {
        switch (type)
        {
            //スライムの場合
            case EnemyType.Slime:
                //最大HPを20にする
                return 20;
            
            //カメの場合
            case EnemyType.Turtle:
                //最大HPを50にする
                return 50;

            //ミイラの場合
            case EnemyType.Mummy:
                //最大HPを100にする
                return 100;

            //ボスミイラの場合
            case EnemyType.BossMummy:
                //最大HPを1000にする
                return 1000;

            //それ以外の場合
            default:
                //最大HPを20にする
                return 20;
        }
    }

    /// <summary>
    /// 敵の種類に応じたクールダウン時間の取得処理
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private float GetCoolDownTimeByEnemyType(EnemyType type)
    {
        switch (type)
        {
            //スライムの場合
            case EnemyType.Slime:
                //クールダウン時間を0.5にする
                return 0.5f;

            //カメの場合
            case EnemyType.Turtle:
                //クールダウン時間を5にする
                return 5.0f;

            //ミイラの場合
            case EnemyType.Mummy:
                //クールダウン時間を2.5にする
                return 2.5f;

            //ボスミイラの場合
            case EnemyType.BossMummy:
                //クールダウン時間を7.5にする
                return 7.5f;

            //それ以外の場合
            default:
                //クールダウン時間を2.5にする
                return 2.5f;
        }
    }

    /// <summary>
    /// 敵の種類に応じたドロップさせるビス数の取得処理
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private int GetBisDropCountByEnemyType(EnemyType type)
    {
        switch (type)
        {
            //スライムの場合
            case EnemyType.Slime:
                //1～3個ドロップさせる
                minBisCount = 1;
                maxBisCount = 3;
                break;

            //カメの場合
            case EnemyType.Turtle:
                //3～5個ドロップさせる
                minBisCount = 3;
                maxBisCount = 5;
                break;

            //ミイラの場合
            case EnemyType.Mummy:
                //5～7個ドロップさせる
                minBisCount = 5;
                maxBisCount = 7;
                break;

            //ボスミイラの場合
            case EnemyType.BossMummy:
                //10個ドロップさせる
                return 10;

            //それ以外の場合
            default:
                //ドロップさせない
                return 0;
        }

        //ランダムなビス数を返す
        return Random.Range(minBisCount, maxBisCount + 1);
    }

    /// <summary>
    /// 敵の種類に応じた煙エフェクトのスケール取得処理
    /// </summary>
    /// <param name="type"></param>
    /// <returns></returns>
    private Vector3 GetSmokeEffectScaleByEnemyType(EnemyType type)
    {
        switch (type)
        {
            //スライムの場合
            case EnemyType.Slime:
                //標準スケールにする
                return Vector3.one;

            //カメの場合
            case EnemyType.Turtle:
                //2倍のスケールにする
                return Vector3.one * 2.0f;

            //ミイラの場合
            case EnemyType.Mummy:
                //3倍のスケールにする
                return Vector3.one * 3.0f;

            //ボスミイラの場合
            case EnemyType.BossMummy:
                //10倍のスケールにする
                return Vector3.one * 10.0f;

            //それ以外の場合
            default:
                //標準スケールにする
                return Vector3.one;
        }
    }

    /// <summary>
    /// 向き更新処理
    /// </summary>
    private void LookAtPlayer(Vector3 dir)
    {
        if (dir == Vector3.zero) return;

        //向かせる方向を取得する
        Vector3 lookPos = this.transform.position + dir;
        //Y軸を固定する
        lookPos.y = this.transform.position.y;
        //プレイヤーの方向を向かせる
        this.transform.LookAt(lookPos);
    }

    /// <summary>
    /// 状況に応じた挙動処理
    /// </summary>
    /// <param name="inDetectionFlag"></param>
    /// <param name="inFollowFlag"></param>
    /// <param name="inAttackFlag"></param>
    private void ActionProcess(bool inDetectionFlag, bool inFollowFlag, bool inAttackFlag)
    {
        //検知範囲内フラグがfalseだったら
        if (!inDetectionFlag)
        {
            //ナビメッシュを停止する
            navMeshAgent.isStopped = true;
            //歩行アニメーションを停止する
            enemyAnimation.SetWalk(false);
            //攻撃処理用コルーチン停止処理をする
            StopAttackCoroutine();
        }
        //追従範囲内フラグがtrue且つ、攻撃フラグがfalseだったら
        else if (inFollowFlag && !attackFlag)
        {
            //ナビメッシュを再開する
            navMeshAgent.isStopped = false;
            //歩行アニメーションを開始する
            enemyAnimation.SetWalk(true);
            //プレイヤーを追従する
            navMeshAgent.SetDestination(playerPos);
        }
        //攻撃範囲内フラグがtrue且つ、攻撃フラグがfalse且つ、チャージスポット立入フラグがfalseだったら
        else if (inAttackFlag && !attackFlag && !GameManager.Instance.inChargeSpotFlag)
        {
            //ナビメッシュを停止する
            navMeshAgent.isStopped = true;
            //歩行アニメーションを停止する
            enemyAnimation.SetWalk(false);
            //攻撃処理用コルーチンを作動する
            if (attackCoroutine == null) attackCoroutine = StartCoroutine(AttackProcess());
        }
    }

    /// <summary>
    /// アイテムドロップ処理
    /// </summary>
    /// <returns></returns>
    private void DropRandomItem()
    {
        //ドロップさせる位置を取得する
        Vector3 dropPos = this.transform.position + DROP_POSITION;
        //ライフのドロップ確率を取得する
        bool probability = Random.value < LIFE_DROP_PROBABILITY;
        //ドロップさせるビス数を取得する
        int bisDropCount = GetBisDropCountByEnemyType(enemyType);

        //確率を引いていたら
        if (probability)
        {
            //ライフを生成する
            Instantiate(lifeObject, dropPos, DROP_ROTATION);
        }

        //ビス数分繰り返す
        for (int i = 0; i < bisDropCount; i++)
        {
            //散らばる位置を取得する
            Vector3 scatterPos = new Vector3(Random.Range(-1.0f, 1.0f), 0, Random.Range(-1.0f, 1.0f));
            //ビスを生成する
            Instantiate(bisObject, dropPos + scatterPos, DROP_ROTATION);
        }
    }

    /// <summary>
    /// 攻撃処理用コルーチン停止処理
    /// </summary>
    private void StopAttackCoroutine()
    {
        //コルーチンが作動していたら
        if (attackCoroutine != null)
        {
            //コルーチンを停止する
            StopCoroutine(attackCoroutine);
            //コルーチンを設定しない
            attackCoroutine = null;
            //攻撃アニメーションを停止する
            enemyAnimation.SetAttack(false);
        }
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
            //被ダメージ時の色を取得する
            Color damageColor = (enemyType == EnemyType.Slime) ? Color.black : Color.red;

            //すべてのマテリアルを取得する
            foreach (Material material in enemyMaterialList)
            {
                //被ダメージ時の色を設定する
                material.color = damageColor;
            }

            //暫く待機する
            yield return new WaitForSeconds(BLINK_TIME);

            //すべてのマテリアルを取得する
            foreach (Material material in enemyMaterialList)
            {
                //元の色を設定する
                material.color = defaultColor;
            }
        }
    }

    /// <summary>
    /// 攻撃処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator AttackProcess()
    {
        //攻撃アニメーションを開始する
        enemyAnimation.SetAttack(true);
        //攻撃フラグをtrueにする
        attackFlag = true;
        //暫く待機する
        yield return new WaitForSeconds(ENEMY_ATTACK_COOL_DOWN_TIME);
        //攻撃フラグをfalseにする
        attackFlag = false;
        //敵の種類に応じたクールダウン時間を設定する
        float coolDownTime = GetCoolDownTimeByEnemyType(enemyType);
        //暫く待機する
        yield return new WaitForSeconds(coolDownTime);
        //コルーチンを設定しない
        attackCoroutine = null;
    }

    /// <summary>
    /// 被ダメージ処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator DamageProcess()
    {
        //被ダメージフラグをtrueにする
        damageFlag = true;
        //攻撃SEを再生する
        SEManager.Instance.PlaySE(0);
        //ヒットエフェクトを生成する
        hitEffectObject = Instantiate(hitEffect, this.transform.position, Quaternion.identity);
        //生成済みエフェクトリストに追加する
        GameManager.Instance.unUseEffectList.Add(hitEffectObject);
        //ダメージアニメーションを開始する
        enemyAnimation.SetDamage();
        //被ダメージ時点滅処理用コルーチンを作動する
        StartCoroutine(BlinkDamageColor());
        //被ダメージ時のHP処理をする
        hpManager.DamageExpendHP(currentStatus.attackPower);
        //攻撃時の充電減少処理をする
        BatteryManager.Instance.AttackExpendBattery(currentStatus.attackExpendBattery);
        //暫く待機する
        yield return new WaitForSeconds(ENEMY_DAMAGE_COOL_DOWN_TIME);
        //被ダメージフラグをfalseにする
        damageFlag = false;
    }

    /// <summary>
    /// 死亡後処理用コルーチン
    /// </summary>
    /// <returns></returns>
    private IEnumerator AfterDieProcess()
    {
        //敵死亡フラグをtrueにする
        dieFlag = true;
        //暫く待機する
        yield return new WaitForSeconds(DIE_COOL_DOWN_TIME);

        //敵の種類がボスミイラだったら
        if (enemyType == EnemyType.BossMummy)
        {
            //ボス戦後処理用コルーチンを作動する
            StartCoroutine(GameManager.Instance.BossBattleAfterProcess(bossMummyStartPos));
            //暫く待機する
            yield return new WaitForSeconds(DIE_COOL_DOWN_TIME);
            //BGMリセット処理をする
            BGMManager.Instance.ResetBGM();
        }

        //インスタンスがある且つ、現在のタスクが「敵を倒す」だったら
        if (TutorialManager.Instance != null
            && TutorialManager.Instance.currentTaskType == TutorialTaskType.KillEnemy)
        {
            //テキスト更新処理をする
            TutorialManager.Instance.UpdateNavigatorText();
        }

        //被ダメージフラグをfalseにする
        damageFlag = false;
        //敵死亡フラグをfalseにする
        dieFlag = false;
        //プレイヤー敵接近フラグをfalseにする
        GameManager.Instance.approachFlag = false;
        //倒した敵の数を加算する
        GameManager.Instance.killEnemyCount++;
        //消失SEを再生する
        SEManager.Instance.PlaySE(14);
        //煙エフェクトを生成する
        smokeEffectObject = Instantiate(smokeEffect, this.transform.position, Quaternion.identity);
        //煙エフェクトのスケールを取得して設定する
        smokeEffectObject.transform.localScale = GetSmokeEffectScaleByEnemyType(enemyType);
        //生成済みエフェクトリストに追加する
        GameManager.Instance.unUseEffectList.Add(smokeEffectObject);
        //アイテムドロップ処理をする
        DropRandomItem();
        //削除する
        Destroy(this.gameObject);
    }
}
