using System.Collections.Generic;
using UnityEngine;

public class WeaponChoiceControl : MonoBehaviour{
    [SerializeField]private WeaponListItem weaponListItemPrefab;
    [SerializeField]private GameObject weaponListItemList;
    [SerializeField]private WeaponIntro weaponIntro;
    [SerializeField]private GameObject sampleWeaponItem;
    private List<WeaponListItem> weaponListItems=new List<WeaponListItem>();

    void Awake() {
        InitWeaponChoiceList();
        onClickItem(BaseInfo.weaponKind);//默认选择
    }
    //初始化武器列表
    private void InitWeaponChoiceList() {
        
        if(sampleWeaponItem!=null){
            sampleWeaponItem.SetActive(false);
            Destroy(sampleWeaponItem);
        };//删掉编辑器示例项
        foreach (var item in WeaponInfoData.weaponInfoData){
            WeaponListItem listItem=Instantiate(weaponListItemPrefab,weaponListItemList.transform);
            listItem.Init(item.Value,onClickItem);
            weaponListItems.Add(listItem);
        }
    }
    //点击选项时
    private void onClickItem(WeaponKind kind) {
        BaseInfo.weaponKind=kind;
        foreach (WeaponListItem item in weaponListItems){item.SetSelected(item.Kind == kind);}
        ShowDesc(kind);
    }

    //显示对应的desc
    private void ShowDesc(WeaponKind kind) {

        weaponIntro.Init(WeaponInfoData.weaponInfoData.GetValueOrDefault(kind,
        new WeaponInfoDef("标准子弹",WeaponKind.Common,"伤害、射速、弹速平衡",null,new string[]{"单发","平衡","易用"},3,3,3,3,4)));
    }

    
}
