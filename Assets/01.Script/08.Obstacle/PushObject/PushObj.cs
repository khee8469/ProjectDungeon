using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.UIElements;

public class PushObj : MonoBehaviour
{
    [SerializeField] LayerMask stopLayer;
    [SerializeField] float moveTime;
    new BoxCollider collider;
    float speed;
    bool isMove;
    private void Awake()
    {
        collider = GetComponent<BoxCollider>();
        speed = collider.size.z / moveTime;
        isMove = false;
    }

    Vector3 Direction(Transform targetTransform)
    {
        Vector3 direct = transform.position - targetTransform.position;
        Vector3 answard = Vector3.zero;

        if(Mathf.Abs(direct.x) < Mathf.Abs(direct.z))
            answard.z = direct.z > 0 ? 1 : -1; 
        else
            answard.x = direct.x > 0 ? 1 : -1;

        return answard;
    }

    

    private void OnTriggerEnter(Collider other)
    {
        OnCheck(other);
    }
    private void OnCollisionEnter(Collision collision)
    {
        OnCheck(collision.collider);
    }
    void OnCheck(Collider other)
    {
        if (isMove)
            return;

        if (other.CompareTag("Player"))
        {
            Vector3 dir = Direction(other.transform);
            if (MovePossibleCheck(dir) == false)
                return;
            if (moveCo != null)
                StopCoroutine(moveCo);
            moveCo = StartCoroutine(MoveRoutine(dir));
        }
    }
    Coroutine moveCo = null;
    IEnumerator MoveRoutine(Vector3 dir)
    {
        Vector3 currentPos = transform.position;
        float size = ObjSize(transform.localScale);
        float time = 0;
        isMove = true;

        while (time < moveTime)
        {
            transform.Translate(dir * speed * Time.deltaTime * size);
            time += Time.deltaTime;
            yield return null;
        }
        float scale = (speed * moveTime * size);
        transform.position = currentPos + (dir * scale);
        isMove = false;
    }
    bool MovePossibleCheck(Vector3 dir )
    {
        float radius = transform.localScale.x > transform.localScale.z ? transform.localScale.x : transform.localScale.z;
        Collider[] colls = Physics.OverlapSphere(transform.position + dir, radius, stopLayer);
        if (colls != null)
        {
            if (colls.Length > 0)
            {
                return false;
            }
        }

        return true;
    }
    float ObjSize(Vector3 size)
    {
        if (size.x != 0)
            return size.x;
        else
            return size.z;
    }


}
