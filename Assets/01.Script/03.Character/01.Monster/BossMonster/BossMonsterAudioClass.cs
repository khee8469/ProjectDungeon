using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossMonsterAudioClass : MonoBehaviour
{
    BossMonsterController controller;
    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponentInParent<BossMonsterController>();
    }
    public void Audio()
        => controller.StartAudio();
    public void DieSoundClip()
        => controller.DieSoundClip();

    public void WalkSoundClip()
        => controller.WalkSound();
}
