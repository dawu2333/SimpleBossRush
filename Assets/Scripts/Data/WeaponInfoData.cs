using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

//展示用的数值，不参与实际数值计算，仅供参考
public readonly struct WeaponInfoDef {
    private readonly string name;
    private readonly WeaponKind kind;
    private readonly string desc;
    private readonly Sprite icon;
    private readonly string[] tags;
    private readonly int damage,fireRate,bulletSpeed,accuracy,easeOfUse;
    
    public readonly int Damage=>damage;//伤害
    public readonly int FireRate=>fireRate;//射速
    public readonly int BulletSpeed=>bulletSpeed;//弹速
    public readonly int Accuracy=>accuracy;//命中
    public readonly int EaseOfUse=>easeOfUse;//使用难易度
    public readonly string Name=>name;
    public readonly WeaponKind Kind=>kind;
    public readonly string Desc=>desc;
    public readonly Sprite Icon=>icon;
    public ReadOnlyCollection<string> Tags => Array.AsReadOnly(tags);//暴露只读集合
    public WeaponInfoDef(string name,WeaponKind kind,string desc,Sprite icon,string[] tags,int damage,int fireRate,int bulletSpeed,int accuracy,int easeOfUse){
        this.name=name;
        this.kind=kind;
        this.desc=desc;
        this.icon=icon;
        this.tags=tags;
        this.damage=damage;
        this.fireRate=fireRate;
        this.bulletSpeed=bulletSpeed;
        this.accuracy=accuracy;
        this.easeOfUse=easeOfUse;
    }
}
public static class WeaponInfoData {//武器维度待接入
    public readonly static IReadOnlyDictionary<WeaponKind,WeaponInfoDef> weaponInfoData=new Dictionary<WeaponKind,WeaponInfoDef>(){
        {WeaponKind.Common,new WeaponInfoDef("标准子弹",WeaponKind.Common,"伤害、射速、弹速平衡",null,new string[]{"单发","平衡","易用"},3,3,3,3,4)},
        {WeaponKind.Rapid,new WeaponInfoDef("轻型子弹",WeaponKind.Rapid,"射速较快，弹速偏慢，单发伤害较低，",null,new string[]{"连发","高命中率"},2,5,2,4,5)},
        {WeaponKind.Heavy,new WeaponInfoDef("重型子弹",WeaponKind.Heavy,"射速、弹速较慢，伤害较高，可以阻挡部分子弹建立安全空间",null,new string[]{"单发","生存","低命中率"},5,1,2,2,2)},
        {WeaponKind.Scatter,new WeaponInfoDef("扇形子弹",WeaponKind.Scatter,"射速较低、弹速较快，伤害取决于射击距离",null,new string[]{"多发","爆发","较难使用","低命中率"},3,2,4,2,2)},
        {WeaponKind.Laser,new WeaponInfoDef("激光弹幕",WeaponKind.Laser,"射速较低、即时命中，伤害较低，为高频伤害",null,new string[]{"单发","帧伤","高命中率","滞留"},2,2,5,5,3)},
        //{WeaponKind.Tracking,new WeaponInfoDef("追踪子弹",WeaponKind.Tracking,"射速较低、追踪命中，伤害一般，具备一定的追踪能力",null,new string[]{"单发","高命中率","追踪"},2,2,3,5,4)},
    };
}
