using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PushObj : MonoBehaviour
{
    [SerializeField] float moveTime;
    new BoxCollider collider;
    float speed;
    bool isMove;
    [SerializeField] GameObject moveObj;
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
            isMove = true;
            if (moveCo != null)
                StopCoroutine(moveCo);
            moveCo = StartCoroutine(MoveRoutine(dir));
        }
    }
    Coroutine moveCo = null;
    IEnumerator MoveRoutine(Vector3 dir)
    {
        float time = 0;
        Vector3 currentPos = moveObj.transform.position;
        while (time < moveTime)
        {
            moveObj.transform.Translate(dir * speed * Time.deltaTime);
            time += Time.deltaTime;
            yield return null;
        }
        float scale = (speed * moveTime);
        moveObj.transform.position = currentPos + (dir * scale);
        isMove = false;
    }



}
