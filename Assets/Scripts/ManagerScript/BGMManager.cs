using UnityEngine;
using UnityEngine.SceneManagement;
using static GameConst;

/// <summary>
/// BGM制御クラス
/// </summary>
public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; } //インスタンス

    public AudioClip openingBGM;     //オープニングBGM
    public AudioClip gameBGM;        //ゲームBGM
    public AudioClip courseClearBGM; //コースクリアBGM
    public AudioClip bossBattleBGM;  //ボス戦BGM
    public AudioClip gameOverBGM;    //ゲームオーバーBGM
    public AudioClip gameClearBGM;   //ゲームクリアBGM

    private AudioSource audioSource; //AudioSource参照用
    private AudioClip currentBGM;    //現在のBGM

    private void Awake()
    {
        //インスタンスがなかったら
        if (Instance == null)
        {
            //自身をインスタンスに設定する
            Instance = this;
            //削除しない
            DontDestroyOnLoad(this.gameObject);
            //参照する
            audioSource = this.GetComponent<AudioSource>();
            //初期化する
            currentBGM = null;
        }
        //インスタンスがあったら
        else
        {
            //削除する
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// コースクリアBGM再生処理
    /// </summary>
    public void PlayCourseClearBGM()
    {
        //BGMを停止する
        audioSource.Stop();
        //コースクリアBGMを設定する
        currentBGM = courseClearBGM;
        //ループ再生を無効にする
        audioSource.loop = false;
        //BGMを更新する
        audioSource.clip = currentBGM;
        //BGMを再生する
        audioSource.Play();
    }

    /// <summary>
    /// ボス戦BGM再生処理
    /// </summary>
    public void PlayBossBattleBGM()
    {
        //BGMを停止する
        audioSource.Stop();
        //ボス戦BGMを設定する
        currentBGM = bossBattleBGM;
        //ループ再生を有効にする
        audioSource.loop = true;
        //BGMを更新する
        audioSource.clip = currentBGM;
        //BGMを再生する
        audioSource.Play();
    }

    /// <summary>
    /// BGMリセット処理
    /// </summary>
    public void ResetBGM()
    {
        //BGMを停止する
        audioSource.Stop();
        //BGM設定、再生処理をする
        PlayBGM(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        //イベントを登録する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        //イベントを解除する
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    /// <summary>
    /// シーン遷移完了時処理
    /// </summary>
    /// <param name="scene"></param>
    /// <param name="loadSceneMode"></param>
    private void OnSceneLoaded(Scene scene, LoadSceneMode loadSceneMode)
    {
        //BGM設定、再生処理をする
        PlayBGM(scene.name);
    }

    /// <summary>
    /// BGM設定、再生処理
    /// </summary>
    /// <param name="sceneName"></param>
    private void PlayBGM(string sceneName)
    {
        switch (sceneName)
        {
            //タイトル画面、コース選択画面の場合
            case TITLE:
            case SELECT:
                //オープニングBGMを設定する
                currentBGM = openingBGM;
                //ループ再生を有効にする
                audioSource.loop = true;
                break;

            //チュートリアル画面、ゲーム画面の場合
            case TUTORIAL:
            case COURSE1:
            case COURSE2:
            case COURSE3:
            case COURSE4:
                //ゲームBGMを設定する
                currentBGM = gameBGM;
                //ループ再生を有効にする
                audioSource.loop = true;
                break;

            //ゲームオーバー画面の場合
            case GAMEOVER:
                //ゲームオーバーBGMを設定する
                currentBGM = gameOverBGM;
                //ループ再生を無効にする
                audioSource.loop = false;
                break;

            //ゲームクリア画面の場合
            case GAMECLEAR:
                //ゲームクリアBGMを設定する
                currentBGM = gameClearBGM;
                //ループ再生を無効にする
                audioSource.loop = false;
                break;

            //それ以外の場合
            default:
                //BGMを設定しない
                currentBGM = null;
                break;
        }

        //BGMがある且つ、まだBGMが更新されていなかったら
        if (currentBGM != null && audioSource.clip != currentBGM)
        {
            //BGMを更新する
            audioSource.clip = currentBGM;
            //BGMを再生する
            audioSource.Play();
        }
    }
}
