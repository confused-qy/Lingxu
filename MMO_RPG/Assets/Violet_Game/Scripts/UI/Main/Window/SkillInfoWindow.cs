using UnityEngine;
using TMPro;
using YooAsset;
using Google.Protobuf.Collections;

public class SkillInfoWindow : WindowBase
{
    [SerializeField, Header("父组件")]private Transform _content;

    [SerializeField, Header("职业")] private TMP_Text _texJob;
    [SerializeField, Header("点数")] private TMP_Text _texPoint;

    private void Start()
    {
    }

    public override void RefreshUI(object obj)
    {
        MainRoleInfo mrInfo = Global.Instance.MRInfo;
        if (mrInfo != null)
        {
            string jobStr = "";
            if (mrInfo.JobId == 1)
            {
                jobStr = "剑修";
            }
            _texJob.SetText(jobStr);
            _texPoint.SetText($"{mrInfo.SkillUpPoint}");
        }

        RepeatedField<RoleSkillInfo> skillInfoList = obj as RepeatedField<RoleSkillInfo>;
        if (skillInfoList != null)
        {
            Debug.Log($"Received skill info list with {skillInfoList.Count} items.");
            // 这里可以根据skillInfoList来刷新技能信息UI

            Global.Instance.YooPackage.LoadAssetAsync($"{ConstDefine.PrefabsPath}UIPrefabs/SkillItemWidget")
            .Completed += (AssetOperationHandle handle) =>
            {
                for (int i = 0; i < skillInfoList.Count; i++)
                {
                    GameObject go = handle.InstantiateSync();
                    if (go == null)
                    {
                        Debug.LogError("技能项预制体实例化失败");
                        return;
                    }
                    go.SetParent(_content);
                    SkillItemWidget widget = go.GetComponent<SkillItemWidget>();

                    if (widget != null)
                    {
                        widget.RefreshUI(skillInfoList[i]);
                    }
                }
            };
        }
    }
}
