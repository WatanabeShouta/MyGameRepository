using UnityEngine;

/// <summary>
/// チュートリアル用テキスト情報保持クラス
/// </summary>
[CreateAssetMenu(menuName = "TutorialTextData")]
public class TutorialTextData : ScriptableObject
{
    [TextArea]
    public string[] navigatorTextArray; //誘導用テキスト
    [TextArea]
    public string[] detailTextArray; //詳細用テキスト
}
