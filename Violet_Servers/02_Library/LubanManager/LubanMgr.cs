using System;
using System.Collections.Generic;
using System.IO;
using cfg;
using Luban;

public class LubanMgr : Singleton<LubanMgr>
{
    public Tables tables { get; private set; }
    private Dictionary<int, SkillInfo> _skillInfoDic;

    public void Init()
    {
        tables = new Tables(file => new ByteBuf(
            File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Tb", file + ".bytes"))));
        _skillInfoDic = new Dictionary<int, SkillInfo>(tables.TbSkillInfo.DataMap);

    }

    public Dictionary<int, SkillInfo> GetSkillInfos()
    {
        return _skillInfoDic;
    }

    // 根据技能ID获取技能信息
    public SkillInfo GetSkillInfoById(int skillId)
    {
        if (_skillInfoDic.TryGetValue(skillId, out var skillInfo))
        {
            return skillInfo;
        }
        else
        {
            Console.Error.WriteLine($"技能ID {skillId} 不存在");
            return null;
        }
    }

    // 根据职业ID获取技能信息
    public Dictionary<int, SkillInfo> GetSkillInfosByJob(int jobId)
    {
        Dictionary<int, SkillInfo> jobSkillInfos = new Dictionary<int, SkillInfo>();
        foreach (var skillInfo in _skillInfoDic.Values)
        {
            if (skillInfo.JobId == jobId)
            {
                jobSkillInfos.Add(skillInfo.Id, skillInfo);
            }
        }
        return jobSkillInfos;
    }
}
