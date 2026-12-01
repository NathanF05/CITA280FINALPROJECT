using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

public class FinishingTheSoupDialogue : MonoBehaviour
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
            SceneManager.LoadScene("EndingScene");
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
            new DialogueLine { speaker = "Narrator", text = "The minigames are complete. Grandma adds the remaining okra, and the soup finishes cooking. The camera focuses on the finished pot before transitioning back to Grandma and Rashaunda." },
            new DialogueLine { speaker = "Grandma", text = "And there we have it. A good old pot of homemade okra soup." },
            new DialogueLine { speaker = "Rashaunda", text = "It looks just like yours, Grandma!" },
            new DialogueLine { speaker = "Grandma", text = "(Laughs) Well, you’ve been a good helper today!" },
            new DialogueLine { speaker = "Rashaunda", text = "I didn’t know there was so much that went into making it." },
            new DialogueLine { speaker = "Grandma", text = "There’s always a little more to cooking than meets the eye, darling. Every ingredient has its own story, and every family has its own way of bringing things together." },
            new DialogueLine { speaker = "Rashaunda", text = "Do you think I’ll remember how to make it?" },
            new DialogueLine { speaker = "Grandma", text = "I think you will. And even if you don’t remember every little thing, you’ll always have what I taught you today." },
            new DialogueLine { speaker = "Rashaunda", text = "I want to make this for you someday!" },
            new DialogueLine { speaker = "Grandma", text = "Well, wouldn’t that be something? Just remember what I told you, Ladybug. Don't be afraid to make a recipe your own." },
            new DialogueLine { speaker = "Rashaunda", text = "I won’t, Grandma!" },
            new DialogueLine { speaker = "Grandma", text = "Now, let’s get ourselves a bowl. All that cooking has made me hungry." },
            new DialogueLine { speaker = "Rashaunda", text = "Me too!" },
            new DialogueLine { speaker = "Narrator", text = "The screen fades out as Grandma and little Rashaunda sit together at the kitchen table, enjoying their soup. A brief shot of the finished dish transitions into the present day." }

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
        } else if(line.speaker == "Narrator")
        {
            Grandma.SetActive(false);
            Rashaunda.SetActive(false);
        }
        speakerText.text = line.speaker;
        bodyText.text = line.text;
    }

}
