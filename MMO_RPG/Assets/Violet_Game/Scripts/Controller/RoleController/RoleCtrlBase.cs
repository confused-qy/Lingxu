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
    protected RoleBaseInfo _roleBaseInfo;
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

    internal void InitCtrl(RoleType roleType, RoleBaseInfo baseInfo)
    {
        _roleType = roleType;
        _roleBaseInfo = baseInfo;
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
    public bool IsFalling => _verticalSpeed <= 0f;
    private const float Gravity = -20f;
    private void IsGround()
    {
        // 上升时不能因为脚底检测球仍接触地面而取消跳跃。
        if (_verticalSpeed <= 0f && CheckSphereGround())
        {
            _verticalSpeed = -2f;
        }

        _verticalSpeed += Gravity * Time.deltaTime;
        CollisionFlags flags = _characterController.Move(Vector3.up * Time.deltaTime * _verticalSpeed);
        if ((flags & CollisionFlags.Above) != 0 && _verticalSpeed > 0f)
        {
            _verticalSpeed = 0f;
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
}
