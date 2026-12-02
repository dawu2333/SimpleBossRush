using System.Linq;
using TMPro;
using UnityEngine;

//选择界面内展示用
public class WeaponIntro : MonoBehaviour{
    [SerializeField]private TMP_Text kindName;
    [SerializeField]private TMP_Text desc;
    [SerializeField]private TMP_Text tags;

    //初始化
    public void Init(WeaponInfoDef def) {
        kindName.text=def.Name;
        desc.text=def.Desc;
        tags.text=string.Join("  ",def.Tags);//tags转化为一个string
    }
}
