using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuControl : MonoBehaviour{
    [SerializeField]private GameObject pauseArea;
    [SerializeField]private Slider masterVolumeSlider;
    [SerializeField]private Slider BGMVolumeSlider;
    [SerializeField]private Slider playerVolumeSlider;
    [SerializeField]private Slider bossVolumeSlider;
    [SerializeField]private AudioMixer mixer;
    [SerializeField]private Button retryButton;
    [SerializeField]private Button returnButton;
    private Dictionary<string,Slider> sliders;
    private bool isEscape=false;
    void Awake() {
    }
    void Start() {
        Init();
        ChangeMixerVolume();
    }
    void Update(){
        PauseGame();
    }
    //初始化
    void Init() {
        Time.timeScale=1;
        AudioListener.pause = false;//清除音频暂停
        pauseArea.SetActive(false);
        sliders=new(){
            {"MasterVolume",masterVolumeSlider},
            {"BGMVolume",BGMVolumeSlider},
            {"PlayerVolume",playerVolumeSlider},
            {"BossVolume",bossVolumeSlider}
        };
        foreach (var item in sliders){//初始化将实际的mixer的volume赋回滑条
            float linear;
            //从持久化中取，没有则尝试从mixer内去，还没有就是1f
            if(!PlayerPrefsControl.GetMixerVolume(item.Key,out linear)) {
                if(mixer.GetFloat(item.Key,out float db))linear=ConvertToLinear(db);
                else linear=1;
            }
            //赋回去
            item.Value.SetValueWithoutNotify(linear); 
            mixer.SetFloat(item.Key,ConvertToDB(linear));
            bool ok = mixer.SetFloat(item.Key, ConvertToDB(linear));
            mixer.GetFloat(item.Key, out float check);
        }

        retryButton.onClick.AddListener(Retry);
        returnButton.onClick.AddListener(Return);
    }
    
    //esc开关暂停和暂停菜单
    void PauseGame(){
        if(Input.GetKeyDown(KeyCode.Escape)){
            isEscape=!isEscape;
            AudioListener.pause=isEscape;//暂停时间
            pauseArea.SetActive(isEscape);//开关菜单
            Time.timeScale=isEscape?0:1;//暂停
        }
    }
    //改音量
    private void ChangeMixerVolume() {
        foreach (var item in sliders){
            item.Value.onValueChanged.AddListener(volume => { SetVolume(item.Key,volume);});
        }
    }
    //设置对应滑块所代表的混音器的音量，每次修改就触发
    private void SetVolume(string mixerName,float volume) {
        mixer.SetFloat(mixerName,ConvertToDB(volume));
        PlayerPrefsControl.SetMixerVolume(mixerName,volume);
    }

    //0-1的值转化为分贝值
    float ConvertToDB(float volume) {
        return volume <= 0.0001f ? -80f : Mathf.Log10(volume) * 20f;//0-1的线性转分贝
    }
    float ConvertToLinear(float db) {
        return Mathf.Pow(10, db / 20);
    }

    //按钮操作
    //重试
    private void Retry() {
        Time.timeScale=1;//恢复速度
        BaseInfo.affected=0;
        SceneManager.LoadScene("Main");
    }
    //回菜单
    private void Return() {
        Time.timeScale=1;
        SceneManager.LoadScene("StartMenu");
    }

}
