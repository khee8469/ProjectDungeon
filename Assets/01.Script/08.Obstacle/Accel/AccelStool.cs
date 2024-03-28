using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AccelStool : LimitObstacle
{
    [SerializeField] float slideSpeed;
    [SerializeField] Vector3 moveDir;

    protected override IEnumerator Effect(Collider target)
    {
        while (true)
        {
            target.transform.Translate(moveDir.normalized * (slideSpeed * Time.deltaTime) );
            yield return null;
        }
    }
}
