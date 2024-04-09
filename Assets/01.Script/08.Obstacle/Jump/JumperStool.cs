using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class JumperStool : LimitObstacle
{
    [SerializeField]  Transform  _p2, dest;
    [SerializeField] float _duration;
    [SerializeField] float stopOver = 30;
    Vector3 _p1Pos;
    SwitchSelector switchSelector;
    private void Awake()
    {
        _p1Pos = transform.position;
        BoxCollider box = GetComponent<BoxCollider>();
        box.isTrigger = true;
        _p1Pos.y += box.size.y * 0.5f;
        if (_p2 != null)
            _p2.position = _p2.position + new Vector3(0, stopOver, 0);
    }
    public void SetSwitcher(SwitchSelector selector) => switchSelector = selector;
    protected override IEnumerator Effect(Collider target)
    {
        if (CheckLimit(target))
            yield break;
        if (dest == null)
        {
            Debug.LogError("Dest Ref is NULL");
            yield break;
        }
        float time = 0f;
        Vector3 p1Pos = _p1Pos;
        Vector3 offset = dest.GetComponent<BoxCollider>().center * 0.5f;
        Vector3 destPos = dest.transform.position + new Vector3(offset.x , 0 , offset.z);
        p1Pos.y  += (target.transform.localScale.y * 0.5f);
        destPos.y +=/* ((dest.GetComponent<BoxCollider>().size.y * 0.5f)+ */(target.GetComponent<CharacterController>().height) * 0.5f;
        IInputLimitable limit = target.GetComponent<IInputLimitable>();
        limit?.InputLimitEnter();
        switchSelector?.ReSetSwitch();
        while (true)
        {
            if (time > 1f)
                break;

            Vector3 p4 = Vector3.Lerp(p1Pos, _p2.position, time);
            Vector3 p5 = Vector3.Lerp(_p2.position, destPos, time);
            target.transform.position = Vector3.Lerp(p4, p5, time);

            time += Time.deltaTime / _duration;
            yield return null;
        }
        target.transform.position = destPos;
        limit?.InputLimitCancle();
        yield return new WaitForSeconds(0.2f);
        LimitControll limite = target.GetComponent<LimitControll>();
        if(limite != null)
            Destroy(limite);
    }
}
