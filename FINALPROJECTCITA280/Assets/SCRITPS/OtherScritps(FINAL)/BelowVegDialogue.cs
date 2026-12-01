using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class BelowVegDialogue : MonoBehaviour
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
            SceneManager.LoadScene("Final (Below Ground)");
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
            new DialogueLine { speaker = "Narrator", text = "Little Rashaunda and her grandmother are in the section of the garden where the carrots, celery, and onions grow. They gather the vegetables before returning to the house." },
            new DialogueLine { speaker = "Grandma", text = "All right, sugar, we’ve got our above-ground vegetables. Now it's time for the ones that grow underground." },
            new DialogueLine { speaker = "Rashaunda", text = "So, what’re we getting here? " },
            new DialogueLine { speaker = "Grandma", text = "Great question! We’re gonna need some carrots, celery, and onions. Those are gonna make up what is called ‘Mirepoix’. " },
            new DialogueLine { speaker = "Rashaunda", text = "A mira- what?" },
            new DialogueLine { speaker = "Grandma", text = "(Chuckles) Mirepoix! It’s a French word used to describe the combination of those three ingredients. It’s what gives the soup a wonderful base flavor. " },
            new DialogueLine { speaker = "Rashaunda", text = "This soup is sounding more complicated the more I hear about it."},
            new DialogueLine { speaker = "Grandma", text = " That’s Southern cooking for you, a whole bunch of traditions coming together!" },
            new DialogueLine { speaker = "Rashaunda", text = "Are the carrots ready to pick? " },
            new DialogueLine { speaker = "Grandma", text = "Let’s take a look! Carrots grow underground, so you got to pull them up out of the soil. Why don’t you give that one a good tug? " },
            new DialogueLine { speaker = "Rashaunda", text = "(Pulls carrot) I got it!" },
            new DialogueLine { speaker = "Grandma", text = "Good job, Ladybug! Now, let’s get ourselves some onions too" },
            new DialogueLine { speaker = "Rashaunda", text = "Do onions grow the same way? " },
            new DialogueLine { speaker = "Grandma", text = "They sure do. Different vegetables grow in different ways. Take, for instance, celery, though we mostly eat the stalks." },
            new DialogueLine { speaker = "Rashaunda", text = "I didn’t know that!" },
            new DialogueLine { speaker = "Grandma", text = "Well, that’s why we’re out here learning. Every ingredient has a story, and each one brings something special to the dish." }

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
        else if (line.speaker == "Narrator")
        {
            Grandma.SetActive(false);
            Rashaunda.SetActive(false);
        }
        speakerText.text = line.speaker;
        bodyText.text = line.text;
    }

}
