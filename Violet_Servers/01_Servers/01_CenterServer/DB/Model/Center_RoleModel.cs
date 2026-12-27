using Protocol;
using SqlSugar;

public class Center_RoleModel
{
    SqlSugarClient _db; // 数据库客户端实例
    public Center_RoleModel(SqlSugarClient client)
    {
        _db = client; // 获取数据库客户端实例
    }

    internal RoleSkillInfoRet RoleSkillInfo(EnterWorldReq startGameReq)
    {
        RoleSkillInfoRet ret = new RoleSkillInfoRet();

        // 查询数据库获取角色技能信息
        List<RoleSkillTable> roleSkillTables = _db.Queryable<RoleSkillTable>().Where(r => r.RoleId == startGameReq.RoleId).ToList();
        if (roleSkillTables != null && roleSkillTables.Count > 0)
        {
            for (int i = 0; i < roleSkillTables.Count; i++)
            {
                RoleSkillInfo skillInfo = new RoleSkillInfo
                {
                    SkillId = roleSkillTables[i].SkillId,
                    Level = roleSkillTables[i].Level,
                    BindKey = roleSkillTables[i].BindKey,
                };
                ret.RoleSkillInfoLst.Add(skillInfo);
            }
        }
        else
        {
            ret.CmdCode = CmdCode.RoleNotExist;
            LogMsg.Info($"No skills found for RoleId: {startGameReq.RoleId}");
        }

        return ret;
    }
}