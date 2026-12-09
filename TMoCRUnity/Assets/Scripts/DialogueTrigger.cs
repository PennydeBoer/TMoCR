using System;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public static event Action OnDialogueTrigger;
    void FixedUpdate()
    {
        if(Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            OnDialogueTrigger?.Invoke();
        }
    }
}

