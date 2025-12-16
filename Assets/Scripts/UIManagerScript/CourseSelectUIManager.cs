using TMPro;
using UnityEngine;

/// <summary>
/// コース選択画面UI制御クラス
/// </summary>
public class CourseSelectUIManager : MonoBehaviour
{
    public static CourseSelectUIManager Instance { get; private set; } //インスタンス

    public TextMeshProUGUI[] currentRankTextArray;  //現在のランク表示用テキスト
    public GameObject[] courseFeatureScreenUIArray; //コース特徴説明画面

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
        InitializeCourseFeatureScreen();
    }

    /// <summary>
    /// コース特徴説明画面初期化処理
    /// </summary>
    public void InitializeCourseFeatureScreen()
    {
        //コース特徴説明画面の数分繰り返す
        for (int i = 0; i < courseFeatureScreenUIArray.Length; i++)
        {
            //現在のインデックスと一致するコース特徴説明画面のみ表示する
            courseFeatureScreenUIArray[i].SetActive(i == currentIndex);
        }
    }

    /// <summary>
    /// 現在のインデックス取得処理
    /// </summary>
    /// <returns></returns>
    public int GetCurrentIndex()
    {
        return currentIndex;
    }

    /// <summary>
    /// コース特徴説明画面切替処理
    /// </summary>
    /// <param name="index"></param>
    public void ToggleCourseFeatureScreen(int index)
    {
        //現在のインデックスを取得する
        currentIndex = index;
        //コース特徴説明画面非表示処理をする
        HiddenCourseFeatureScreenUI();

        switch (index)
        {
            //インデックスが0の場合
            case 0:
                //現在のランクをテキストに表示する
                currentRankTextArray[index].text = ResultManager.Instance.GetRank(index);
                //コース1の特徴説明画面を表示する
                courseFeatureScreenUIArray[index].SetActive(true);
                break;

            //インデックスが1の場合
            case 1:
                //現在のランクをテキストに表示する
                currentRankTextArray[index].text = ResultManager.Instance.GetRank(index);
                //コース2の特徴説明画面を表示する
                courseFeatureScreenUIArray[index].SetActive(true);
                break;

            //インデックスが2の場合
            case 2:
                //現在のランクをテキストに表示する
                currentRankTextArray[index].text = ResultManager.Instance.GetRank(index);
                //コース3の特徴説明画面を表示する
                courseFeatureScreenUIArray[index].SetActive(true);
                break;

            //インデックスが3の場合
            case 3:
                //現在のランクをテキストに表示する
                currentRankTextArray[index].text = ResultManager.Instance.GetRank(index);
                //コース4の特徴説明画面を表示する
                courseFeatureScreenUIArray[index].SetActive(true);
                break;

            //それ以外の場合
            default:
                break;
        }
    }

    /// <summary>
    /// コース特徴説明画面非表示処理
    /// </summary>
    private void HiddenCourseFeatureScreenUI()
    {
        //コース特徴説明画面の数分繰り返す
        for (int i = 0; i < courseFeatureScreenUIArray.Length; i++)
        {
            //コース特徴説明画面を非表示にする
            courseFeatureScreenUIArray[i].gameObject.SetActive(false);
        }
    }
}
