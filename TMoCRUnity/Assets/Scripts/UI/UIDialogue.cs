using System;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine;

public class UIDialogue : MonoBehaviour
{
    public static event Action OnDialogueFinished;
    [SerializeField] private TMP_Text dialogue;
    [SerializeField] private TMP_Text personSpeaking;
    [SerializeField] private float dialogueSpeed = 0.05f;
    private Page[] dialogues;
    private int pageCount = 2;
    private int dialogueCount;
    private bool isWriting = false;
    private Coroutine writeCoroutine;
    private string currentSentence;
    private void Start()
    {
        MemorySystem.OnChoiceMadePage += NewPage;
        DialogueTrigger.OnDialogueTrigger += WriteDialogue;
        dialogues = ReadJson.JsonPages.pages;
        WriteDialogue();
    }
    private void NewPage(int newPage)
    {
        Debug.Log("NewPage: " + newPage);
        pageCount = newPage;
        dialogueCount = 0;
        WriteDialogue();
    }
    private void WriteDialogue()
    { 
        if (isWriting)
        {
            StopCoroutine(writeCoroutine);
            dialogue.text = currentSentence;
            isWriting = false;
            return;
        }
        if (dialogueCount < dialogues[pageCount].dialogue.Length)
        {
            currentSentence = dialogues[pageCount].dialogue[dialogueCount];
            writeCoroutine = StartCoroutine(WriteSentence(currentSentence));
            personSpeaking.text = dialogues[pageCount].personSpeaking[dialogueCount];
            dialogueCount++;
            return;
        }
        if (CheckPageForChoice.SearchPages(pageCount)) OnDialogueFinished?.Invoke();
        else NewPage(pageCount + 1);
    }
    IEnumerator WriteSentence(string sentence)
    {
        isWriting = true;
        dialogue.text = "";
        foreach (char letter in sentence.ToCharArray())
        {
            dialogue.text += letter;
            yield return new WaitForSeconds(dialogueSpeed);
        }
        isWriting = false;
    }
}
