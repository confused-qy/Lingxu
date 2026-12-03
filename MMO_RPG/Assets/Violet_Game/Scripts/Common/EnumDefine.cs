public enum WindowType
{
    LoginWindow, // 登录窗口
    RegisterWindow, // 注册窗口
    ForgetPasswordWindow, // 忘记密码窗口
    GameServerWindow, // 游戏服务器窗口
    ServerListWindow, // 服务器列表窗口

    CreateRoleWindow, // 创建角色窗口
    SelectRoleWindow, // 选择角色窗口
    RoleCurrentInfoWindow, // 角色当前信息窗口
    SkillInfoWindow, // 技能信息窗口
    KnapsackWindow, // 背包窗口
    TalkWindow, // 聊天窗口
    ShopWindow, // 商店窗口
    RoleAttributeWindow, // 角色属性窗口
}

public enum RoleState
{
    Idle, // 待机状态
    Run, // 奔跑状态
    FastRun, // 冲刺状态
    Jump, // 跳跃状态
    Slider, // 滑行状态
    Attack, // 攻击状态
    Hit, // 受击状态
}

public enum RoleType
{
    MainRole, // 玩家角色
    Monster, // 怪物角色
    NPC, // 非玩家角色
    OtherRole, // 其他角色
}

public enum DragType
{
    KnapsackSlot, // 背包slot
}

public enum SceneType
{
    Scene_CreateRole, // 创建角色场景
    Scene_MainCity, // 主城场景
    Scene_Login, // 登录场景
}