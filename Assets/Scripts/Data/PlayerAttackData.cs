using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public enum PlayerAttackType{Single,Spread,Laser}
public readonly struct PlayerAttackDef { //玩家武器的实际数值数据存储
    private readonly IAttackConfig attackConfig;
    private readonly PlayerAttackType attackType;
    private readonly float interval;
    private readonly AudioClip audioClip; 
    private readonly int bulletCount;// 单次弹数，Scatter
    private readonly float spreadAngle;//扩散角度，Scatter/Laser
    private readonly float baseAngle;//基础角度,Scatter/Laser
    private readonly float duration;//持续时间，Laser

    public readonly IAttackConfig AttackConfig=>attackConfig;
    public readonly PlayerAttackType AttackType=>attackType;
    public readonly float Interval=>interval;
    public readonly AudioClip Sound=>audioClip;
    public readonly int BulletCount=>bulletCount;
    public readonly float SpreadAngle=>spreadAngle;
    
    public readonly float BaseAngle=>baseAngle;
    public readonly float Duration=>duration;
    public PlayerAttackDef(IAttackConfig attackConfig,PlayerAttackType attackType,float interval,AudioClip sound=null,int bulletCount=1,float spreadAngle=0,float baseAngle=0,float duration=0) {
        this.attackConfig=attackConfig;
        this.attackType=attackType;
        this.interval=interval;
        audioClip=sound;
        this.bulletCount=bulletCount;
        this.spreadAngle=spreadAngle;
        this.baseAngle=baseAngle;
        this.duration=duration;
    }
}

public static class PlayerAttackData {
    public static IReadOnlyDictionary<string,AudioClip> playerBulletAttackAudios=new Dictionary<string, AudioClip>(){
        {"singleBulletAttack1",Resources.Load<AudioClip>("AudioClip/rifleGunShot1")},
         {"singleBulletAttack2",Resources.Load<AudioClip>("AudioClip/283")},
         {"singleBulletAttack3",Resources.Load<AudioClip>("AudioClip/510")},
         {"scatterBulletAttack1",Resources.Load<AudioClip>("AudioClip/406")},
         {"scatterBulletAttack2",Resources.Load<AudioClip>("AudioClip/gunShot2")},
         {"singleBulletAttack6",Resources.Load<AudioClip>("AudioClip/rifleGunShot2")},
         {"ContinuousScatterBulletAttack1",Resources.Load<AudioClip>("AudioClip/gunShot1")}
    };
    public static IReadOnlyDictionary<string,AudioClip> playerLaserAttackAudios=new Dictionary<string, AudioClip>() {
         {"singleLaserAttack1",Resources.Load<AudioClip>("AudioClip/railgunShot2")},
         {"singleLaserAttack2",Resources.Load<AudioClip>("AudioClip/railgunShot1")}
    };

    private readonly static Dictionary<WeaponKind,PlayerAttackDef> playerAttacks =new Dictionary<WeaponKind, PlayerAttackDef>(){
        {WeaponKind.Common,
        new PlayerAttackDef(
            InitInstanceData.PlayerBulletConfig(WeaponKind.Common),
            PlayerAttackType.Single,
            .2f,
            playerBulletAttackAudios.GetValueOrDefault("singleBulletAttack1"))},
        {WeaponKind.Rapid,
        new PlayerAttackDef(
            InitInstanceData.PlayerBulletConfig(WeaponKind.Rapid),
            PlayerAttackType.Single,
            .08f,
            playerBulletAttackAudios.GetValueOrDefault("singleBulletAttack2"))},
        {WeaponKind.Heavy,
        new PlayerAttackDef(
            InitInstanceData.PlayerBulletConfig(WeaponKind.Heavy),
            PlayerAttackType.Single,
            .45f,
            playerBulletAttackAudios.GetValueOrDefault("singleBulletAttack3"))},
        {WeaponKind.Scatter,
        new PlayerAttackDef(
            InitInstanceData.PlayerBulletConfig(WeaponKind.Scatter),
            PlayerAttackType.Spread,
            .35f,
            playerBulletAttackAudios.GetValueOrDefault("scatterBulletAttack1"),8,7.5f)},
        {WeaponKind.Laser,
        new PlayerAttackDef(
            InitInstanceData.PlayerLaserConfig(WeaponKind.Laser),
            PlayerAttackType.Laser,
            .4f,
            playerLaserAttackAudios.GetValueOrDefault("singleLaserAttack1"),1,0,0,.4f)},
        {WeaponKind.Tracking,
        new PlayerAttackDef(
            InitInstanceData.PlayerBulletConfig(WeaponKind.Tracking),
            PlayerAttackType.Single,
            .3f,
            playerBulletAttackAudios.GetValueOrDefault("singleBulletAttack6"))}
    };
    //获取一般攻击
    public static PlayerAttackDef GetPlayerAttacks(WeaponKind kind){
        if(playerAttacks.TryGetValue(kind, out PlayerAttackDef d)) return d;
        Debug.LogError($"攻击 {kind} 不在表中");
        return playerAttacks[WeaponKind.Common];//返回默认值普通攻击
    }
}
