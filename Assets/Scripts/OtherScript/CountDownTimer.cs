using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using static GameConst;

/// <summary>
/// 制限時間制御クラス
/// </summary>
public class CountDownTimer : MonoBehaviour
{
    public TextMeshProUGUI timerText; //制限時間表示用テキスト
    public float countValue;          //制限時間（秒）

    private float timer;       //タイマー
    private float elapsedTime; //経過時間

    //強調テキスト色
    private readonly Color HIGHLIGHT_TEXT_COLOR = Color.red;

    private void Start()
    {
        //初期化する
        timer = 0;
        elapsedTime = 0;
    }

    private void Update()
    {
        if (GameManager.Instance.gameOverFlag || GameManager.Instance.gameClearFlag) return;

        //経過時間を加算する
        elapsedTime += Time.deltaTime;

        //制限時間が経過したら
        if (countValue <= 0)
        {
            //カウントを0のままにする
            countValue = 0;
            //GetCurrentSceneNameメソッドへ
            GameManager.GetPreviousSceneName(SceneManager.GetActiveScene().name);
            //GameOverProcessコルーチンへ
            StartCoroutine(GameManager.Instance.GameOverProcess());
        }
        //制限時間が経過する間際になったら
        else if (countValue <= TIME_VERGE)
        {
            //テキストの色を変更する
            timerText.color = HIGHLIGHT_TEXT_COLOR;
        }

        //時間を計測する
        timer += Time.deltaTime;

        //タイマーが経過した且つ、制限時間が0ではなかったら
        if (timer >= COUNT_DOWN_INTERVAL && countValue > 0)
        {
            //カウントを減らす
            countValue--;
            //タイマーをリセットする
            timer = 0;
        }

        //計算して整数に変換する
        int minutes = Mathf.FloorToInt(countValue / 60.0f);
        int seconds = Mathf.FloorToInt(countValue % 60.0f);
        //テキストに制限時間を表示させる
        timerText.text = string.Format(TIMER_TEXT, minutes, seconds);
    }

    /// <summary>
    /// 経過時間取得処理
    /// </summary>
    /// <returns></returns>
    public float GetElapsedTime()
    {
        return elapsedTime;
    }
}
