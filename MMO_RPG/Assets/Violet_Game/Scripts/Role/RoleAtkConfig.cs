using UnityEngine;
using System;
using System.Collections.Generic;

[Serializable]
public class ShakeScreenInfo
{
    public float _duration; // 震屏持续时间
    public float _delay; // 震屏延迟时间
    public float _force; // 震屏幅度
}

[Serializable]
public class EffectInfo
{
    // 特效信息，包括特效对象、挂载父物体名称、位置和旋转角度，便于在角色攻击时生成对应的特效
    public ParticleSystem _fx;
    public string _parentName;
    public Vector3 _pos;
    public Vector3 _eulerAngle;
}

[Serializable]
public class AtkConfigEntity
{
    public EffectInfo _effect;
    public AudioClip[] _clips;
    public ShakeScreenInfo _shakeScreenInfo;
}

[CreateAssetMenu(fileName = "AtkConfig", menuName = "RoleAtkConfig")]

public class RoleAtkConfig : ScriptableObject
{
    public List<AtkConfigEntity> atkConfigEntities;
}
