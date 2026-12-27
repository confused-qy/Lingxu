using SqlSugar;

[SugarTable("role_skill", tableDescription: "角色技能表")]
internal class RoleSkillTable
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public int Id { get; set; }

    [SugarColumn(DefaultValue = "1", IsOnlyIgnoreInsert = true)]
    public byte State { get; set; } = 1;

    // 技能所属的角色ID
    public int RoleId { get; set; }

    // 技能ID
    public int SkillId { get; set; }

    // 技能等级
    public int Level { get; set; }

    // 技能绑定的键位
    public string BindKey { get; set; } = "";

    // 创建时间
    public DateTime CreateTime { get; set; }

    // 更新时间
    public DateTime UpdateTime { get; set; }
}
