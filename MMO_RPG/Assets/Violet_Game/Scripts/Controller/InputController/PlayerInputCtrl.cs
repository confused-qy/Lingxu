using UnityEngine;
using System;
using UniRx;
using UnityEngine.InputSystem;

public class PlayerInputCtrl : MonoBehaviour
{
    public static PlayerInputCtrl Instance { get; private set; }
    private PlayerInput _input;
    public Action<bool> ShiftKeyIsPressed; // Shift按键状态变化事件
    public Action Jumping; // 跳跃按键状态变化事件
    public Action<string> SkillKeyEvent; // 技能按键事件
    public Action<string> MainUIKeyEvent; // 主城UI
    public Vector2 Movement
    {
        get => _input.Player.Movement.ReadValue<Vector2>();
    }

    private void Awake()
    {
        Instance = this;
        _input = new PlayerInput();
        RegisterInputEvent();
    }

    private void RegisterInputEvent()
    {
        // Shift按键按下时
        _input.Player.Shift.started += ctx =>
        {
            ShiftKeyIsPressed?.Invoke(true);
        };

        // Shift按键松开时
        _input.Player.Shift.canceled += ctx =>
        {
            ShiftKeyIsPressed?.Invoke(false);
        };

        _input.Player.Jump.started += ctx =>
        {
            Jumping?.Invoke();
        };

        Keyboard.current.onTextInput += c =>
        {
            if (!_input.asset.enabled)
            {
                return;
            }
            
            string key = c.ToString().ToUpper();
            switch (key)
            {
                case "Q":
                case "E":
                case "R":
                case "F":
                case "1":
                case "2":
                case "3":
                case "4":
                case "5":
                    SkillKeyEvent?.Invoke(key);
                    break;
                case "L":
                case "B":
                case "C":
                    MainUIKeyEvent?.Invoke(key);
                    break;
                default:
                    break;
            }
        };
    }
    public void OnEnable()
    {
        _input.asset.Enable();
    }

    public void OnDisable()
    {
        _input.asset.Disable();
    }

}
