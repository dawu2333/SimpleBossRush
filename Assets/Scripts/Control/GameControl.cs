
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameControl : MonoBehaviour{
    public static GameControl Instance { get; private set; }
    [SerializeField] private GameObject bossPrefabs, playerPrefabs;
    
    private AudioSource audioSource;
    private AudioClip BGM1,BGM2;
    private int bossNum=0,EndLevel;
    const float Spacing = 14f;//多boss间隔
    public static float boundX=15.4f,boundY=7.4f;//游戏边界
    void Awake() {
        if(Instance==null)Instance=this;
        InitAudio();
    }
    void Start(){
        InitiateGame();
    }

    void Update(){
    }
    void OnDestroy(){
        if(Instance==this)Instance=null;//清除单例
    }
    void InitiateGame(){
        EndLevel=LevelData.levels.Length-1;
        //由难度控制音效和boss数量
        if(BaseInfo.level<1 || BaseInfo.level>=LevelData.levels.Length) {BaseInfo.level=1;}
        var lv = LevelData.levels[BaseInfo.level];
        bossNum=lv.bossNum;
        Time.timeScale=1;
        audioSource.clip=BaseInfo.level>=3?BGM1:BGM2;   
        audioSource.Play();

        float startX = -(lv.bossNum - 1) * Spacing / 2f;
        Instantiate(playerPrefabs,new Vector3(0,-10,-1),Quaternion.identity);
        for(int i=0;i<lv.bossNum;i++){
            Instantiate(bossPrefabs, new Vector3(startX + i*Spacing, 0, -1), Quaternion.identity);
        }
    }
    public void BossDie(int level){
        bossNum--;
        if(bossNum<=0){
            if(level==EndLevel)PlayerPrefsControl.IsPass(true);//尾关通关
            if(BaseInfo.difficulty==Difficulty.Extreme)PlayerPrefsControl.IsPassEx(true);//Ex难度过关
            BaseInfo.isWin=true;
            SceneManager.LoadScene("End");//Main场景内没有挂载PageControl,需要直接跳转
        }
    }
    public void PlayerDie(){
        BaseInfo.isWin=false;
        SceneManager.LoadScene("End");
    }
    private void InitAudio() {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop=true;
        BGM1 = Resources.Load<AudioClip>("BGM/AttackWithoutMercy");
        BGM2 = Resources.Load<AudioClip>("BGM/Crusade");   
    } 
}
