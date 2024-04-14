using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UltMirrorBall : MonoBehaviour
{
    [SerializeField] float speed;

    [SerializeField] LayerMask groundChecker;
    //효과
    [SerializeField] GameObject hitEffect;
    [SerializeField] GameObject flashEffect;
    //생성될 프리팹
    [SerializeField] GameObject createBullet;

    Vector3 startPos;
    Vector3 offset;



    private void Start()
    {
        speed = 10;
        groundChecker = (1 << LayerMask.NameToLayer("Ground"));

        startPos = transform.position;
        offset = new Vector3(0, 1, 0);
        //flashEffect 생성
        if (flashEffect != null)
        {
            GameObject flashInstance = Instantiate(flashEffect, startPos, Quaternion.identity);

            Destroy(flashInstance, 1f);
        }

        StartCoroutine(Timer());
    }


    IEnumerator Timer()
    {
        yield return new WaitForSeconds(0.5f);
        RaycastHit hit;
        Physics.Raycast(transform.position, Vector2.down, out hit, 10f, groundChecker);
        //어브젝트 생성
        GameObject gameObject = Instantiate(createBullet, hit.point + offset, Quaternion.identity);
        //생성이펙트효과
        GameObject hitInstance = Instantiate(hitEffect, hit.point + offset, Quaternion.identity);
        Destroy(transform.gameObject);
        Destroy(hitInstance, 1f);
    }
}