
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class WeaponListItem : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler{
    [SerializeField]private GameObject icon;//勾
    [SerializeField]private TMP_Text text;
    private Button button;
    private Image background;
    private Action<WeaponKind> _onClick;
    private WeaponKind kind;//自己的类型
    private Color32 normalColor=new(130,130,130,76);
    private Color32 selectedColor=new(255,255,255,99);
    private Color32 hoverColor=new(198,198,198,76);

    public WeaponKind Kind=>kind;

    void Awake() {
        background=gameObject.GetComponent<Image>();
        button=gameObject.GetComponent<Button>();
        button.onClick.AddListener(()=>_onClick?.Invoke(kind));//上报行为，安全回调
        icon.SetActive(false);
    }
    public void Init(WeaponInfoDef def,Action<WeaponKind> action) {//回调类型为WeaponoKind
        text.SetText(def.Name);
        kind=def.Kind;
        _onClick=action;
    }

    public void SetSelected(bool selected) {//给外部的调整接口，选中状态由外部调整
        background.color=selected?selectedColor:normalColor;
        icon.SetActive(selected);
    }

    public void OnPointerEnter(PointerEventData eventData) {
        if(background.color!=selectedColor)background.color=hoverColor;
    }

    public void OnPointerExit(PointerEventData eventData) {
        if(background.color!=selectedColor)background.color=normalColor;
    }
}
