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
            IInputLimitable limit = target.GetComponent<IInputLimitable>();
            if (limit != null)
                limit.InputLimitEnter();
            CompulsionMovement compuls = target.GetComponent<CompulsionMovement>();
            if (compuls != null)
                compuls.RemoveComponent();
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
