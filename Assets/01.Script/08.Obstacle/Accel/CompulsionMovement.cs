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
    void Update()
    {
        transform.Translate(direction * speed  * Time.deltaTime);
    }

    // ¸Þ·Õ // ³×
}
