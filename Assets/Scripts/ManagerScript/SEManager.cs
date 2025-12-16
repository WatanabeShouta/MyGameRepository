using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// SE制御クラス
/// </summary>
public class SEManager : MonoBehaviour
{
    public static SEManager Instance { get; private set; } //インスタンス

    private AudioClip currentSE; //現在のSE

    //SEリスト
    public List<AudioClip> SEList = new List<AudioClip>();
    //オーディオソースリスト
    private List<AudioSource> audioSourceList = new List<AudioSource>();

    private void Awake()
    {
        //インスタンスがなかったら
        if (Instance == null)
        {
            //自身をインスタンスに設定する
            Instance = this;
            //削除しない
            DontDestroyOnLoad(this.gameObject);

            //SEの数分繰り返す
            for (int i = 0; i < SEList.Count; i++)
            {
                //参照する
                AudioSource audioSource = this.AddComponent<AudioSource>();
                //開始時の再生を無効にする
                audioSource.playOnAwake = false;
                //リストに追加する
                audioSourceList.Add(audioSource);
            }
        }
        //インスタンスがあったら
        else
        {
            //削除する
            Destroy(this.gameObject);
        }
    }

    /// <summary>
    /// SE設定、再生処理
    /// </summary>
    /// <param name="index"></param>
    public void PlaySE(int index)
    {
        if (index < 0 || index >= SEList.Count) return;

        //再生するSEを取得する
        currentSE = SEList[index];

        //すべての参照したコンポーネントを取得する
        foreach (var audioSource in audioSourceList)
        {
            //再生されていなかったら
            if (!audioSource.isPlaying)
            {
                //SEを更新する
                audioSource.clip = currentSE;
                //SEを再生する
                audioSource.Play();
                return;
            }
        }

        //重複再生を防ぐ
        audioSourceList[0].Stop();
        audioSourceList[0].clip = currentSE;
        audioSourceList[0].Play();
    }
}
