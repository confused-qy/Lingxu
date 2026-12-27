using System;
using UnityEngine;
using UniRx;
using UnityEngine.InputSystem;

public class MainRoleCtrl : RoleCtrlBase
{
    private PlayerInputCtrl _inputCtrl;
    private float moveSpeed = 10f;
    private float rotationSpeed = 1000f;
    private GhostEffect _ghostEffect;

    protected override void OnAwake()
    {
        Global.Instance.MRCtrl = this; // 将主角控制器保存到全局实例中
        CameraMgr.Instance.InitCamera(this);
        _inputCtrl = GetComponent<PlayerInputCtrl>();
        _ghostEffect = GetComponent<GhostEffect>();
        UIRoot.Instance.RegistMainUIKeyEvent();
        _inputCtrl.ShiftKeyIsPressed += OnShiftKeyChanged;
        _inputCtrl.Jumping += OnJumping;
        _inputCtrl.SkillKeyEvent += SkillKey;
    }

    private void OnShiftKeyChanged(bool isPressed)
    {
        // 处理Shift按键状态变化，如果按下，角色快速跑
        if (isPressed)
        {
            moveSpeed = 18f; // 快速跑
        }
        else
        {
            moveSpeed = 10f; // 正常跑
        }
    }

    private void OnJumping()
    {
        if ((_roleState == RoleState.Idle || _roleState == RoleState.Run || _roleState == RoleState.FastRun)
            && CheckSphereGround())
        {
            // 起跳动作
            Observable.Timer(TimeSpan.FromMilliseconds(260)).Subscribe(_ =>
            {
                if (_roleState == RoleState.Jump && CheckSphereGround())
                {
                    _verticalSpeed = 9f;
                }
            }).AddTo(this);

            ChangeState(RoleState.Jump);
        }
    }

    private void SkillKey(string key)
    {
        AttackState attackState = _fsm.GetRoleFSMState(RoleState.Attack) as AttackState;
        switch (key)
        {
            case "F":
                ChangeState(RoleState.Slider);
                break;
            case "Q":
                attackState._atkType = 1;
                ChangeState(RoleState.Attack);
                break;
            case "E":
                attackState._atkType = 2;
                attackState._atkIndex = 34;
                ChangeState(RoleState.Attack);
                break;
            case "R":
                attackState._atkType = 2;
                attackState._atkIndex = 35;
                ChangeState(RoleState.Attack);
                break;
            case "1":
                attackState._atkType = 2;
                attackState._atkIndex = 36;
                ChangeState(RoleState.Attack);
                break;
            case "2":
                attackState._atkType = 2;
                attackState._atkIndex = 37;
                ChangeState(RoleState.Attack);
                break;
        }
    }
    
    override protected void OnUpdate()
    {
        if (_roleState == RoleState.Slider)
        {
            _ghostEffect.CreateGhostEffectObject(Color.white, 0.2f, 0.2f, 0.2f, 0.2f);
        }
        PlayerMovement();
    }

    private void PlayerMovement()
    {
        if (_roleState == RoleState.Attack)
        {
            return;
        }
        if (_inputCtrl.Movement != Vector2.zero)
        {
            Vector3 target = new Vector3(_inputCtrl.Movement.x, 0, _inputCtrl.Movement.y);
            // 计算移动目标位置
            target = target * Time.deltaTime * moveSpeed;
            if (_roleState != RoleState.Jump && _roleState != RoleState.Slider)
            {
                if (moveSpeed == 10f)
                {
                    ChangeState(RoleState.Run);
                }
                else if (moveSpeed == 18f)
                {
                    ChangeState(RoleState.FastRun);
                }
            }
            // 从本地空间转换为世界空间
            target = Camera.main.transform.TransformDirection(target);
            target.y = 0; // 保持y轴不变，避免角色上下移动

            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(target), rotationSpeed * Time.deltaTime);

            // 角色移动
            _characterController.Move(target);
        }
        else
        {   
            if (_roleState == RoleState.Run || _roleState == RoleState.FastRun)
            {
                ChangeState(RoleState.Idle);
            }
        }
    }

}
