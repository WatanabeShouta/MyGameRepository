using UnityEngine;

/// <summary>
/// タグ情報保持クラス
/// </summary>
[CreateAssetMenu(menuName = "TagData")]
public class TagData : ScriptableObject
{
    public string[] tagArray; //タグ名テキスト
}
