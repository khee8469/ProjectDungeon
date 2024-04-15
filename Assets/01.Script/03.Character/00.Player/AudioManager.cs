using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public enum Sfx
    {
        MirrorNormalAttack, MirrorDash, MirrorSkill_1Creating, MirrorSkill_1Sound, MirrorSkill_1Destroy,
        MirrorSkill_2, MirrorSkill_2Destroy
            , DimensionNormalAttack, DimensionSkill_1Creating, DimensionSkill_1, DimensionSkill_2
    }

    //AudioSource bgmPlayer;
    //public AudioClip bgmClip;
    //public float bgmVolume;

    public int audioSourceLength;  // 오디오 소스 크기
    AudioSource[] sfxPlayers;  // 사운드 클립을 실행시킬 사운드소스 틀들
    public int curIndex;  // 최근 사용한 사운드소스 인덱스
    public AudioClip[] sfxClips;  // 사운드 클립들
    public float sfxVolume;  // 오디오 볼륨

    

    private void Awake()
    {
        AudioInit();
    }


    private void AudioInit()
    {
        /*//배경음 플레이어 초기화
        GameObject bgmObject = new GameObject("BgmPlayer");
        bgmObject.transform.parent = transform;
        bgmPlayer = bgmObject.AddComponent<AudioSource>();
        bgmPlayer.playOnAwake = false;
        bgmPlayer.loop = true;
        bgmPlayer.volume = bgmVolume;
        bgmPlayer.clip = bgmClip;*/

        //효과음 플레이어 초기화
        GameObject sfxObject = new GameObject("SfxPlayer");
        sfxObject.transform.parent = transform;
        sfxPlayers = new AudioSource[audioSourceLength];

        //배열크기만큼 오디오소스 생성
        for(int index = 0; index < sfxPlayers.Length; index++)
        {
            //sfxObject에 AudioSource를 추가하고, sfxPlayers[index]에 저장
            sfxPlayers[index] = sfxObject.AddComponent<AudioSource>();
            sfxPlayers[index].playOnAwake = false;
            sfxPlayers[index].volume = sfxVolume;
        }
    }

    /*public void PlayBgm(bool isPlay)
    {
        if (isPlay)
        {
            bgmPlayer.Play();
        }
        else
        {
            bgmPlayer.Stop();
        }
    }*/


    public void PlaySfx(Sfx sfx)
    {
        //AudioSource[] 크기만큼 확인
        for (int index = 0; index < sfxPlayers.Length; index++)
        {
            //사용가능한 인덱스 찾기
            int loopIndex = (index + curIndex) % sfxPlayers.Length;
            //사용중이면 다음 인덱스로
            if (sfxPlayers[loopIndex].isPlaying)
                continue;
            //사용중이 아니면 그 인덱스에서 넣고 실행
            curIndex = loopIndex;
            if(sfxClips[(int)sfx] != null)
                sfxPlayers[loopIndex].clip = sfxClips[(int)sfx];
            sfxPlayers[loopIndex].Play();
            

            break;
        }
    }
}
