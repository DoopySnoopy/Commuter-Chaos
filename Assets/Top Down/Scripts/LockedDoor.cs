using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class LockedDoor : MonoBehaviour, InteriorIInteractable
{
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;

    public string msg = "Door is locked.";
    public float typingSpeed = 0.03f;

    private bool isTyping;
    private bool isDialogueActive;
    private bool playerInRange = false;

    public bool CanInteract()
    {
        return !string.IsNullOrEmpty(msg);
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.SetText(msg);
            isTyping = false;
        } else if (isDialogueActive) {
            EndDialogue();
        } else
        {
            StartDialogue();
        }
    }

    void Start()
    {
        isDialogueActive = false;
        isTyping = false;

        if (dialogueText != null)
        {
            dialogueText.SetText("");
        }

        if (dialogueBox != null)
        {
            dialogueBox.SetActive(false);
        }
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueBox.SetActive(true);
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.SetText("");

        foreach(char letter in msg)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueText.SetText("");
        dialogueBox.SetActive(false);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            if (isDialogueActive)
            {
                EndDialogue();
            }
        }
    }
}
