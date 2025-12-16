using System.Collections.Generic;
using UnityEngine;
using static GameConst;

/// <summary>
/// リザルト管理クラス
/// </summary>
public class ResultManager : MonoBehaviour
{
    public static ResultManager Instance { get; private set; } //インスタンス

    private string rank; //ランク表示用文字列

    //ランク記録用辞書
    private Dictionary<int, string> rankDictionary = new Dictionary<int, string>();

    private void Awake()
    {
        //インスタンスがなかったら
        if (Instance == null)
        {
            //自身をインスタンスに設定する
            Instance = this;
            //削除しない
            DontDestroyOnLoad(this.gameObject);
        }
        //インスタンスがあったら
        else
        {
            //削除する
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// ランク取得処理
    /// </summary>
    /// <returns></returns>
    public string GetRank(int index)
    {
        //インデックスと一致する値がランク記録用辞書にあったら
        if (rankDictionary.TryGetValue(index, out string rank))
        {
            //ランクを返す
            return rank;
        }

        //ランク無しを返す
        return NONE_RANK_TEXT;
    }

    /// <summary>
    /// ランク設定処理
    /// </summary>
    /// <param name="index"></param>
    /// <param name="clearTime"></param>
    /// <param name="remainBattery"></param>
    /// <param name="killEnemyCount"></param>
    public void SetRank(int index, float clearTime, int remainBattery, int killEnemyCount)
    {
        int totalScore = 0; //合計得点

        //クリアタイムの得点設定処理をする
        totalScore += SetClearTimeScore(clearTime);
        //充電の残量の得点設定処理をする
        totalScore += SetRemainBatteryScore(remainBattery);
        //倒した敵の数の得点設定処理をする
        totalScore += SetKillEnemyCountScore(killEnemyCount);

        //合計得点が240点以上だったら、「S」のテキストを設定する
        if (totalScore >= BEST_TOTAL_SCORE) rank = RANK_S_TEXT;
        //合計得点が200点以上だったら、「A」のテキストを設定する
        else if (totalScore >= GREAT_TOTAL_SCORE) rank = RANK_A_TEXT;
        //合計得点が160点以上だったら、「B」のテキストを設定する
        else if (totalScore >= GOOD_TOTAL_SCORE) rank = RANK_B_TEXT;
        //合計得点が120点以上だったら、「C」のテキストを設定する
        else if (totalScore >= BAD_TOTAL_SCORE) rank = RANK_C_TEXT;
        //それ以外だったら、「D」のテキストを設定する
        else rank = RANK_D_TEXT;

        //ランクを記録する
        rankDictionary[index] = rank;
        //ランクテキスト表示処理をする
        UIManager.Instance.DisplayRankText(rank);
        //ランク報酬数を取得する
        int rankRewardCount = SetRankRewardCount(rank);
        //ランク報酬UI更新処理をする
        UIManager.Instance.UpdateRankRewardUI(rank, rankRewardCount);
        //ビス数を増やす
        GameManager.Instance.currentBisCount += rankRewardCount;
        //全獲得ビステキスト更新処理をする
        TrainingUIManager.Instance.UpdateGetAllBisCountText(GameManager.Instance.currentBisCount);
    }

    /// <summary>
    /// クリアタイムの得点設定処理
    /// </summary>
    /// <param name="clearTime"></param>
    private int SetClearTimeScore(float clearTime)
    {
        //現在のインデックスを取得する
        int currentIndex = CourseSelectUIManager.Instance.GetCurrentIndex();

        //インデックスが0だったら、コース1用の得点を加算する
        if (currentIndex == 0) return SetClearTimeScoreInCourse1(clearTime);
        //インデックスが1だったら、コース2用の得点を加算する
        else if (currentIndex == 1) return SetClearTimeScoreInCourse2(clearTime);
        //インデックスが2だったら、コース3用の得点を加算する
        else if (currentIndex == 2) return SetClearTimeScoreInCourse3(clearTime);
        //インデックスが3だったら、コース4用の得点を加算する
        else if (currentIndex == 3) return SetClearTimeScoreInCourse4(clearTime);
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// クリアタイムの得点設定処理（コース1）
    /// </summary>
    /// <param name="clearTime"></param>
    /// <returns></returns>
    private int SetClearTimeScoreInCourse1(float clearTime)
    {
        //1分以内にクリアしていたら、100点加算する
        if (clearTime <= 60.0f) return 100;
        //1分30秒以内にクリアしていたら、80点加算する
        else if (clearTime <= 90.0f) return 80;
        //2分以内にクリアしていたら、60点加算する
        else if (clearTime <= 120.0f) return 60;
        //2分30秒以内にクリアしていたら、40点加算する
        else if (clearTime <= 150.0f) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// クリアタイムの得点設定処理（コース2）
    /// </summary>
    /// <param name="clearTime"></param>
    /// <returns></returns>
    private int SetClearTimeScoreInCourse2(float clearTime)
    {
        //1分30秒以内にクリアしていたら、100点加算する
        if (clearTime <= 90.0f) return 100;
        //2分以内にクリアしていたら、80点加算する
        else if (clearTime <= 120.0f) return 80;
        //2分30秒以内にクリアしていたら、60点加算する
        else if (clearTime <= 150.0f) return 60;
        //3分30秒以内にクリアしていたら、40点加算する
        else if (clearTime <= 210.0f) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// クリアタイムの得点設定処理（コース3）
    /// </summary>
    /// <param name="clearTime"></param>
    /// <returns></returns>
    private int SetClearTimeScoreInCourse3(float clearTime)
    {
        //2分以内にクリアしていたら、100点加算する
        if (clearTime <= 120.0f) return 100;
        //2分30秒以内にクリアしていたら、80点加算する
        else if (clearTime <= 150.0f) return 80;
        //3分30秒以内にクリアしていたら、60点加算する
        else if (clearTime <= 210.0f) return 60;
        //4分30秒以内にクリアしていたら、40点加算する
        else if (clearTime <= 270.0f) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// クリアタイムの得点設定処理（コース4）
    /// </summary>
    /// <param name="clearTime"></param>
    /// <returns></returns>
    private int SetClearTimeScoreInCourse4(float clearTime)
    {
        //5分以内にクリアしていたら、100点加算する
        if (clearTime <= 300.0f) return 100;
        //5分30秒以内にクリアしていたら、80点加算する
        else if (clearTime <= 330.0f) return 80;
        //6分30秒以内にクリアしていたら、60点加算する
        else if (clearTime <= 390.0f) return 60;
        //7分30秒以内にクリアしていたら、40点加算する
        else if (clearTime <= 450.0f) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// 充電の残量の得点設定処理
    /// </summary>
    /// <param name="remainBattery"></param>
    private int SetRemainBatteryScore(int remainBattery)
    {
        //80%以上残っていたら、100点加算する
        if (remainBattery >= 80) return 100;
        //60%以上残っていたら、80点加算する
        else if (remainBattery >= 60) return 80;
        //40%以上残っていたら、60点加算する
        else if (remainBattery >= 40) return 60;
        //20%以上残っていたら、40点加算する
        else if (remainBattery >= 20) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// 倒した敵の数の得点設定処理
    /// </summary>
    /// <param name="killEnemyCount"></param>
    private int SetKillEnemyCountScore(int killEnemyCount)
    {
        //8体以上倒していたら、100点加算する
        if (killEnemyCount >= 8) return 100;
        //6体以上倒していたら、80点加算する
        else if (killEnemyCount >= 6) return 80;
        //4体以上倒していたら、60点加算する
        else if (killEnemyCount >= 4) return 60;
        //2体以上倒していたら、40点加算する
        else if (killEnemyCount >= 2) return 40;
        //それ以外だったら、20点加算する
        else return 20;
    }

    /// <summary>
    /// 報酬数設定処理
    /// </summary>
    /// <param name="rank"></param>
    /// <returns></returns>
    private int SetRankRewardCount(string rank)
    {
        switch (rank)
        {
            //Sランクの場合
            case RANK_S_TEXT:
                //報酬の数を50個に設定する
                return 50;

            //Aランクの場合
            case RANK_A_TEXT:
                //報酬の数を40個に設定する
                return 40;

            //Bランクの場合
            case RANK_B_TEXT:
                //報酬の数を30個に設定する
                return 30;

            //Cランクの場合
            case RANK_C_TEXT:
                //報酬の数を20個に設定する
                return 20;

            //Dランクの場合
            case RANK_D_TEXT:
                //報酬の数を10個に設定する
                return 10;

            //それ以外の場合
            default:
                //報酬を設定しない
                return 0;
        }
    }
}
