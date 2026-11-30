using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

public class BoilingMiniGameDialog : MonoBehaviour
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
    [SerializeField] private List<DialogueLine> OvercookedfailureLines = new List<DialogueLine>();
    [SerializeField] private List<DialogueLine> UndercookedfailureLines = new List<DialogueLine>();

    public GameObject Grandma;
    public GameObject Rashaunda;

    [Header("Behavior")]
    [SerializeField] private bool playIntroOnStart = true;

    private readonly Queue<DialogueLine> currentQueue = new Queue<DialogueLine>();
    private Action onSequenceComplete;

    public bool IsDialogueOpen => dialoguePanel != null && dialoguePanel.activeSelf;

    private void Awake()
    {
        if (introLines.Count == 0 && successLines.Count == 0 && OvercookedfailureLines.Count == 0 && UndercookedfailureLines.Count == 0)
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
    public void PlaySuccess(Action onComplete = null) => StartDialogue(successLines, onComplete);
    public void PlayOverCookedFailure(Action onComplete = null) => StartDialogue(OvercookedfailureLines, onComplete);
    public void PlayUnderCookedFailure(Action onComplete = null) => StartDialogue(UndercookedfailureLines, onComplete);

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
            new DialogueLine { speaker = "Grandma", text = "Alright, dear! Since we finished chopping the vegetables, let us now boil the turkey!" },
            new DialogueLine { speaker = "Rashaunda", text = "Why are we doing that, Grandma?" },
            new DialogueLine { speaker = "Grandma", text = "We need to make turkey broth." },
            new DialogueLine { speaker = "Rashaunda", text = "Can I help with that?" },
            new DialogueLine { speaker = "Grandma", text = "Absolutely, dear! Just remember not to overcook it or undercook it." },
            new DialogueLine { speaker = "Rashaunda", text = "Alright, Grandma" }
        };

        successLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Wonderful, dear! You did perfect!" },
            new DialogueLine { speaker = "Rashaunda", text = "Really, Grandma!" },
            new DialogueLine { speaker = "Grandma", text = "Yes, dear, I can see you becoming a wonderful chief in the future." },
            new DialogueLine { speaker = "Rashaunda", text = "Thank you, Grandma." },
            new DialogueLine { speaker = "Grandma", text = "Now let us start putting everything together." }
        };

        OvercookedfailureLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Uh oh, dear! Seems like you overcooked it." },
            new DialogueLine { speaker = "Rashaunda", text = "Oh, I am sorry, Grandma." },
            new DialogueLine { speaker = "Grandma", text = "It is alright, dear. You can always try again next time; practice makes perfect." },
            new DialogueLine { speaker = "Rashaunda", text = "Alright, Grandma." },
            new DialogueLine { speaker = "Grandma", text = "Now let us move to the next step. I have some turkey broth left over that we can use for the next step." }
        };
        UndercookedfailureLines = new List<DialogueLine>
        {
            new DialogueLine { speaker = "Grandma", text = "Uh oh, dear! Seems like you undercooked it." },
            new DialogueLine { speaker = "Rashaunda", text = "Oh, I am sorry, Grandma." },
            new DialogueLine { speaker = "Grandma", text = "It is alright, dear. You can always try again next time; practice makes perfect." },
            new DialogueLine { speaker = "Rashaunda", text = "Alright, Grandma." },
            new DialogueLine { speaker = "Grandma", text = "Now let us move to the next step. I have some turkey broth left over that we can use for the next step." }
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
