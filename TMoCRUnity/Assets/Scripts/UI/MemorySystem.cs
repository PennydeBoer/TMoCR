using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MemorySystem : MonoBehaviour
{
    public static event Action<int> OnChoiceMadePage;
    [SerializeField] private GameObject choiceAButton;
    [SerializeField] private GameObject choiceBButton;
    [SerializeField] private TMP_Text choiceA;
    [SerializeField] private TMP_Text choiceB;
    private int choiceCounter = 0;
    private Choice[] choices;
    private bool choiceC = false;
    private string choiceCText;

    void Start()
    {
        choices = ReadJson.JsonChoices.choices;
        choiceCText = "Go back with Michael and Jane to their house and take Melissa with you";
        WriteChoice();
        UIDialogue.OnDialogueFinished += () => { choiceAButton.SetActive(true); choiceBButton.SetActive(true); };
        MemorySystemTriggerTest.OnTriggerEnter += OnChoiceMade;
    }

    private void OnChoiceMade(int choice)
    {
        if (choice == 0)
        {
            OnChoiceMadePage?.Invoke(choices[choiceCounter].resultPageA);
            Debug.Log(choices[choiceCounter].resultPageA);
            choiceCounter = choices[choiceCounter].resultA;
        }
        else if (choice == 1)
        {
            OnChoiceMadePage?.Invoke(choices[choiceCounter].resultPageB);
            choiceCounter = choices[choiceCounter].resultB;
        }
        else
        {
            Debug.Log("Limit Error");
        }
        WriteChoice();
    }
    private void WriteChoice()
    {
        if (choiceCounter == 47)
        {
            choiceAButton.SetActive(false);
            choiceAButton.SetActive(false);
            return;
        }
        choiceA.text = choices[choiceCounter].choiceA;
        choiceB.text = choices[choiceCounter].choiceB;
        if (choiceCounter == 44)
        {
            choiceC = true;
        }
        choiceAButton.SetActive(false);
        choiceBButton.SetActive(false);
    }
}
