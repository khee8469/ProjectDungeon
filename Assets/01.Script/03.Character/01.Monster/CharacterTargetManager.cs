                             using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterTargetManager : MonoBehaviour
{
    public static CharacterTargetManager instance;
    [field : SerializeField] public Transform target { get; private set; }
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
        CharacterController[] character = FindObjectsOfType<CharacterController>();
        for (int i = 0; i < character.Length; i++)
        {
            if (character[i].name == "Dimension")
                dimesion = character[i].transform;
            else
                mirror = character[i].transform;
        }
    }
    public void OutCharacterType(PlayerController.Character character)
    {
        switch (character)
        {
            case PlayerController.Character.Mirror:
                target = dimesion;
                break;
            case PlayerController.Character.Dimension:
                target = mirror;
                break;
        }
    }
}
public partial class PlayerController
{
    CharacterTargetManager playerPosTargetManager;
    void SetData()
    {
        playerPosTargetManager = FindObjectOfType<CharacterTargetManager>();
        playerPosTargetManager?.OutCharacterType(Character.Dimension);
    }

    internal void SwapCharacter()
        => playerPosTargetManager?.OutCharacterType(curCharacter);
}
