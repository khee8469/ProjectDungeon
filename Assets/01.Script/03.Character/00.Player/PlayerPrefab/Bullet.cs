using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] float speed;
    [SerializeField] LayerMask groundChecker;
    [SerializeField] GameObject explosiveBullet;


    //데미지 적용하려고
    /*private PlayerController playerController;
    private float damage;*/

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    public void SetPlayer(PlayerController playerController)
    {
        //this.playerController = playerController;
        //this.damage = playerController.damage;
    }

    private void OnTriggerEnter(Collider collider)
    {
        //if(true) // 충돌
        //{
            Debug.Log(1);
            GameObject gameObject = Instantiate(explosiveBullet, collider.transform.position, Quaternion.identity);
            Destroy(transform.gameObject);
            Destroy(gameObject, 3f);
        //}
    }
}
