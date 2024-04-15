using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class AccelStool : LimitObstacle
{
    public enum Direction { Left, Right, Up, Down}
    [SerializeField] float slideSpeed;
    [SerializeField] Direction dir;

    protected override IEnumerator Effect(Collider target)
    {
        //if(CheckLimit(target))
        //    yield break;
        if (target != null)
        {
            CompulsionMovement compuls = target.GetComponent<CompulsionMovement>();
            Vector3 targetPos = new Vector3(transform.position.x, target.transform.position.y, transform.position.z);
            target.transform.position = targetPos;
            if (compuls != null)
                compuls.RemoveComponent();
            IInputLimitable limit = target.GetComponent<IInputLimitable>();
            if (limit != null)
                limit.InputLimitEnter();
            compuls = target.AddComponent<CompulsionMovement>();
            Vector3 direction = Vector3.zero;
            switch (dir)
            {
                case Direction.Left:
                    direction = transform.right * -1;
                    break;
                case Direction.Right:
                    direction = transform.right;
                    break;
                case Direction.Up:
                    direction = transform.forward;
                    break;
                case Direction.Down:
                    direction = transform.forward * -1;
                    break;
            }
            compuls.SetDirection(direction , slideSpeed);
        }
        yield return null;
    }
}
