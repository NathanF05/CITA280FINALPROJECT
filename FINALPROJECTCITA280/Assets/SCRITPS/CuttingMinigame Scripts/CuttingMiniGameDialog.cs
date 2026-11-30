using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

public class CuttingMiniGameDialog : MonoBehaviour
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
    [SerializeField] private List<DialogueLine> successLines = new List<DialogueLine>();
    [SerializeField] private List<DialogueLine> failureLines = new List<DialogueLine>();

    public GameObject Grandma;
    public GameObject Rashaunda;

    public cuttingFoodScript cuttingGame;
    public GameHandler gameHandler;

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
            cuttingGame.gameStarted = true;
            gameHandler.StartGameTimer();
            onComplete?.Invoke();
        });
    }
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
            new DialogueLine { speaker = "Grandma", text = "Now, take your time with these vegetables, baby. We'll need our carrots, celery, and onions chopped up nice and small. That's our mirepoix remember?" },
            new DialogueLine { speaker = "Rashaunda", text = "I remember! The French cooking combination!" },
            new DialogueLine { speaker = "Grandma", text = "That's right! We're gonna use those to get a good base of flavor going. And don't forget our okra too! We want everything ready before we start cooking." },
            new DialogueLine { speaker = "Rashaunda", text = "Okay, Grandma. I'll do my best!" },
            new DialogueLine { speaker = "Grandma", text = "I know you will, sugar. Just watch those fingers! And don't forget to press space!" }
        };

        successLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Well, look at you! Those vegetables are looking mighty fine!" },
            new DialogueLine { speaker = "Rashaunda", text = "I did it! Are they ready to go in the pot now?" },
            new DialogueLine { speaker = "Grandma", text = "Sure are! A little practice goes a long way! Now, let's get cooking!" }
        };

        failureLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Hold on there, Ladybug! Looks like a few pieces got away from you" },
            new DialogueLine { speaker = "Rashaunda", text = "I'm sorry Grandma. I thought I had it!" },
            new DialogueLine { speaker = "Grandma", text = "No need to apologize, baby. That's what practice is for! I'll finish cutting up the rest! Let's move onto the next step." }
        };
    }

    void DisplayLine(DialogueLine line)
    {
        if(line.speaker == "Grandma")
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
