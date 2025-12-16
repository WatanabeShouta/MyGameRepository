/// <summary>
/// 定数定義クラス
/// </summary>
public static class GameConst
{
    public const int BATTERY_MAX = 100;                        //充電の最大値
    public const int BATTERY_MIN = 0;                          //充電の最小値
    public const int BATTERY_VERGE = 20;                       //充電の無くなる間際の値
    public const int BATTERY_MINIMUM = 5;                      //最小限の充電量
    public const int PLAYER_HP_MAX = 100;                      //プレイヤーのHPの最大値
    public const int HP_MIN = 0;                               //HPの最小値
    public const int HP_VERGE = 20;                            //HPの無くなる間際の値
    public const int RECOVERY_HP_AMOUNT = 50;                  //HPの回復量
    public const int BIS_MAX = 300;                            //ビスの最大獲得数
    public const int BIS_MINIMUM = 5;                          //最小限のビス数
    public const int BLINK_COUNT = 2;                          //点滅回数
    public const int JUMP_POWER_TRAINING_USE_BIS_COUNT = 5;    //ジャンプ力強化時使用ビス数
    public const int MOVE_SPEED_TRAINING_USE_BIS_COUNT = 10;   //移動速度強化時使用ビス数
    public const int ATTACK_POWER_TRAINING_USE_BIS_COUNT = 20; //攻撃力強化時使用ビス数
    public const int BATTERY_TRAINING_USE_BIS_COUNT = 30;      //充電強化時使用ビス数
    public const int LEVEL_MAX = 5;                            //最大レベル
    public const int COURSE_MAX = 4;                           //最大コース数
    public const int TIME_VERGE = 10;                          //制限時間が経過する間際の値
    public const int INITIAL_ATTACK_POWER = 10;                //攻撃力の初期値
    public const int INITIAL_ATTACK_EXPEND_BATTERY = 5;        //攻撃時充電消費量の初期値
    public const int ATTACK_POWER_AMOUNT = 5;                  //攻撃力の変化量
    public const int ATTACK_EXPEND_BATTERY_AMOUNT = 1;         //攻撃時充電消費量の変化量
    public const int FIRE_FLOWER_CREATE_COUNT = 100;           //花火エフェクト生成数
    public const int BEST_TOTAL_SCORE = 240;                   //合計得点（最良）
    public const int GREAT_TOTAL_SCORE = 200;                  //合計得点（良）
    public const int GOOD_TOTAL_SCORE = 160;                   //合計得点（普通）
    public const int BAD_TOTAL_SCORE = 120;                    //合計得点（悪）

