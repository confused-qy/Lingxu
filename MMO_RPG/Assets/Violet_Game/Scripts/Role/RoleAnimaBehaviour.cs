using UnityEngine;
using System;
public class RoleAnimaBehaviour : MonoBehaviour
{
    private RoleCtrlBase _roleCtrl;
    [SerializeField] private Transform _effectPos;

    private void DoAttackConfig(AtkConfigEntity entity, string effectTag)
    {
        if (entity._effect != null && entity._effect._fx != null)
        {
            switch (effectTag)
            {
                case "skill03_2":
                    {
                        // 落地特效使用世界坐标，不随角色或 EffectPos 移动。
                        Vector3 position = _roleCtrl.transform.position + _roleCtrl.transform.forward * 6f;
                        Quaternion rotation = Quaternion.Euler(0f, _roleCtrl.transform.eulerAngles.y, 0f)
                            * Quaternion.Euler(-90f, 0f, 0f);
                        Instantiate(entity._effect._fx, position, rotation);
                        return;
                    }
                case "skill04_2":
                    {
                        Vector3 position = _roleCtrl.transform.position + _roleCtrl.transform.forward * 10f;
                        Instantiate(entity._effect._fx, position, entity._effect._fx.transform.rotation);
                        return;
                    }
                default:
                    break;

            }
            
            if (_roleCtrl._targetRole != null)
            {
                _roleCtrl._targetRole.ChangeState(RoleState.Hit);
                _roleCtrl.HitFx(_roleCtrl._targetRole.transform);
            }

            ParticleSystem fx = Instantiate(entity._effect._fx);
            if (fx != null)
            {
                if (!string.IsNullOrEmpty(entity._effect._parentName))
                {
                    Transform parent = _roleCtrl.transform.Find(entity._effect._parentName);
                    if (parent != null)
                    {
                        fx.transform.SetParent(parent);
                    }
                }
                fx.transform.localPosition = entity._effect._pos;
                fx.transform.localEulerAngles = entity._effect._eulerAngle;
                fx.transform.localScale = Vector3.one;
            }
        }
    }

    private void Awake()
    {
        _roleCtrl = GetComponentInParent<RoleCtrlBase>();
    }

    private void AnimaEnd()
    {
        _roleCtrl.ChangeState(RoleState.Idle);
    }

    private void PlayEffect(AnimationEvent animaEvent)
    {
        RoleAtkConfig config = animaEvent.objectReferenceParameter as RoleAtkConfig;

        int index = animaEvent.intParameter;

        if (config != null)
        {
            AtkConfigEntity entity = config.atkConfigEntities[index];
            DoAttackConfig(entity, animaEvent.stringParameter);
        }
    }
}
