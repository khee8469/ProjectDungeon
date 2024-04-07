using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class DimensionSkill_1Bullet : MonoBehaviour
{
    //º¸°£¿ë
    [SerializeField] Vector3 lastPos;
    float lerpPos;

    [SerializeField] LayerMask monsterLayer;
    [SerializeField] float offset;

    void Start()
    {
        lastPos = transform.position + new Vector3(0, 1.5f, 0);
        StartCoroutine(UpNiddle());

    }


    private void OnTriggerEnter(Collider collider)
    {
        if(((1<<collider.gameObject.layer) & monsterLayer) !=0)
        {
            collider.transform.position = new Vector3(collider.transform.position.x, lastPos.y + offset, collider.transform.position.z);
        }
    }


    IEnumerator UpNiddle()
    {
        while (lerpPos<1)
        {
            lerpPos += Time.deltaTime;
            if(lerpPos > 1)
            {
                lerpPos = 1;
            }
            transform.position = Vector3.Lerp(transform.position, lastPos, lerpPos);

            yield return null;
        }
    }

}
