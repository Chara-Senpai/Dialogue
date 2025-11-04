using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEditor;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComp;
    public string[] dialogue;
    public float typespeed;

    private int index;
    void Start()
    {
        textComp.text = string.Empty;
        DialogueStart();
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            if (textComp.text == dialogue[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComp.text = dialogue[index];
            }
        }
    }

    void DialogueStart()
    {
        index = 0;
        StartCoroutine(LineType());
    }

    IEnumerator LineType()
    {
        foreach (char c in dialogue[index].ToCharArray())
        {
            textComp.text += c;
            yield return new WaitForSeconds(typespeed);
        }
    }

    void NextLine()
    {
        if(index < dialogue.Length - 1)
        {
            index++;
            textComp.text = string.Empty;
            StartCoroutine (LineType());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
       
