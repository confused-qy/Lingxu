using UnityEngine;

public class RoleFSMStateBase
{
    protected RoleCtrlBase _roleCtrl;
    protected Animator _animator;
    public RoleFSMStateBase(RoleCtrlBase roleCtrl, Animator animator)
    {
        this._roleCtrl = roleCtrl;
        this._animator = animator;
    }

    // 进入状态
    public virtual void OnEnter()
    {

    }
    
    // 退出状态
    public virtual void OnExit()
    {
        
    }
}
