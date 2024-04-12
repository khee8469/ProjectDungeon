using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class LimitObstacle : MonoBehaviour
{
    new BoxCollider collider;
    Collider coll;
    float playerCollRadius;
    private void Start()
    {
        collider = GetComponent<BoxCollider>();
        collider.isTrigger = true;
    }
    protected Coroutine effectCo;
    Coroutine checkCo = null;
    protected bool CheckLimit(Collider target)
    {
        LimitControll limit = target.GetComponent<LimitControll>();
        if (limit != null)
            return true;
        target.AddComponent<LimitControll>();
        return false;
    }
    protected void DestroyLimit(Collider target)
    {
        LimitControll limit = target.GetComponent<LimitControll>();
        if (limit != null)
            Destroy(limit);
    }
    IEnumerator CheckRoutine()
    {
        //Vector2 currentPos = new Vector2(transform.position.x, transform.position.z);
        //Vector2 targetPos;
        float xSize = collider.size.x * transform.localScale.x;
        float zSize = collider.size.z * transform.localScale.z;
        while (true)
        {
            if (coll == null)
                break;

            if (gameObject.ColliderCheck(xSize, zSize, coll.transform.position, playerCollRadius))
                break;

            //targetPos = new Vector2(coll.transform.position.x, coll.transform.position.z);
            //if (Vector2.Distance(currentPos,targetPos) <= 0.2f)
            //{
            //    break;
            //}

            yield return new WaitForFixedUpdate();
        }

        TriggerStart();
    }
    void TriggerStart()
    {
        if (coll != null)
        {
            PlayerController player = coll.GetComponent<PlayerController>();
            if (player != null)
                effectCo = player.StartCoroutine(Effect(coll));
            //if (effectCo != null)
            //    StopCoroutine(effectCo);
            //effectCo = StartCoroutine(Effect(coll));
        }
    }
    protected abstract IEnumerator Effect(Collider target);

    void Cancel(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (checkCo != null)
                StopCoroutine(checkCo);
            coll = null;
        }
    }
    void Trigger(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            coll = other;
            CharacterController pc = other.GetComponentInChildren<CharacterController>();
            if (pc == null)
                return;
            playerCollRadius = pc.radius;
            if (checkCo != null)
                StopCoroutine(checkCo);
            checkCo = StartCoroutine(CheckRoutine());

            //if (effectCo != null)
            //    StopCoroutine(effectCo);
            //PlayerController player = coll.GetComponent < PlayerController >();
            //if(player != null)
            //    effectCo = player.StartCoroutine(Effect(coll));
        }
    }
    //private void OnCollisionEnter(Collision collision) => Trigger(collision.collider);
    private void OnTriggerEnter(Collider other) => Trigger(other);

    private void OnTriggerExit(Collider other) => Cancel(other);
    //private void OnCollisionExit(Collision collision) => Cancel(collision.collider);

}
