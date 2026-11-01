using System.Collections.Generic;
using UnityEngine;

public class RoleFSM
{
    RoleCtrlBase _rolectrl;

    // 存储角色所有状态统一管理
    private Dictionary<RoleState, RoleFSMStateBase> _stateDict;

    public RoleFSM(RoleCtrlBase roleCtrl, Animator animator)
    {
        _rolectrl = roleCtrl;
        _stateDict = new Dictionary<RoleState, RoleFSMStateBase>();
        _stateDict[RoleState.Idle] = new IdleState(roleCtrl, animator);
        _stateDict[RoleState.Run] = new RunState(roleCtrl, animator);
        _stateDict[RoleState.FastRun] = new FastRunState(roleCtrl, animator);
        _stateDict[RoleState.Attack] = new AttackState(roleCtrl, animator);
        _stateDict[RoleState.Jump] = new JumpState(roleCtrl, animator);
        _stateDict[RoleState.Slider] = new SliderState(roleCtrl, animator);
        _stateDict[RoleState.Hit] = new HitState(roleCtrl, animator);
    }

    public RoleFSMStateBase GetRoleFSMState(RoleState state)
    {
        if (_stateDict.ContainsKey(state))
        {
            return _stateDict[state];
        }
        return null;
    }

    // 改变角色状态
    public void ChangeState(RoleState newState)
    {
        if (!_stateDict.ContainsKey(newState))
        {
            return;
        }

        if (_rolectrl._roleState == newState && newState != RoleState.Attack)
        {
            return;
        }

        // 退出当前状态
        _stateDict[_rolectrl._roleState].OnExit();

        // 进入新状态
        _rolectrl._roleState = newState;
        _stateDict[newState].OnEnter();

    }
}
