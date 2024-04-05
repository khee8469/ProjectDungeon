using ExitGames.Client.Photon;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class MirrorBullet : Bullet, IDamagable
{
    [SerializeField] PlayerController controller;
    //플레이어의 공격감지
    [SerializeField] LayerMask bulletLayer;
    [SerializeField] LayerMask monsterLayer;

    int hp;

    private void Start()
    {
        hp = 3;
        controller = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        Destroy(gameObject, controller.skill_1Duration);
    }

    Collider[] colliders = new Collider[3];
    //감지해서 적한테 발사
    private void OnTriggerEnter(Collider collider)
    {
        if(((1<<collider.gameObject.layer) & bulletLayer) != 0)
        {
            //총알 정보저장
            GameObject gameObject = collider.gameObject;
            //거울이 생성되는 총알에 반응 안하게 레이어 교체
            gameObject.layer = 0;
            
            //범위안의 적이있는지 확인
            int size = Physics.OverlapSphereNonAlloc(transform.position, controller.skill_1AreaRange, colliders, monsterLayer);
            for (int i = 0; i < size; i++)
            {
                //몬스터방향으로 총알 생성
                Vector3 bulletDir = (colliders[i].transform.position - transform.position).normalized;
                GameObject reflect = Instantiate(gameObject, transform.position, Quaternion.LookRotation(bulletDir));




            }

            
            // 반사된 총알의 데미지를 1.2배로 조정
            

            //총알 삭제
            Destroy(gameObject, 0.5f);
            //거울 체력 감소
            TakeDamage(1);
        }
    }


    public void TakeDamage(int damage)
    {
        hp -= damage;
        //Debug.Log(hp);
        if (hp == 0)
        {
            Destroy(transform.gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, controller.skill_1Range);
    }
}
