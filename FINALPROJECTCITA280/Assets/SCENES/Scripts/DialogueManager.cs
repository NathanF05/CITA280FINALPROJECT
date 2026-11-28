using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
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
    [SerializeField] private Button nextButton;
    [SerializeField] private Button skipButton;

    [Header("Controls")]
    [SerializeField] private bool allowKeyboardAdvance = true;

    [Header("Dialogue Sequences")]
    [SerializeField] private List<DialogueLine> introLines = new List<DialogueLine>();
    [SerializeField] private List<DialogueLine> successLines = new List<DialogueLine>();
    [SerializeField] private List<DialogueLine> failureLines = new List<DialogueLine>();

    [Header("Behavior")]
    [SerializeField] private bool playIntroOnStart = true;

    private readonly Queue<DialogueLine> currentQueue = new Queue<DialogueLine>();
    private Action onSequenceComplete;

    public bool IsDialogueOpen => dialoguePanel != null && dialoguePanel.activeSelf;

    private void Awake()
    {
        if (introLines.Count == 0 && successLines.Count == 0 && failureLines.Count == 0)
        {
            PopulateDefaultScript();
        }

        if (nextButton != null)
        {
            nextButton.onClick.RemoveListener(DisplayNextLine);
            nextButton.onClick.AddListener(DisplayNextLine);
        }

        if (skipButton != null)
        {
            skipButton.onClick.RemoveListener(SkipSequence);
            skipButton.onClick.AddListener(SkipSequence);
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

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            DisplayNextLine();
        }
    }

    public void PlayIntro(Action onComplete = null) => StartDialogue(introLines, onComplete);
    public void PlaySuccess(Action onComplete = null) => StartDialogue(successLines, onComplete);
    public void PlayFailure(Action onComplete = null) => StartDialogue(failureLines, onComplete);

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
            return;
        }

        DialogueLine line = currentQueue.Dequeue();
        if (speakerText != null) speakerText.text = line.speaker;
        if (bodyText != null) bodyText.text = line.text;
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
        Action callback = onSequenceComplete;
        onSequenceComplete = null;
        callback?.Invoke();
    }

    private void SetDialogueControlsActive(bool isActive)
    {
        if (speakerText != null) speakerText.gameObject.SetActive(isActive);
        if (bodyText != null) bodyText.gameObject.SetActive(isActive);
        if (nextButton != null) nextButton.gameObject.SetActive(isActive);
        if (skipButton != null) skipButton.gameObject.SetActive(isActive);
    }

    [ContextMenu("Reset to Script Lines")]
    public void PopulateDefaultScript()
    {
        introLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Now, we’re getting to the good part. Let’s bring all those ingredients together." },
            new DialogueLine { speaker = "Rashaunda", text = "What’s next?" },
            new DialogueLine { speaker = "Grandma", text = "First, we’ll add our tomato sauce and turkey broth. That’s gonna give our soup its rich color and bring everything together." },
            new DialogueLine { speaker = "Rashaunda", text = "It looks like we’re making a lot of soup." },
            new DialogueLine { speaker = "Grandma", text = "(Laughs) Well, you know we’ll have plenty to go around." },
            new DialogueLine { speaker = "Rashaunda", text = "So, what do we got for seasonings, Grandma?" },
            new DialogueLine { speaker = "Grandma", text = "Don’t you worry, darling. We’ll get to those! A little seasoning goes a long way. I like using what I have on hand and tasting as I go." },
            new DialogueLine { speaker = "Rashaunda", text = "How do you know which seasonings to use?" },
            new DialogueLine { speaker = "Grandma", text = "Well, I’ll show you once we get to that part. There’s no need to sweat the details and measure every little thing." },
            new DialogueLine { speaker = "Rashaunda", text = "So I can add as much as I want?" },
            new DialogueLine { speaker = "Grandma", text = "Now, don’t get carried away, Ladybug! You want enough to bring out the flavor, not cover it up!" },
            new DialogueLine { speaker = "Rashaunda", text = "(Giggles) Okay, Grandma!" },
            new DialogueLine { speaker = "Grandma", text = "All right, let’s mix everything together and get this pot ready to cook!" },
            new DialogueLine { speaker = "Grandma", text = "Before you start dragging things in, remember to put the water in first, then add all the ingredients we need into the pot." },
            new DialogueLine { speaker = "Rashaunda", text = "Got it! Water first, all the ingredients in—and don't go crazy adding too much of one thing!" },
            new DialogueLine { speaker = "Grandma", text = "That’s right. You can add up to two of any item, but if you put in a third of the same thing, we’ll have to start the pot over." }
        };

        successLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "That’s it, baby! Look at all those ingredients coming together!" },
            new DialogueLine { speaker = "Rashaunda", text = "It’s starting to look like your soup!" },
            new DialogueLine { speaker = "Grandma", text = "Sure is. And just wait until all those flavors have had time to cook together. It’s gonna be mighty good for sure." }
        };

        failureLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Hold on, sugar! Looks like we got a little mixed up there." },
            new DialogueLine { speaker = "Rashaunda", text = "I thought I was doing it right!" },
            new DialogueLine { speaker = "Grandma", text = "You’re learning. Just remember to take your time and make sure everything gets mixed. We want a little bit of everything in every spoonful!" },
            new DialogueLine { speaker = "Rashaunda", text = "All right, Grandma. Let me try again!" }
        };
    }
}
