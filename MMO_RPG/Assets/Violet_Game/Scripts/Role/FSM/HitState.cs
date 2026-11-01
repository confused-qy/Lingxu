using UnityEngine;

public class HitState : RoleFSMStateBase
{
    public HitState(RoleCtrlBase roleCtrl, Animator animator) : base(roleCtrl, animator)
    {
    }

    override public void OnEnter()
    {
        _animator.SetInteger(_roleCtrl._actionId, 5); // 播放受击动画
    }

    override public void OnExit()
    {
        
    }
}
