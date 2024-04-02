using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class LimitObstacle : MonoBehaviour
{
    new BoxCollider collider;
    Collider coll;
    float playerCollRadius;
    private void Start()
    {
        collider = GetComponent<BoxCollider>();
    }
    protected Coroutine effectCo;
    Coroutine checkCo = null;
    IEnumerator CheckRoutine()
    {
        bool isCheck;
        while (true)
        {
            if (coll == null)
                break;
            isCheck = gameObject.ColliderCheck(collider.size.x, collider.size.z, coll.transform.position, playerCollRadius);
            if (isCheck)
                break;

            yield return new WaitForFixedUpdate();
        }
        TriggerStart();
    }
    void TriggerStart()
    {
        if (coll != null)
        {
            if (effectCo != null)
                StopCoroutine(effectCo);
            effectCo = StartCoroutine(Effect(coll));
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
            CapsuleCollider playerColl = other.GetComponentInChildren<CapsuleCollider>();
            if (playerColl == null)
                return;
            playerCollRadius = playerColl.radius;
            if (checkCo != null)
                StopCoroutine(checkCo);
            checkCo = StartCoroutine(CheckRoutine());
        }
    }
    private void OnCollisionEnter(Collision collision) => Trigger(collision.collider);
    private void OnTriggerEnter(Collider other) => Trigger(other);

    private void OnTriggerExit(Collider other) => Cancel(other);
    private void OnCollisionExit(Collision collision) => Cancel(collision.collider);

}
