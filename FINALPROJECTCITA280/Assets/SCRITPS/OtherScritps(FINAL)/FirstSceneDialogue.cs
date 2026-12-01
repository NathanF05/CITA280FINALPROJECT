using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnterGardenDialogue : MonoBehaviour
{
    [Serializable]
    public struct DialogueLine
    {
        public string speaker;
        [TextArea(2, 4)] public string text;
    }

    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text bodyText;
    [SerializeField] private TMP_Text nextButton;

    [Header("Controls")]
    [SerializeField] private bool allowKeyboardAdvance = true;

    [Header("Dialogue Sequences")]
    [SerializeField] private List<DialogueLine> introLines = new List<DialogueLine>();

    public GameObject Grandma;
    public GameObject Rashaunda;

    [Header("Behavior")]
    [SerializeField] private bool playIntroOnStart = true;

    private readonly Queue<DialogueLine> currentQueue = new Queue<DialogueLine>();
    private Action onSequenceComplete;

    public bool IsDialogueOpen => dialoguePanel != null && dialoguePanel.activeSelf;

    private void Awake()
    {
        if (introLines.Count == 0)
        {
            PopulateDefaultScript();
        }

        SetDialogueControlsActive(false);
    }

    private void Start()
    {
        if (playIntroOnStart)
        {
            PlayIntro();
        }
        else
        {
            SetDialogueControlsActive(false);
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
    }

    private void Update()
    {
        if (!allowKeyboardAdvance || !IsDialogueOpen) return;

        if (Input.GetButtonDown("Cancel"))
        {
            DisplayNextLine();
        }
    }

    public void PlayIntro(Action onComplete = null)
    {
        StartDialogue(introLines, () =>
        {
            onComplete?.Invoke();
        });
    }

    public void StartDialogue(List<DialogueLine> lines, Action onComplete = null)
    {
        if (lines == null || lines.Count == 0)
        {
            SetDialogueControlsActive(false);
            onComplete?.Invoke();
            return;
        }

        currentQueue.Clear();
        foreach (DialogueLine line in lines)
        {
            currentQueue.Enqueue(line);
        }

        onSequenceComplete = onComplete;
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        SetDialogueControlsActive(true);
        DisplayNextLine();
    }

    public void DisplayNextLine()
    {
        if (currentQueue.Count == 0)
        {
            EndDialogue();
            SceneManager.LoadScene("EnteringGardenDialogue");
            return;
        }

        DialogueLine line = currentQueue.Dequeue();
        DisplayLine(line);

    }

    public void SkipSequence()
    {
        currentQueue.Clear();
        EndDialogue();
    }

    private void EndDialogue()
    {
        SetDialogueControlsActive(false);
        if (dialoguePanel != null) dialoguePanel.SetActive(false);

        Grandma.SetActive(false);
        Rashaunda.SetActive(false);

        Action callback = onSequenceComplete;
        onSequenceComplete = null;
        callback?.Invoke();
    }

    private void SetDialogueControlsActive(bool isActive)
    {
        if (speakerText != null) speakerText.gameObject.SetActive(isActive);
        if (bodyText != null) bodyText.gameObject.SetActive(isActive);
        if (bodyText != null) nextButton.gameObject.SetActive(isActive);
    }

    [ContextMenu("Reset to Script Lines")]
    public void PopulateDefaultScript()
    {
        introLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Well, look who finally made it! Come on over here, baby!" },
            new DialogueLine { speaker = "Rashaunda", text = "Hi, Grandma! What are you doing outside?" },
            new DialogueLine { speaker = "Grandma", text = "Just enjoying this pretty afternoon. You arrived just in time. I got a little something I want to teach you!" },
            new DialogueLine { speaker = "Rashaunda", text = "I think Mama told me about you wanting to show me how to cook something? What's it called?" },
            new DialogueLine { speaker = "Grandma", text = "That’s right, ladybug! We’re going to be making some good old Okra gumbo!" },
            new DialogueLine { speaker = "Rashaunda", text = "Is this the one you always make? " },
            new DialogueLine { speaker = "Grandma", text = "The very same! It’s been in this family for a long time. There's nothing quite like a good pot of homemade okra gumbo." },
            new DialogueLine { speaker = "Rashaunda", text = "So how are we making it? Do you have a recipe written down somewhere?" },
            new DialogueLine { speaker = "Grandma", text = "(Chuckles) Baby, I don’t have a recipe for you to find. It’s all up here in my head!" },
            new DialogueLine { speaker = "Rashaunda", text = "So how am I supposed to know how much of everything to put in? " },
            new DialogueLine { speaker = "Grandma", text = "Well, that’s what I’m here for, sugar! Cooking isn’t always about measuring every little thing. You have to learn to look, taste, and feel as you go." },
            new DialogueLine { speaker = "Rashaunda", text = "I think I can do that!" },
            new DialogueLine { speaker = "Grandma", text = "I know you can, Ladybug! Now, before we get started, let’s get on down to the garden and see what we can gather." },

        };
    }

    void DisplayLine(DialogueLine line)
    {
        if (line.speaker == "Grandma")
        {
            Grandma.SetActive(true);
            Rashaunda.SetActive(false);
        }
        else if (line.speaker == "Rashaunda")
        {
            Grandma.SetActive(false);
            Rashaunda.SetActive(true);
        }
        speakerText.text = line.speaker;
        bodyText.text = line.text;
    }

}
