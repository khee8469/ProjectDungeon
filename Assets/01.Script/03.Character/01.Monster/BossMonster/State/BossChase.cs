using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BossChase : MonsterState
{
    [SerializeField] AudioClip[] clips;
    [SerializeField] Vector2 randomRange;
    [SerializeField] float phaseOneDistance;
    [SerializeField] float phaseTwoDistance;
    [SerializeField] float earthQuakeDistance;
    [SerializeField] float swingDistance;
    MonsterEnum.BaseState changeState;
    BossMonsterController con;
    public override void Enter()
    {
        Debug.Log("Chaseing");
        if (controller.target == null)
        {
            isTransition = true;
            return;
        }
        if(con == null)
            con = controller as BossMonsterController;

        searchRoadCo = RestartCoroutine(searchRoadCo, SearchRoad());
        audioCo = RestartCoroutine(audioCo, RandomSoundPlayRoutine());

        base.Enter();
        changeState = MonsterEnum.BaseState.END;
    }

    Coroutine searchRoadCo = null;
    IEnumerator SearchRoad()
    {
        while (true)
        {
            if (controller.IsDeath == false)
                StartMoveAgent();
            yield return new WaitForSeconds(0.2f);
        }
    }
    Coroutine audioCo;
    IEnumerator RandomSoundPlayRoutine()
    {
        float time;
        float min = Mathf.Min(randomRange.x, randomRange.y);
        float max = Math.Max(randomRange.x, randomRange.y);
        while (true)
        {
            time = UnityEngine.Random.Range(min, max);
            AudioClip clip = clips[UnityEngine.Random.Range(0, clips.Length)];
            if (clip != null)
            {
                controller.audio.clip = clip;
                controller.audio.Play();
            }
            yield return new WaitForSeconds(time);
        }
    }
    public override void EnterAnimation()
    {
        base.EnterAnimation();
        ChangeAnimation("Walk", 0.3f);
    }

    public override void Update()
    {
        base.Update();
        changeState = PhaseSkillCheck();
        if(con != null)
        {
            bool phaseStrenth = false;
            float strengthPer = con.currentStandardStrength / (float)con.strength[controller.Phase];
            if (controller.Phase == 0 )
            {
                if (strengthPer > 0.5f)
                    phaseStrenth = true;
            }
            else if (strengthPer > 0.3f)
                phaseStrenth = true;
            if(phaseStrenth)
            {
                if (changeState == MonsterEnum.BaseState.END && con.earthQuakeReady)
                    changeState = AtckCheck(earthQuakeDistance, MonsterEnum.BaseState.EarthQuake);
            }
        }
        if (changeState == MonsterEnum.BaseState.END)
            changeState = AtckCheck(swingDistance, MonsterEnum.BaseState.Swing);

        if (changeState != MonsterEnum.BaseState.END)
            isTransition = true;
    }

    MonsterEnum.BaseState PhaseSkillCheck()
    {
        float distance = controller.Phase > 0 ? phaseTwoDistance : phaseOneDistance;
        if (con != null)
        {
            if (controller.Phase == 0)
            {
                //if(con.razerReady)
                //{
                //    if (distance < Vector3.Distance(controller.transform.position, controller.target.target.position))
                //    {
                //        return MonsterEnum.BaseState.PhaseOne;
                //    }
                //}
            }
            else if(con.spinReady)
            {
                if (Vector3.Distance(controller.transform.position, controller.target.target.position) > distance)
                {
                    return MonsterEnum.BaseState.PhaseTwo;
                }
            }
        }
        return MonsterEnum.BaseState.END;
    }
    MonsterEnum.BaseState AtckCheck(float checkDistance, MonsterEnum.BaseState nextState)
    {
        if(controller.target == null)
            return MonsterEnum.BaseState.END;
        if (Vector3.Distance(controller.transform.position, controller.target.target.position) <= checkDistance)
            return nextState;
        else
            return MonsterEnum.BaseState.END;
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void ChangeState()
    {
        base.ChangeState();
        StopCoroutine(searchRoadCo);
        StopCoroutine(audioCo);

        if (controller.target == null)
            stateMachine.ChangeState(MonsterEnum.BaseState.Idle);
        else
            stateMachine.ChangeState(changeState);
    }

}