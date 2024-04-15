using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIData : MonoBehaviour
{
    public enum CharacterType
    {
        Mirror, Dimension,
    }
    public enum SkillType
    {
        Space, Q, E,
    }
    [SerializeField] Sprite mirrorIcon;
    [SerializeField] Sprite dimensionIcon;

    [SerializeField] Sprite mirrorQSkillIcon;
    [SerializeField] Sprite mirrorESkillIcon;

    [SerializeField] Sprite dimensionQSkillIcon;
    [SerializeField] Sprite dimensionESkillIcon;

    [SerializeField] Image currentCharacterHPImg;
    [SerializeField] Image readyCharacterHpImg;

    [SerializeField] Image currentCharacterIconImg;
    [SerializeField] Image readyCharacterIconImg;

    [SerializeField] Image[] currentCharacterTokenImg;
    [SerializeField] Image[] readyCharacterTokenImg;

    [SerializeField] Image monsterHpImg;
    [SerializeField] GameObject monsterHPBar;
    [SerializeField] GameObject monsterUI;

    [SerializeField] Image spaceIconImg;
    [SerializeField] Image qIconImg;
    [SerializeField] Image eIconImg;

    [SerializeField] Image spaceCoolImg;
    [SerializeField] Image qCoolImg;
    [SerializeField] Image eCoolImg;

    [SerializeField] TextMeshProUGUI spaceCoolTxt;
    [SerializeField] TextMeshProUGUI qCoolTxt;
    [SerializeField] TextMeshProUGUI eCoolTxt;

    [SerializeField] TextMeshProUGUI timeTxt;
    CharacterType currentCharacter;
    bool battleRoomState;
    public bool EnterBattleRoom 
    { 
        get
        {
            return battleRoomState;
        }
        set
        {
            battleRoomState = value;
            monsterUI.SetActive(value);
        }
    }
    int minTime;
    float secTime;
    bool monsterBarActiveState;
    public float CharacterHPPer { set { currentCharacterHPImg.fillAmount = value; } }
    public float MonserHPPer 
    { 
        set 
        {
            if (monsterBarActiveState == false)
                monsterHPBar.SetActive(true);
            monsterHpImg.fillAmount = value;
            if (value <= 0)
            {
                monsterBarActiveState = false;
                monsterHPBar.SetActive(false);
            }
        } 
    }


    public void SetSkillCool(SkillType type, float currentTime, float maxTime)
    {
        Image skillCoolImg = null;
        TextMeshProUGUI text = null; 
        switch (type)
        {
            case SkillType.Space:
                skillCoolImg = spaceCoolImg;
                text = spaceCoolTxt;
                break;
            case SkillType.Q:
                skillCoolImg = qCoolImg;
                text = qCoolTxt;
                break;
            case SkillType.E:
                skillCoolImg = eCoolImg;
                text = eCoolTxt;
                break;
        }
        skillCoolImg.fillAmount = currentTime / maxTime;
        text.text = $"{currentTime}";
    }

    private void Update()
    {
        Timer();
    }
    void Timer()
    {
        secTime += Time.deltaTime;
        if (secTime >= 60)
        {
            secTime -= 60;
            minTime++;
        }
        timeTxt.text = $"{minTime}:{(int)secTime}";
    }

    public void SetTokenCount(CharacterType characterType, int tokenCount)
    {
        if(currentCharacter == characterType)
            UpdateToken(currentCharacterTokenImg, tokenCount);
        else
            UpdateToken(readyCharacterTokenImg, tokenCount);
    }
    void UpdateToken(Image[] imgs, int count)
    {
        for (int i = 0; i < imgs.Length; i++)
        {
            bool state = i <= count ? true : false;
            imgs[i].gameObject.SetActive(state);
        }
    }

    public void ChangeCharacter(CharacterType characterType)
    {
        float readyFill = readyCharacterHpImg.fillAmount;
        float currentFill = currentCharacterHPImg.fillAmount;
        currentCharacter = characterType;
        switch (characterType)
        {
            case CharacterType.Mirror:
                {
                    currentCharacterIconImg.sprite = mirrorIcon;
                    readyCharacterIconImg.sprite = dimensionIcon;
                }
                break;
            case CharacterType.Dimension:
                {
                    currentCharacterIconImg.sprite = dimensionIcon;
                    readyCharacterIconImg.sprite = mirrorIcon;
                }
                break;
        }
        readyCharacterHpImg.fillAmount = currentFill;
        currentCharacterHPImg.fillAmount = readyFill;

    }
}