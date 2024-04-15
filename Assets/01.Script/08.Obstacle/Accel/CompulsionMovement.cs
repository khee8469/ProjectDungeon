using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CompulsionMovement : MonoBehaviour
{
    Vector3 direction;
    float speed;
    public void SetDirection(Vector3 direc, float moveSpeed)
    {
        direction = direc;
        speed = moveSpeed;
    }
    void FixedUpdate()
    {
        transform.Translate(direction * speed * 0.0167f,Space.World);
    }
    public void RemoveComponent()
    {
        CompulsionMovement compulsion = GetComponent<CompulsionMovement>();
        if (compulsion != null)
        {
            IInputLimitable limit = GetComponent<IInputLimitable>();
            if (limit != null)
                limit.InputLimitCancle();
            Destroy(compulsion);
        }
    }

    // ¸Þ·Õ // ³×
}
