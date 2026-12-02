using System;
using UnityEngine;
using System.Linq;
using System.Collections;
public class Player : EntityBase{
    private float attack_time;//攻击间隔
    private AudioSource audioSource;//播放元
    private float current_time;//冷却时间
    private readonly float boundX = 17.5f,boundY = 9.5f;
    private Camera mainCamera;
    public override Faction EntityFaction => Faction.Player;
    void Awake() {
        mainCamera=Camera.main;
        audioSource=GetComponent<AudioSource>();
        RigidBodyNeverSleep();
    }
    void Start(){
        Invoke(nameof(EndInvincible), 2);//开局无敌两秒
        InitiateData();
    }

    void Update(){
        Move();
        Attack();
    }
    
    void InitiateData(){
        //保底基础数值
        if(speed==0)speed=10;
        attack_time=0.5f;
        current_time=attack_time;
        
        //关卡/难度/颜色
        level=BaseInfo.level;
        difficulty=BaseInfo.difficulty;
        var lv = LevelData.levels[level];
        originColor=GetComponent<SpriteRenderer>().color;
        

        //血量/攻速/大小
        hp = BaseInfo.isDebug?BaseInfo.playerHP:lv.playerHP;
        MaxHP=hp;
        attack_time=PlayerAttackData.GetPlayerAttacks(BaseInfo.weaponKind).Interval/lv.playerAttackCoef;//玩家攻速
        float scale=lv.playerScale;
        if(DifficultyData.highDifficulties.Contains(difficulty))scale*=0.8f;//是高难难度的话本体大小*0.8
        transform.localScale=new Vector3(scale,scale,1);
    }

    
    //受击相关
    void OnTriggerEnter2D(Collider2D collision) {
        if(collision.TryGetComponent<Boss>(out _)){Kill();return;}//碰到Boss直接死
        if(TryGetDamage(collision,out float damage,out DamageKind kind)&&kind==DamageKind.Instant){
            UpdateHp(damage,true);
        }
    }
    void OnTriggerStay2D(Collider2D collision){
        if(collision.TryGetComponent<Boss>(out _)){Kill();return;}
        if(TryGetDamage(collision,out float damage,out DamageKind kind)&&kind==DamageKind.Continuous){
            UpdateHp(damage*Time.deltaTime,false);
        }
    }

    protected override void OnDamaged(){
        StartCoroutine(AffectedProcess(true,new Color32(202,49,108,0),0.075f,2));
        BaseInfo.affected++;//受击数+1
    }

    protected override void OnDied(){
        GameControl.Instance?.PlayerDie();
    }


    //攻击相关
    protected override bool TryGetAimPosition(out Vector2 aim) {
        if(mainCamera==null)mainCamera=Camera.main;
        if(mainCamera==null){aim=default;return false;}//护栏
        aim=mainCamera.ScreenToWorldPoint(Input.mousePosition);
        return true;
    }
    
    //玩家激光实现
    protected void LaserAttack(LaserConfig cfg,float duration,int laserCount=1,float spreadAngle=0,float baseAngle=0){
        for (int i = 0; i < laserCount; i++){
            float angleOffset = (i - laserCount / 2.0f) * spreadAngle;
            StartCoroutine(LaserAttackProcess(cfg,duration,GetAttackQuaternion(angleOffset,baseAngle)));
        }
    }
    protected IEnumerator LaserAttackProcess(LaserConfig cfg,float duration,Quaternion rotation){
            Laser laser = LaserPool.Instance.Get(LaserType.NormalLaser,transform.position,rotation);
            if(laser==null){Debug.LogError($"{gameObject.tag}未获取到激光");yield break;};
            laser.Init(cfg,EntityFaction);
            yield return new WaitForSeconds(duration);
            laser.Despawn();
    }

    //攻击触发
    void Attack(){
        if(Time.timeScale==0) return;
        current_time+=Time.deltaTime;
        if(Input.GetMouseButton(0)&&current_time>=attack_time){
            Shoot();
            current_time=0;
        }
    }
    //射击
    void Shoot(){
        var def = PlayerAttackData.GetPlayerAttacks(BaseInfo.weaponKind);
        if(def.Sound!=null) audioSource.PlayOneShot(def.Sound);
        switch (def.AttackType) {
            case PlayerAttackType.Single:
                SingleBulletAttack((BulletConfig)def.AttackConfig);
                break;
            case PlayerAttackType.Spread:
                ScatterBulletAttack((BulletConfig)def.AttackConfig,def.BulletCount,def.SpreadAngle,def.BaseAngle);
                break;
            case PlayerAttackType.Laser:
                LaserAttack((LaserConfig)def.AttackConfig,def.Duration,def.BulletCount,def.SpreadAngle,def.BaseAngle);
                break;
            default://默认打子弹
            SingleBulletAttack((BulletConfig)def.AttackConfig);break;
        }
    }


    //移动相关
    void Move(){
        float dx=0,dy=0;
        if(Input.GetKey(KeyCode.W)){dy+=speed*Time.deltaTime;}
        if(Input.GetKey(KeyCode.S)){dy-=speed*Time.deltaTime;}
        if(Input.GetKey(KeyCode.A)){dx-=speed*Time.deltaTime;}
        if(Input.GetKey(KeyCode.D)){dx+=speed*Time.deltaTime;}
        transform.position=new Vector3(
            Mathf.Clamp(transform.position.x+dx,-boundX,boundX),
            Mathf.Clamp(transform.position.y+dy,-boundY,boundY),
            transform.position.z
        );
    }

}
