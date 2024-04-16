using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIData : MonoBehaviour
{
    [SerializeField] PlayerController controller;
    public enum CharacterType
    {
        Mirror, Dimension,
    }
    public enum SkillType
    {
        Space, Q, E, Character
    }
    CharacterType currentCharacter;

    [SerializeField] Sprite mirrorIcon;
    [SerializeField] Sprite dimensionIcon;

    [SerializeField] Image currentCharacterIconImg;
    [SerializeField] Image readyCharacterIconImg;

    /*[SerializeField] Sprite mirrorQSkillIcon;
    [SerializeField] Sprite mirrorESkillIcon;

    [SerializeField] Sprite dimensionQSkillIcon;
    [SerializeField] Sprite dimensionESkillIcon;*/

    [SerializeField] Slider currentCharacterHPImg;
    [SerializeField] Slider readyCharacterHpImg;

    [SerializeField] Image[] currentCharacterTokenImg;
    public Image[] CurrentCharacterTokenImg { get { return currentCharacterTokenImg; } }

    [SerializeField] Image[] readyCharacterTokenImg;

    [SerializeField] Image bossHpImg;
    //[SerializeField] GameObject bossHPBar;
    [SerializeField] GameObject bossUI;

    /*[SerializeField] Image spaceIconImg;
    [SerializeField] Image qIconImg;
    [SerializeField] Image eIconImg;*/

    [SerializeField] Image charChangeCoolImg;
    public Image CharChangeCoolImg { get { return charChangeCoolImg; } }

    [SerializeField] Image spaceCoolImg;
    public Image SpaceCoolImg { get { return spaceCoolImg; } }

    [SerializeField] Image qCoolImg;
    public Image QCoolImg { get { return qCoolImg; } }

    [SerializeField] Image eCoolImg;
    public Image ECoolImg { get { return eCoolImg; } }

    [SerializeField] TextMeshProUGUI charCoolTxt;
    [SerializeField] TextMeshProUGUI spaceCoolTxt;
    [SerializeField] TextMeshProUGUI qCoolTxt;
    [SerializeField] TextMeshProUGUI eCoolTxt;

    [SerializeField] TextMeshProUGUI timeTxt;
    int minTime;
    float secTime;

    //플레이어 맞는 데미지 텍스트 출력
    [SerializeField] private TextMeshProUGUI damageTxt;
    public TextMeshProUGUI DamageTxt { get { return damageTxt; } }

    [SerializeField] Transform damageTxtStart;
    public Transform DamageTxtStart { get {  return damageTxtStart; } }

    [SerializeField] Transform damageTxtEnd;
    public Transform DamageTxtEnd { get { return damageTxtEnd; } }

    [SerializeField] Transform end;
    public Transform End { get { return end; } }

    [SerializeField] Transform die;
    public Transform Die { get { return die; } }

    [SerializeField] GameObject tuto1;
    [SerializeField] GameObject tuto2;
    [SerializeField] GameObject tuto3;
    [SerializeField] GameObject tuto4;


    public float CharacterHPPer { set { currentCharacterHPImg.value = value; } }
    //value = 현재/최대
    bool battleRoomState;
    public bool EnterBattleRoom
    {
        get
        {
            return battleRoomState;
        }
        set
        {
            //보스룸 진입시 변경
            battleRoomState = value;
            bossUI.SetActive(value);
        }
    }

    bool monsterBarActiveState;

    public float BossHPPer // 보스takedamage에서 불러서 사용
    {
        set
        {
            if (monsterBarActiveState == false)
                bossUI.SetActive(true);
            bossHpImg.fillAmount = value;
            if (value <= 0)
            {
                monsterBarActiveState = false;
                bossUI.SetActive(false);
            }
        }
    }

    //잡몹들은 체력바를 각각 가지고 빌보드ui사용 

    private void Start()
    {
        TutoStart(); //튜토시작

        controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        UpdateToken(readyCharacterTokenImg, 0);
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
            case SkillType.Character:
                skillCoolImg = charChangeCoolImg;
                text = charCoolTxt;
                break;
        }
        skillCoolImg.fillAmount = currentTime / maxTime;
        text.text = $"{(int)currentTime}";
    }

    /*public void SetTokenCount(CharacterType characterType, int tokenCount)
    {
        if (CharacterType.Dimension == characterType)
            UpdateToken(currentCharacterTokenImg, tokenCount);
        else
            UpdateToken(readyCharacterTokenImg, tokenCount);
    }*/

    public void UpdateToken(Image[] imgs, int count)
    {
        for (int i = 0; i < imgs.Length; i++)
        {
            //토큰 활성화여부
            bool state = i <= count-1 ? true : false;
            imgs[i].gameObject.SetActive(state);
        }
    }

    //케릭터 교체시 실행
    public void ChangeCharacter(CharacterType characterType)
    {
        float readyFill = readyCharacterHpImg.value;
        float currentFill = currentCharacterHPImg.value;
        currentCharacter = characterType;
        switch (characterType)
        {
            case CharacterType.Mirror:
                {
                    currentCharacterIconImg.sprite = mirrorIcon;
                    readyCharacterIconImg.sprite = dimensionIcon;
                    //토큰 비활성화
                    UpdateToken(currentCharacterTokenImg, 0);
                    UpdateToken(readyCharacterTokenImg, controller.DimensionCurStack);
                }
                break;
            case CharacterType.Dimension:
                {
                    currentCharacterIconImg.sprite = dimensionIcon;
                    readyCharacterIconImg.sprite = mirrorIcon;
                    //
                    UpdateToken(currentCharacterTokenImg, controller.DimensionCurStack);
                    UpdateToken(readyCharacterTokenImg, 0);
                }
                break;
        }
        readyCharacterHpImg.value = currentFill;
        currentCharacterHPImg.value = readyFill;
    }



    public void TutoStart()
    {
        tuto1.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
    public void tuto1NextPlay()
    {
        tuto2.gameObject.SetActive(true);
        tuto1.gameObject.SetActive(false);
    }
    public void tuto2NextPlay()
    {
        tuto3.gameObject.SetActive(true);
        tuto2.gameObject.SetActive(false);
    }
    public void tuto2PrePlay()
    {
        tuto1.gameObject.SetActive(true);
        tuto2.gameObject.SetActive(false);
    }

    public void tuto3NextPlay()
    {
        tuto4.gameObject.SetActive(true);
        tuto3.gameObject.SetActive(false);
    }
    public void tuto3PrePlay()
    {
        tuto2.gameObject.SetActive(true);
        tuto3.gameObject.SetActive(false);
    }
    public void tuto4PrePlay()
    {
        tuto3.gameObject.SetActive(true);
        tuto4.gameObject.SetActive(false);
    }
    public void tuto4Start()
    {
        tuto4.gameObject.SetActive(false);
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
    }

}