using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static GameConst;

/// <summary>
/// カーソル制御クラス
/// </summary>
public class CursorController : MonoBehaviour
{
    public Button[] buttonArray;        //ボタン
    public string[] nextSceneNameArray; //次のシーン名

    private int currentIndex; //現在のインデックス

    //ボタン有効時の色
    private readonly Color BUTTON_ON_COLOR = Color.yellow;
    //ボタン無効時の色
    private readonly Color BUTTON_OFF_COLOR = Color.white;

    private void Start()
    {
        //初期化する
        currentIndex = 0;
        //コース選択ボタン設定処理をする
        SetCourseSelectButton();
        //カーソル位置更新処理をする
        UpdateCursorPosition();
    }

    private void Update()
    {
        if (GameManager.Instance.buttonPushFlag) return;

        //Wキーが押されたら
        if (Input.GetKeyDown(KeyCode.W))
        {
            //カーソル移動SEを再生する
            SEManager.Instance.PlaySE(10);
            //インデックスを減算してカーソルを上に移動させる
            currentIndex = (currentIndex - 1 + buttonArray.Length) % buttonArray.Length;
            //カーソル位置更新処理をする
            UpdateCursorPosition();
        }
        //Sキーが押されたら
        if (Input.GetKeyDown(KeyCode.S))
        {
            //カーソル移動SEを再生する
            SEManager.Instance.PlaySE(10);
            //インデックスを加算してカーソルを下に移動させる
            currentIndex = (currentIndex + 1) % buttonArray.Length;
            //カーソル位置更新処理をする
            UpdateCursorPosition();
        }
        //Enterキーが押されたら
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (TrainingManager.Instance != null 
                && !TrainingManager.Instance.InTrainingFlag 
                && !buttonArray[currentIndex].interactable) return;

            //押下フラグをtrueにする
            GameManager.Instance.buttonPushFlag = true;
            //ボタンを押す
            buttonArray[currentIndex].onClick.Invoke();
            //ボタン押下SEを再生する
            SEManager.Instance.PlaySE(1);
            //ボタン色更新処理をする
            HighLightButton(buttonArray[currentIndex]);

            //インスタンスがある且つ、強化中フラグがtrueだったら
            if (TrainingManager.Instance != null && TrainingManager.Instance.InTrainingFlag)
            {
                //強化準備処理をする
                TrainingManager.Instance.StandbyTraining(currentIndex);
                return;
            }

            //インスタンスがあったら
            if (CourseSelectUIManager.Instance != null)
            {
                //現在のコース番号を記録する
                GameManager.Instance.currentCourseIndex = currentIndex;
                //現在のビス数を記録する
                GameManager.Instance.previousBisCount = GameManager.Instance.currentBisCount;
            }

            //次のシーンの名前を取得する
            string nextSceneName = nextSceneNameArray[currentIndex];
            //シーン遷移開始処理をする
            GameManager.StartSceneTransition(nextSceneName);
        }
    }

    /// <summary>
    /// コース選択ボタン設定処理
    /// </summary>
    private void SetCourseSelectButton()
    {
        //インスタンスがある且つ、強化中フラグがfalseだったら
        if(TrainingManager.Instance != null 
            && CourseSelectUIManager.Instance != null
            && !TrainingManager.Instance.InTrainingFlag)
        {
            //ボタンの数分繰り返す
            for (int i = 0; i < buttonArray.Length; i++)
            {
                //開放済みのコース数分ボタンを有効にする
                buttonArray[i].interactable = i < GameManager.Instance.unlockCourseCount;
            }
        }
    }

    /// <summary>
    /// カーソル位置更新処理
    /// </summary>
    private void UpdateCursorPosition()
    {
        //参照する
        RectTransform button = buttonArray[currentIndex].GetComponent<RectTransform>();
        //ボタンの位置を取得する
        Vector3 buttonPos = button.position;
        //位置を調整する
        buttonPos.x -= CURSOR_POSITION;
        //位置を更新する
        this.transform.position = buttonPos;

        //インスタンスがある且つ、強化中フラグがfalseだったら
        if (CourseSelectUIManager.Instance != null
            && !TrainingManager.Instance.InTrainingFlag)
        {
            //コース特徴説明画面切替処理をする
            CourseSelectUIManager.Instance.ToggleCourseFeatureScreen(currentIndex);
        }

        //インスタンスがある且つ、強化中フラグがtrueだったら
        if (TrainingUIManager.Instance != null
            && TrainingManager.Instance.InTrainingFlag)
        {
            //ロボット強化詳細画面切替処理をする
            TrainingUIManager.Instance.ToggleDetailTrainingScreenUI(currentIndex);
        }
    }

    /// <summary>
    /// ボタン色更新処理
    /// </summary>
    /// <param name="button"></param>
    private void HighLightButton(Button currentButton)
    {
        //参照する
        Image buttonImage = currentButton.GetComponent<Image>();
        //色を更新する
        buttonImage.color = BUTTON_ON_COLOR;
        //ボタン色元に戻す用コルーチンを作動する
        StartCoroutine(DefaultButton(currentButton));
    }

    /// <summary>
    /// ボタン色元に戻す用コルーチン
    /// </summary>
    /// <param name="currentButton"></param>
    /// <returns></returns>
    private IEnumerator DefaultButton(Button currentButton)
    {
        //暫く待機する
        yield return new WaitForSecondsRealtime(DEFAULT_BUTTON_WAIT_TIME);
        //押下フラグをfalseにする
        GameManager.Instance.buttonPushFlag = false;
        //参照する
        Image buttonImage = currentButton.GetComponent<Image>();
        //色を元に戻す
        buttonImage.color = BUTTON_OFF_COLOR;
    }
}
