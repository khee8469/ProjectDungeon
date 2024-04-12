using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BattleRoom : MonoBehaviour
{
    public bool IsClear { get; private set; }
    public bool IsClose { get; private set; }

    public GameObject[] walls;
    public MonsterController[] monsters;
    BoxCollider boxCollider;
    int count;
    public int Count
    {
        get
        {
            return count;
        }
        set
        {
            count = value;
            if(count <= 0)
            {
                OnClearBattleRoom();
                Destroy(gameObject);
            }
        }
    }
    void OnClearBattleRoom()
    {
        if (count <= 0)
        {
            IsClose = false;
            IsClear = true;
            OnOperationWall(false);
        }
    }
    // Start is called before the first frame update
    void Awake()
    {
        IsClose = IsClear = false;
        boxCollider = GetComponent<BoxCollider>();
    }
       
    private void OnTriggerEnter(Collider other) => OnChecked(other);
    private void OnCollisionEnter(Collision collision) => OnChecked(collision.collider);

    void OnChecked(Collider collider)
    {
        if (IsClose || IsClear)
            return;
        if (collider.CompareTag("Player"))
        {
            OnOperationWall(true);
            OnOperationMonster(collider);
            Destroy(boxCollider);
        }
    }
    void OnOperationMonster(Collider collider) => StartCoroutine(SetMonsterDest(collider));
    IEnumerator SetMonsterDest(Collider collider)
    {
        for (int i = 0; i < monsters.Length; i++)
        {
            if (monsters[i] == null)
                continue;
            MonsterController monster = monsters[i].GetComponent<MonsterController>();
            if (monster == null)
                continue;
            monster.SetTarget(collider.transform, this);
            count++;
            yield return new WaitForSecondsRealtime(0.02f);
        }
    }
    void OnOperationWall(bool state)
    {
        IsClose = true;
        for (int i = 0; i < walls.Length; i++)
        {
            if (walls[i] == null)
                continue;
            walls[i].SetActive(state);
        }
    }
    public void SetOn(Collider collider)
        => OnChecked(collider);
}
