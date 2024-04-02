using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AccelStool : LimitObstacle
{
    [SerializeField] float slideSpeed;

    protected override IEnumerator Effect(Collider target)
    {
        if(CheckLimit(target))
            yield break;
        if (target != null)
        {
            CompulsionMovement compuls = target.AddComponent<CompulsionMovement>();
            var dir = Vector3.forward;
            Vector3 direction = target.transform.position + transform.TransformDirection(-dir);
            compuls.SetDirection(direction , slideSpeed);
        }
        DestroyLimit(target);
        yield return null;
    }
}
