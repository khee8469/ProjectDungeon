using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class MonsterDamageUI : MonoBehaviour
{
    [SerializeField] float speed;
    TextMeshProUGUI text;

    public void SetDamage(int dam, bool critical)
    {
        if (speed <= 1)
            speed = 1.5f;
        text = GetComponent<TextMeshProUGUI>();
        text.text = dam.ToString();
        StartCoroutine(DamageRoutine());
        if (critical)
            text.color = Color.red;
        else
            text.color = Color.blue;
    }
    IEnumerator DamageRoutine()
    {
        Color color = text.color;
        float value = 0;
        while (value < 1)
        {
            transform.forward = Camera.main.transform.forward;
            Vector3 pos = transform.position;

            value += Time.deltaTime * speed;

            pos -= transform.right * value;
            pos += transform.up * value;
            color.a -= value;
            transform.position = pos;
            text.color = color;
            yield return null;
        }
        Destroy(gameObject);
    }
}
