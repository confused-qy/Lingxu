using UnityEngine;
using UniRx;
using System;

public class JumpState : RoleFSMStateBase
{
    private IDisposable _obs;
    public JumpState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {
    }

    public override void OnEnter()
    {
        _animator.SetInteger(_roleCtrl._actionId, 21);

        _obs = Observable.EveryUpdate().Subscribe(_ =>
        {
            if (_animator.GetCurrentAnimatorStateInfo(0).IsTag("Jump_Loop")
                && _roleCtrl.IsFalling && _roleCtrl.CheckSphereGround())
            {
                _animator.SetInteger(_roleCtrl._actionId, 23);
                _obs.Dispose(); // 取消订阅，避免重复触发
            }
        });
    }

    public override void OnExit()
    {
        if (_obs != null)
        {
            _obs.Dispose();
        }

    }
}
