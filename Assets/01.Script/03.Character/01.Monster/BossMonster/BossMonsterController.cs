using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using static MonsterEnum;

public class BossMonsterController : MonsterController,IDamagable
{
    [SerializeField] PlayerController controller;
    [SerializeField] AudioClip dieSoundClip;
    [SerializeField] AudioClip walkClip;
    SphereCollider[] colls;
    Component[] attackObj = new Component[2];
    [SerializeField] BossBackWalk back;
    [SerializeField] BossHit hit;
    [SerializeField] BossChase chase;
    [SerializeField] BossIdle idle;
    [SerializeField] BossDie death;
    [SerializeField] BossMonsterAtckSwing swing;
    [SerializeField] BossMonsterAtckSpin two;
    [SerializeField] BossMonsterAtckRazer one;
    [SerializeField] BossMonsterAtckEarthQuake earthQuake;
    [field: SerializeField] public Transform leftArm { get; private set; }
    [field: SerializeField] public Transform rightArm { get; private set; }
    [field: SerializeField] public Transform mouth { get; private set; }
    [SerializeField] new ulong MaxHp;
    UIData ui;

    float stackTime;
    float clearTime;
    bool stackState;
    //기준 강인도
    [field: SerializeField] public int[] strength { get; private set; }
    //현재 강인도
    [field : SerializeField] public float currentStandardStrength { get; private set; }
    //초기화 강인도
    [SerializeField] int[] defaultStrength;
    [SerializeField] float spinCoolTime;
    [SerializeField] float razerCoolTime;
    [SerializeField] float earthQuakeCoolTime;
    public bool razerReady { get; private set; }
    public bool spinReady { get; private set; }
    public bool earthQuakeReady { get; private set; }

    public IEnumerator RazerCoolTime()
    {
        razerReady = false;
        yield return new WaitForSeconds(razerCoolTime);
        razerReady = true;
    }
    public IEnumerator SpinCoolTime()
    {
        spinReady = false;
        yield return new WaitForSeconds(spinCoolTime);
        spinReady = true;
    }
    public IEnumerator EarthCoolTime()
    {
        earthQuakeReady = false;
        yield return new WaitForSeconds(earthQuakeCoolTime);
        earthQuakeReady = true;
    }
    protected override void Start()
    {
        controller = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        colls = GetComponentsInChildren<SphereCollider>();
        earthQuakeReady = true;
        spinReady = true;
        razerReady = true;
        for (int i = 0; i < colls.Length; i++)
        {
            Destroy(colls[i]);
        }
        if (anim == null)
            anim = GetComponentInChildren<Animator>();
        base.Start();
        fsm.ChangeState(MonsterEnum.BaseState.Hit);
        hp = this.MaxHp;
        Phase = 0;
        ui = FindAnyObjectByType<UIData>();
        clearTime = 5;
    }
    protected override void AddState()
    {
        SetState(MonsterEnum.BaseState.Hit, hit);
        SetState(MonsterEnum.BaseState.BackWalk, back);

        SetState(MonsterEnum.BaseState.Chase, chase);
        SetState(MonsterEnum.BaseState.Idle, idle);
        SetState(MonsterEnum.BaseState.Swing, swing);
        SetState(MonsterEnum.BaseState.PhaseTwo, two);
        SetState(MonsterEnum.BaseState.PhaseOne, one);
        SetState(MonsterEnum.BaseState.EarthQuake, earthQuake);
    }

    public override void Attack()
        => fsm.Attack();
    public void LeftHandColl(bool state)
        => attackObj[0].gameObject.SetActive(state);
    public void RightHandColl(bool state)
        => attackObj[1].gameObject.SetActive(state);
    public void DieSoundClip()
    {
        audio.PlayOneShot(dieSoundClip);

    }
    protected override void Update()
    {
        base.Update();
        EndureStack();
    }

    protected void FixedUpdate()
    {
        if (isAtck)
            isAtck = false;
        fsm.FixedUpdate();
    }

    public override void SetTarget(BattleRoom _battleRoom)
    {
        base.SetTarget( _battleRoom);
        razerReady = false;
        StartCoroutine(RazerCoolTime());
    }
    public void WalkSound()
        => audio.PlayOneShot(walkClip);
    bool isAtck = false;

    public override void TakeDamage(ulong damage, int _strength)
    {
        if (target == null || battleRoom == null)
            return;
        if (IsDeath)
            return;
        if (isAtck)
            return;
        else
            isAtck = true;
        ulong beforeHp = hp;
        hp -= damage;
        PhaseCheck();
        SetDamageUI((int)damage);
        ui.BossHPPer = (hp / (float)MaxHp);

        if (hp == 0 || beforeHp < hp)
        {
            ui.BossHPPer = 0;
            anim.CrossFade("Death", 0.2f);
            RemoveTime = 5;
            IsDeath = true;

            //승리 ui
            controller.UIData.End.gameObject.SetActive(true);
        }
        else if (CalculrateStrength(_strength))
        {
            fsm.ChangeState(MonsterEnum.BaseState.Hit);
            currentStandardStrength = 0;
        }
    }
    bool CalculrateStrength(float strDmg)
    {
        if (stackState == false)
            stackState = true;
        currentStandardStrength += (strDmg - ((strDmg * strength[Phase]) * 0.01f));
        if (currentStandardStrength >= strength[Phase])
            return true;
        //if(strength[Phase] < 100)
        //    strength[Phase] += 10;
        return false;
    }
    void PhaseCheck()
    {
        if (Phase == 0)
        {
            if (MaxHp * 0.5f >= hp)
            {
                Phase = 1;
                currentStandardStrength = defaultStrength[Phase];
            }
        }
    }
    void EndureStack()
    {
        if (stackState)
        {
            stackTime += Time.deltaTime;
            if (stackTime >= clearTime)
            {
                stackTime = 0;
                //strength[Phase] = defaultStrength[Phase];
                currentStandardStrength = defaultStrength[Phase];
                stackState = false;
            }
        }
    }
    [SerializeField] float drawLineValue;
    [SerializeField] Vector3 atckScale;
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(mouth.position, mouth.position + -mouth.right * 10);
        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position + new Vector3(0, 0.5f, 0), transform.position + transform.forward * 10);
        Gizmos.color = Color.black;
        Gizmos.DrawWireCube(leftArm.position, atckScale);
        Gizmos.DrawWireCube(rightArm.position, atckScale);
    }
    protected override void ReadData()
    {
    }
}
