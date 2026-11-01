using UnityEngine;
using UniRx;
using System;
public class AttackState : RoleFSMStateBase
{
    public int _atkIndex = 30;
    public int _atkType;
    private IDisposable _obs;
    public AttackState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {
    }

    public override void OnEnter()
    {
        _animator.SetFloat("Movement", 0);

        if (_atkType == 1)
        {
            _atkIndex++;
            if (_obs != null)
            {
                _obs.Dispose(); // 取消订阅上一个计时器，避免重复触发
            }
            _obs = Observable.Timer(TimeSpan.FromMilliseconds(1000)).Subscribe(_ =>
            {
                _atkIndex = 30;
            });

            if (_atkIndex >= 33)
            {
                _atkIndex = 30;
            }

        }

        if (_roleCtrl._targetRole != null)
        {
            Vector3 direction = _roleCtrl._targetRole.transform.position - _roleCtrl.transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                _roleCtrl.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }
        }

        _animator.SetInteger(_roleCtrl._actionId, _atkIndex);
    }

    public override void OnExit()
    {
        if (_obs != null)
        {
            _obs.Dispose();
        }
    }
}
