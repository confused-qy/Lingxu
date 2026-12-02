using UnityEngine;

/**
* GameObjectUtils.cs
* DESCRIPTION: GameObject工具类，封装了GameObject的一些常用操作
*/

public static class GameObjectUtils
{
    public static void Show(this GameObject go, bool isShow = true)
    {
        if (go != null)
        {
            go.SetActive(isShow);
        }
    }

    public static void Show(this Transform trans, bool isShow = true)
    {
        if (trans != null)
        {
            trans.gameObject.SetActive(isShow);
        }
    }

    /// <summary>
    /// 设置GameObject的父节点，并可选设置本地位置和旋转角度
    /// </summary>
    public static void SetParent(this GameObject go, Transform parent, Vector3 pos = default, Vector3 angle = default)
    {
        if (go == null || parent == null) return;
        go.transform.SetParent(parent);
        go.transform.localPosition = pos;
        go.transform.localEulerAngles = angle;
        go.transform.localScale = Vector3.one;
    }

    public static void LookAtTarget(this Transform trans, Transform target)
    {
        if (trans == null || target == null) return;
        Vector3 direction = (target.position - trans.position).normalized;
        direction.y = 0; // 保持水平旋转
        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            trans.rotation = rotation;
        }
    }
}
