using System;
using HighlightPlus;
using UniRx;
using UnityEngine;


public class RoleCtrlBase : MonoBehaviour
{
    protected Animator _animator;
    protected CharacterController _characterController;
    public RoleState _roleState; // 角色状态枚举，表示角色当前的动作状态
    public int _actionId = Animator.StringToHash("Action"); // 动作参数的哈希值，用于优化性能
    private float _rootMotionSpeed = 1f; // 根运动速度，用于控制角色的移动速度
    protected RoleFSM _fsm;
    public RoleCtrlBase _targetRole;
    public RoleType _roleType; // 角色类型枚举，表示角色的类型
    protected HighlightManager highlightManager;
    public Transform _lookAt;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();
        highlightManager = GetComponent<HighlightManager>();
        _fsm = new RoleFSM(this, _animator);
        OnAwake();
    }

    private void Start()
    {
        OnStart();
    }

    private void OnAnimatorMove()
    {
        if (_roleState == RoleState.Idle)
        {
            return;
        }

        // 使用Animator的位移来移动角色
        Vector3 deltaPosition = _animator.deltaPosition;
        deltaPosition.y = 0; // 忽略垂直位移

        _rootMotionSpeed = 1f; // 每帧重置，避免沿用上一个动作的位移倍率

        if (_roleState == RoleState.Slider)
        {
            _rootMotionSpeed = 5f; // 滑行时的速度
        }
        else if (_roleState == RoleState.Attack)
        {
            AttackState attackState = _fsm.GetRoleFSMState(RoleState.Attack) as AttackState;
            if (attackState._atkIndex == 35)
            {
                _rootMotionSpeed = 2f; // 攻击时的速度
            }
            if (attackState._atkIndex == 36)
            {
                _rootMotionSpeed = 2f; // 攻击时的速度
            }
        }
        else
        {
            _rootMotionSpeed = 1f; // 其他状态下的速度
        }
        if (deltaPosition != Vector3.zero) // 如果位移足够大，才进行移动
        {
            _characterController.Move(deltaPosition * _rootMotionSpeed);
        }
    }

    private void Update()
    {
        // 检测是否在地面
        IsGround();
        OnUpdate();
    }

    public void ChangeState(RoleState newState)
    {
        _fsm.ChangeState(newState);
    }

    public void HitFx(Transform target)
    {
        if (highlightManager != null)
        {
            highlightManager.HitFX(target);
        }
    }

    // 角色的垂直速度，用于处理跳跃和下落
    protected float _verticalSpeed;
    // 角色的垂直高度，用于判断是否在地面
    protected float _verticalHeight;
    private void IsGround()
    {
        if (_verticalHeight > transform.position.y && CheckSphereGround())
        {
            _verticalSpeed = 20f; // 角色上升速度
        }
        else if (_verticalHeight < transform.position.y && _verticalHeight != -1000f)
        {
            _verticalHeight = -1000f;
            _verticalSpeed = -20f; // 角色下降速度
        }

        // 过渡值
        _verticalSpeed -= Mathf.Abs(_verticalSpeed * Time.deltaTime) * 1.5f;

        _characterController.Move(Vector3.up * Time.deltaTime * _verticalSpeed);

        // 检测是否在地面
        if (CheckSphereGround())
        {
             _verticalSpeed = -100f;
            _verticalHeight = transform.position.y;
        }
    }

    public bool CheckSphereGround()
    {
        // 使用球体检测角色是否在地面上
        Vector3 pos = transform.position + new Vector3(0, 0.1f, 0); // 球体中心位置，稍微抬高一点
        return Physics.CheckSphere(pos, 0.2f, 1 << LayerMask.NameToLayer("Geometry"));
    }

    protected virtual void OnAwake()
    {

    }

    protected virtual void OnStart()
    {

    }
    
    protected virtual void OnUpdate()
    {

    }

    internal void InitCtrl(RoleType mainRole, RoleBaseInfo baseInfo)
    {
        // todo
    }
}
