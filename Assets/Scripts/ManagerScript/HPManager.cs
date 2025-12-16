using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static GameConst;

/// <summary>
/// HP制御クラス
/// </summary>
public class HPManager : MonoBehaviour
{
    public TextMeshProUGUI HPText; //HPの残量表示用テキスト
    public Slider HPGauge;         //HPの残量表示用スライダー
    public GameObject HPUI;        //HPのUI

    private PlayerController playerController; //PlayerController参照用
    private EnemyController enemyController;   //EnemyController参照用
    private Image HPImage;                     //Image参照用
    private int maxHP;                         //最大HP
    private int currentHP;                     //HPの残量

    private void Start()
    {
        //参照する
        playerController = this.GetComponent<PlayerController>();
        enemyController = this.GetComponent<EnemyController>();
        HPImage = HPGauge.fillRect.GetComponent<Image>();
        //初期化する
        HPImage.color = Color.green;
        InitializeHP(maxHP);
    }

    /// <summary>
    /// HP初期化処理
    /// </summary>
    /// <param name="HP"></param>
    public void InitializeHP(int HP)
    {
        //最大HPに設定する
        maxHP = HP;
        //現在のHPに設定する
        currentHP = maxHP;
        //HPUI更新処理をする
        UpdateHPUI();
    }

    /// <summary>
    /// 被ダメージ時HP処理
    /// </summary>
    /// <param name="damage"></param>
    public void DamageExpendHP(int damage)
    {
        //HPを減らす
        currentHP = Mathf.Max(currentHP - damage, HP_MIN);
        //HPUI更新処理をする
        UpdateHPUI();

        //HPが最小値まで減ったら
        if (currentHP <= HP_MIN)
        {
            //HPが無くなる時の処理をする
            LostHPProcess();
        }
    }

    /// <summary>
    /// 回復時HP処理
    /// </summary>
    public void RecoveryExpendHP()
    {
        //HPを増やす
        currentHP = Mathf.Min(currentHP + RECOVERY_HP_AMOUNT, maxHP);
        //HPUI更新処理をする
        UpdateHPUI();
    }

    /// <summary>
    /// HPUI更新処理
    /// </summary>
    private void UpdateHPUI()
    {
        //テキストにHPの残量を表示させる
        HPText.text = currentHP.ToString();
        //スライダーにHPの残量を反映させる
        HPGauge.value = currentHP;

        //参照できたら
        if (HPImage != null)
        {
            //HPの色を変更する
            HPImage.color = currentHP < HP_VERGE ? Color.red : Color.green;
        }
    }

    /// <summary>
    /// HPが無くなる時の処理
    /// </summary>
    private void LostHPProcess()
    {
        //シーン名記録処理をする
        GameManager.GetPreviousSceneName(SceneManager.GetActiveScene().name);

        //自身がプレイヤーだったら
        if (playerController != null)
        {
            //死亡時処理をする
            playerController.DieProcess();
        }
        //自身が敵だったら
        else if (enemyController != null)
        {
            //死亡時処理をする
            enemyController.DieProcess();
        }
    }
}
