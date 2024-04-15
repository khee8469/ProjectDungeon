                             using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterTargetManager : MonoBehaviour
{
    public static CharacterTargetManager instance;
    [SerializeField] Transform targetPos;
    string targetName;
    GameObject saver;
    public Transform target 
    { 
        get
        {
            if(targetPos == null)
            {
                targetPos = FindTarget(saver);
            }
            return targetPos;
        }
        private set
        {
            targetPos = value;
        }
    }
    public Transform mirror;
    public Transform dimesion;

    private void Awake()
    {
        if (instance != null)
            Destroy(gameObject);
        else
            instance = this;
    }
    private void Start()
    {
        StartCoroutine(Finder());
    }
    IEnumerator Finder()
    {
        yield return new WaitForSeconds(0.5f);
        PlayerController[] character = FindObjectsOfType<PlayerController>();
        for (int i = 0; i < character.Length; i++)
        {
            if (character[i].name == "Dimension")
            {
                dimesion = character[i].transform;
                targetPos = dimesion;
            }
            else
            {
                mirror = character[i].transform;
                targetPos = mirror;
            }
        }
    }

    Transform FindTarget(GameObject obj)
    {
        PlayerController[] character = FindObjectsOfType<PlayerController>();
        for (int i = 0; i < character.Length; i++)
        {
            if (character[i].gameObject == obj)
                return character[i].transform;
        }
        return null;
    }
    public void SetTarget(GameObject obj)
    {
        saver = obj;
        target = obj.transform;
    }
}
public partial class PlayerController
{
    CharacterTargetManager playerPosTargetManager;
    void SetData()
    {
        playerPosTargetManager = FindObjectOfType<CharacterTargetManager>();
    }

    internal void SwapCharacter(GameObject controller)
        => playerPosTargetManager?.SetTarget(controller);
}
