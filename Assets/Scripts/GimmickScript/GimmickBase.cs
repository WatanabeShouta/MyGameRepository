using UnityEngine;

/// <summary>
/// ギミック基底クラス
/// </summary>
public abstract class GimmickBase : ScriptableObject
{
    public abstract void Action(GameObject target);

    public virtual void ResetGimmick(GameObject target)
    {

    }
}