    public const float MOVE_RESTRAINT_RATE = 0.75f;          //移動抑制倍率
    public const float POSSIBLE_ATTACK_DISTANCE = 2.75f;     //攻撃可能距離
    public const float PLAYER_ATTACK_COOL_DOWN_TIME = 1.75f; //プレイヤー攻撃時のクールダウンに掛かる時間
    public const float ENEMY_ATTACK_COOL_DOWN_TIME = 1.0f;   //敵攻撃時のクールダウンに掛かる時間
    public const float BATTERY_DOWN_INTERVAL = 1.0f;         //充電の減少間隔
    public const float CREATE_ON_GROUND_POSITION = 4.0f;     //地面の上に生成する位置
    public const float COUNT_DOWN_INTERVAL = 1.0f;           //カウントダウンの間隔
    public const float SCENE_TRANSITION_WAIT_TIME = 1.0f;    //シーン遷移待機時間
    public const float DETECTION_PLAYER_DISTANCE = 8.75f;    //敵のプレイヤー検知距離
    public const float FOLLOW_STOP_DISTANCE = 2.75f;         //敵の追従停止距離
    public const float PLAYER_DAMAGE_COOL_DOWN_TIME = 0.5f;  //プレイヤー被ダメージ時のクールダウンに掛かる時間
    public const float ENEMY_DAMAGE_COOL_DOWN_TIME = 1.75f;  //敵被ダメージ時のクールダウンに掛かる時間
    public const float DIE_COOL_DOWN_TIME = 1.5f;            //死亡時のクールダウンに掛かる時間
    public const float LIFE_DROP_PROBABILITY = 0.25f;        //ライフドロップ確率
    public const float HIDDEN_QUEUE_UI_WAIT_TIME = 1.5f;     //キュー用UI非表示待機時間
    public const float HIDDEN_UI_WAIT_TIME = 3.0f;           //UI非表示待機時間
    public const float TRAINING_TIME = 2.0f;                 //ロボット強化時間
    public const float DEFAULT_BUTTON_WAIT_TIME = 2.0f;      //ボタン色戻し待機時間
    public const float BLINK_TIME = 0.1f;                    //点滅時間
    public const float BLINK_UI_WAIT_TIME = 1.6f;            //UI点滅待機時間
    public const float GAME_CLEAR_WAIT_TIME = 1.5f;          //ゲームクリア時待機時間
    public const float CHECK_GROUND_RAY_DISTANCE = 1.5f;     //地面検知用レイの検知距離
    public const float TEXT_UPDATE_TIME = 20.0f;             //テキスト更新時間
    public const float TEXT_UPDATE_WAIT_TIME = 3.0f;         //テキスト更新待機時間
    public const float INITIAL_MOVE_SPEED = 4.0f;            //移動速度の初期値
    public const float INITIAL_JUMP_POWER = 8.0f;            //ジャンプ力の初期値
    public const float INITIAL_BATTERY_UP_INTERVAL = 0.25f;  //充電増加間隔の初期値
    public const float MOVE_SPEED_AMOUNT = 0.5f;             //移動速度の変化量
    public const float JUMP_POWER_AMOUNT = 0.5f;             //ジャンプ力の変化量
    public const float BATTERY_UP_INTERVAL_AMOUNT = 0.05f;   //充電増加間隔の変化量
    public const float FALL_WAIT_TIME = 0.1f;                //落下後待機時間
    public const float FIRE_FLOWER_CREATE_INTERVAL = 2.5f;   //花火エフェクト生成間隔
    public const float CURSOR_POSITION = 250.0f;             //カーソル位置
    public const float REMOVE_EFFECT_WAIT_TIME = 1.0f;       //エフェクト削除待機時間

    public const string TIMER_TEXT = "{0}:{1:00}";                           //タイマー表示用文字列
    public const string LEVEL_UP_TEXT = "Lv {0}　→　<size=150%>{1}</size>"; //レベルアップ時表示用文字列
    public const string RANK_S_TEXT = "S";                                   //ランクS文字列
    public const string RANK_A_TEXT = "A";                                   //ランクA文字列
    public const string RANK_B_TEXT = "B";                                   //ランクB文字列
    public const string RANK_C_TEXT = "C";                                   //ランクC文字列
    public const string RANK_D_TEXT = "D";                                   //ランクD文字列
    public const string NONE_RANK_TEXT = "-";                                //ランク無し文字列
    public const string RANK_REWARD_TEXT = "ランク {0} → ビス + {1}";       //ランク報酬表示用文字列
    public const string CLEAR_TIME_TEXT = "{0:00} : {1:00}";                 //クリアタイム表示用文字列
    public const string REMAIN_BATTERY_TEXT = "{0} ％";                      //充電の残量表示用文字列
    public const string KILL_ENEMY_COUNT_TEXT = "{0} 体";                    //倒した敵の数表示用文字列
    public const string RANK_TEXT = "{0}";                                   //ランク表示用文字列
    public const string TITLE = "TitleScene";                                //タイトル画面のシーン名文字列
    public const string TUTORIAL = "TutorialScene";                          //チュートリアル画面のシーン名文字列
    public const string SELECT = "CourseSelectScene";                        //コース選択画面のシーン名文字列
    public const string COURSE1 = "GameScene_Course1";                       //コース1のゲーム画面のシーン名文字列
    public const string COURSE2 = "GameScene_Course2";                       //コース2のゲーム画面のシーン名文字列
    public const string COURSE3 = "GameScene_Course3";                       //コース3のゲーム画面のシーン名文字列
    public const string COURSE4 = "GameScene_Course4";                       //コース4のゲーム画面のシーン名文字列
    public const string GAMEOVER = "GameOverScene";                          //ゲームオーバー画面のシーン名文字列
    public const string GAMECLEAR = "GameClearScene";                        //ゲームクリア画面のシーン名文字列
    public const string END = "EndGame";                                     //ゲーム終了用文字列
    public const string RETRY = "RetryGame";                                 //リトライ用文字列
}
