using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

public class StirringMiniGameDialgo : MonoBehaviour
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

    public GameObject Grandma;
    public GameObject Rashaunda;

    public CircularCursor handLockThing;

    [Header("Behavior")]
    [SerializeField] private bool playIntroOnStart = true;

    private readonly Queue<DialogueLine> currentQueue = new Queue<DialogueLine>();
    private Action onSequenceComplete;

    public bool IsDialogueOpen => dialoguePanel != null && dialoguePanel.activeSelf;

    private void Awake()
    {
        if (introLines.Count == 0 && successLines.Count == 0)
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
            handLockThing.gameStarted = true;
            onComplete?.Invoke();
        });
    }
    public void PlaySuccess(Action onComplete = null) => StartDialogue(successLines, onComplete);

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
            new DialogueLine { speaker = "Grandma", text = "Now that we’ve got everything in the pot, it’s time to let it simmer." },
            new DialogueLine { speaker = "Rashaunda", text = "What does simmer mean?" },
            new DialogueLine { speaker = "Grandma", text = "It means letting everything cook gently together. We don’t want to rush it, baby. Good food takes time." },
            new DialogueLine { speaker = "Rashaunda", text = "Do I just leave it alone? " },
            new DialogueLine { speaker = "Grandma", text = "Not quite. Give it a little stir now, and then so everything cooks together nicely. And don’t forget, we’ll add the rest of our okra towards the end! " }
        };

        successLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "There we go! Those vegetables look nice and tender now. " },
            new DialogueLine { speaker = "Rashaunda", text = "It smells amazing, Grandma!" },
            new DialogueLine { speaker = "Grandma", text = "I know, baby! Now, let’s add the rest of our okra and let everything finish cooking." },
            new DialogueLine { speaker = "Rashaunda", text = "Then we’re done? " },
            new DialogueLine { speaker = "Grandma", text = "(Laughs) And then we’re done!" }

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
