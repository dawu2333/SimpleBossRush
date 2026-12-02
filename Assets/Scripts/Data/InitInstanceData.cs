using UnityEngine;
public static class InitInstanceData{//代码形式存储玩家和Boss攻击弹体的属性

    private readonly static Color[] colors={Color.red,Color.blue,Color.cyan,Color.black,Color.green,Color.yellow};
    public static BulletConfig PlayerBulletConfig(WeaponKind kind){
        switch (kind){
            case WeaponKind.Common:return new BulletConfig(BulletBehavior.NormalBullet,1,50f,ObstacleMode.None,1f,Color.white,BulletShape.Rect);
            case WeaponKind.Rapid:return new BulletConfig(BulletBehavior.NormalBullet,.3f,18,ObstacleMode.None,.8f,Color.cyan,BulletShape.Round);
            case WeaponKind.Heavy:return new BulletConfig(BulletBehavior.NormalBullet,2,10,ObstacleMode.Persistent,10f,Color.red,BulletShape.Round);
            case WeaponKind.Scatter:return new BulletConfig(BulletBehavior.NormalBullet,1,30,ObstacleMode.None,1.4f,Color.blue,BulletShape.Round);
            default:return new BulletConfig(BulletBehavior.NormalBullet,1,50f,ObstacleMode.None,1f,Color.white,BulletShape.Rect);
        }
    }

    public static LaserConfig PlayerLaserConfig(WeaponKind kind){
        //目前没有区别，待后续扩展
        switch (kind){
            case WeaponKind.Laser:return new LaserConfig(LaserType.NormalLaser,10,1f,0);
            
            default:return new LaserConfig(LaserType.NormalLaser,10,1f,0);
        }
    }
    public static BulletConfig BossBulletConfig(int i){
        switch (i){
            case 1:return new BulletConfig(BulletBehavior.NormalBullet,1,30,ObstacleMode.None,1f,Color.white,BulletShape.Round);
            case 2:return new BulletConfig(BulletBehavior.NormalBullet,1,65f,ObstacleMode.None,1.4f,Color.yellow,BulletShape.Round);
            case 3:return new BulletConfig(BulletBehavior.NormalBullet,2,10,ObstacleMode.Persistent,10f,Color.red,BulletShape.Round);
            case 4:return new BulletConfig(BulletBehavior.NormalBullet,1,30,ObstacleMode.None,1.4f,Color.blue,BulletShape.Round);
            case 5:return new BulletConfig(BulletBehavior.NormalBullet,1,10,ObstacleMode.None,1.3f,Color.green,BulletShape.Round);
            case 6:return new BulletConfig(BulletBehavior.NormalBullet,1,35f,ObstacleMode.None,1.5f,Color.cyan,BulletShape.Round);
            case 7:return new BulletConfig(BulletBehavior.NormalBullet,1,8f,ObstacleMode.None,1.3f,new Color(1.0f, 0.753f, 0.796f),BulletShape.Round);
            default:return new BulletConfig(BulletBehavior.NormalBullet,1,30f,ObstacleMode.None,1f,Color.white,BulletShape.Round);
        }
    }
    public static LaserConfig BossLaserConfig(int i){
        switch (i){
            case 1:return new LaserConfig(LaserType.NormalLaser,10,1f,0);
            case 2:return new LaserConfig(LaserType.NormalLaser,12,.8f,0);
            case 3:return new LaserConfig(LaserType.RotateLaser,10,1f,-25);
            default:return new LaserConfig(LaserType.NormalLaser,10,1f,0);
        }
    }

    public static IAttackConfig BossRandomAttackConfig(int i){
        switch (i){
            case 1:return new BulletConfig(
                    BulletBehavior.NormalBullet,
                    Random.Range(1,3),
                    Random.Range(25f,90f),
                    Random.Range(0,2)>0?ObstacleMode.None:
                    Random.Range(0,2)>0?ObstacleMode.SingleUse:ObstacleMode.Persistent,
                    Random.Range(2.5f,6),
                    colors[Random.Range(0,colors.Length)],
                    BulletShape.Round);
            case 2:return new BulletConfig(
                    BulletBehavior.NormalBullet,
                    Random.Range(1,3),
                    Random.Range(25f,55f),
                    Random.Range(0,2)>0?ObstacleMode.None:Random.Range(0,2)>0?
                    ObstacleMode.SingleUse:ObstacleMode.Persistent,
                    Random.Range(0.8f,2),colors[Random.Range(0,colors.Length)],
                    BulletShape.Round);
            case 3:return new LaserConfig(
                    LaserType.NormalLaser,
                    Random.Range(1,3),
                    Random.Range(.4f,.8f));
            default:return new BulletConfig(//默认是1
                    BulletBehavior.NormalBullet,
                    Random.Range(1,3),
                    Random.Range(25f,90f),
                    Random.Range(0,2)>0?ObstacleMode.None:
                    Random.Range(0,2)>0?ObstacleMode.SingleUse:ObstacleMode.Persistent,
                    Random.Range(2.5f,6),
                    colors[Random.Range(0,colors.Length)],
                    BulletShape.Round);
        }
    }
}
