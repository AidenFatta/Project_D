using System.Collections;
using TMPro;
using UnityEngine;

public class NPCBehavior : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;
    public GameObject dialogueBox;
    public TMP_Text dialogueText, nameText;

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    private bool isPaused = false;
    private PlayerController playerController;
    private InteractionDetector interactionDetector;

    private void Awake()
    {
        playerController = UnityEngine.Object.FindAnyObjectByType<PlayerController>();
        interactionDetector = UnityEngine.Object.FindAnyObjectByType<InteractionDetector>();
    }

    private void OnEnable()
    {
        playerController.onPause += TogglePause;
        interactionDetector.leftInteractionZone += EndDialogue;
    }

    private void OnDisable()
    {
        playerController.onPause -= TogglePause;
        interactionDetector.leftInteractionZone -= EndDialogue;
    }

    private void TogglePause()
    {
        if(isPaused)
        {
            isPaused = false;
            if (isDialogueActive) dialogueBox.SetActive(true);       
            Time.timeScale = 1f;
        }
        else
        {
            isPaused = true;
            dialogueBox.SetActive(false);
            Time.timeScale = 0f;
        }
    }

    public bool canInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (dialogueData == null)
        {
            return;
        }

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
        
    }

    void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;
        dialogueBox.SetActive(true);

        nameText.text = dialogueData.npcName;
        
        StartCoroutine(TypeDialogue());
    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = dialogueData.dialogueLines[dialogueIndex];
            isTyping = false;
        }
        else if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeDialogue());
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueBox.SetActive(false);
        dialogueText.text = "";
    }

    IEnumerator TypeDialogue()
    {
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        isTyping = false;
        if (dialogueData.autoProgressLines.Length > dialogueIndex)
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }
}
