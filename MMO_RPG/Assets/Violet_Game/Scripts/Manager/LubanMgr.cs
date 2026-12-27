using System;
using System.Collections.Generic;
using cfg;
using Luban;
using UnityEngine;

public sealed class LubanMgr
{
    public static LubanMgr Instance { get; } = new LubanMgr();

    public Tables tables { get; private set; }

    private LubanMgr() { }

    public void Init()
    {
        if (tables != null)
            return;

        tables = new Tables(file =>
        {
            TextAsset asset = Resources.Load<TextAsset>("Luban/" + file);
            if (asset == null)
                throw new InvalidOperationException("缺少 Luban 配置：Resources/Luban/" + file + ".bytes");
            return new ByteBuf(asset.bytes);
        });
    }

    public SkillInfo GetSkillInfoById(int skillId)
    {
        Init();
        tables.TbSkillInfo.DataMap.TryGetValue(skillId, out SkillInfo skillInfo);
        return skillInfo;
    }

    public Dictionary<int, SkillInfo> GetSkillInfos()
    {
        Init();
        return new Dictionary<int, SkillInfo>(tables.TbSkillInfo.DataMap);
    }

    public Dictionary<int, SkillInfo> GetSkillInfosByJob(int jobId)
    {
        Init();
        var result = new Dictionary<int, SkillInfo>();
        foreach (SkillInfo skill in tables.TbSkillInfo.DataList)
        {
            if (skill.JobId == jobId)
                result.Add(skill.Id, skill);
        }
        return result;
    }
}
