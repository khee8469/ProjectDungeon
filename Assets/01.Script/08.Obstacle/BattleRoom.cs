using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class BattleRoom : MonoBehaviour
{
    public bool IsClear { get; private set; }
    public bool IsClose { get; private set; }

    public GameObject[] walls;
    public MonsterController[] monsters;
    BoxCollider boxCollider;
    List<MonsterController> controllers;
    UIData uIData;
    int count;
    public void RemoveCount(MonsterController controller)
    {
        controllers.Remove(null);
        if (controller == null)
            return;
        if(controllers.Contains(controller))
        {
            controllers.Remove(controller);
            Debug.Log($"Monster Count : {controllers.Count}");
            if (controllers.Count < 1)
            {
                count = 0;
                OnClearBattleRoom();
                if(uIData != null)
                    uIData.EnterBattleRoom = false;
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
    private void Start()
    {
        uIData = FindObjectOfType<UIData>();
    }

    private void OnTriggerEnter(Collider other) => OnChecked(other.transform);
    private void OnCollisionEnter(Collision collision) => OnChecked(collision.transform);

    void OnChecked(Transform transform)
    {
        if (IsClose || IsClear)
            return;
        if (transform.CompareTag("Player"))
        {
            OnOperationWall(true);
            OnOperationMonster(transform);
            Destroy(boxCollider);
        }
    }
    void OnOperationMonster(Transform transform) => StartCoroutine(SetMonsterDest(transform));
    IEnumerator SetMonsterDest(Transform transform)
    {
        controllers = new List<MonsterController>();
        for (int i = 0; i < monsters.Length; i++)
            if (monsters[i] != null)
                controllers.Add(monsters[i]);
        if(controllers.Count == 1)
        {
            if (controllers[0].name=="BossMonster")
            {
                uIData.EnterBattleRoom = true;
            }
        }
        for (int i = 0; i < monsters.Length; i++)
        {
            if (monsters[i] == null)
                continue;
            MonsterController monster = monsters[i].GetComponent<MonsterController>();
            if (monster == null)
                continue;
            monster.SetTarget(this);
            count++;
            yield return new WaitForSecondsRealtime(0.02f);
        }
        //uIData.EnterBattleRoom = true;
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
    public void SetOn(Transform collider)
        => OnChecked(collider);
}
