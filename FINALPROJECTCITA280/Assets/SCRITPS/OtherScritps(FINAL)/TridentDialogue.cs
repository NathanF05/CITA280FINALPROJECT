using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class TridentDialogue : MonoBehaviour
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

    public GameObject adultRashaunda;
    public GameObject StudentOne;
    public GameObject StudentTwo;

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
            SceneManager.LoadScene("VeryVeryEnd");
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

        StudentOne.SetActive(false);
        StudentTwo.SetActive(false);
        adultRashaunda.SetActive(false);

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
            new DialogueLine { speaker = "Narrator", text = "The scene opens in a modern cooking classroom. Adult Rashaunda stands at the front of the room, preparing a pot of okra soup for her students. The atmosphere mirrors Grandma’s kitchen on that fateful day, showing how the knowledge she received has followed her into adulthood." },
            new DialogueLine { speaker = "Adult Rashaunda", text = "All right, everyone! Now that we’ve got our ingredients prepared, let’s start putting everything together!" },
            new DialogueLine { speaker = "Student 1", text = "Is this a recipe you learned somewhere?" },
            new DialogueLine { speaker = "Adult Rashaunda", text = "Actually, It’s a family recipe. My grandmother taught me how to make it when I was little." },
            new DialogueLine { speaker = "Student 2", text = "Does she have the recipe written down?" },
            new DialogueLine { speaker = "Adult Rashaunda", text = "(Smiles) Not at all! She always used to tell me, “I don’t have a recipe for you to find. It’s all up here in my head.” " },
            new DialogueLine { speaker = "Student 1", text = "So she taught you everything from memory? "},
            new DialogueLine { speaker = "Adult Rashaunda", text = "Pretty much. I remember spending an entire afternoon with her out in her garden, picking vegetables and learning about all the ingredients that went into our soup. " },
            new DialogueLine { speaker = "Student 2", text = "That’s really sweet." },
            new DialogueLine { speaker = "Adult Rashaunda", text = "Well, when it comes to cooking, there’s always a story to tell. Whether it’s you learning about the history of where the dish came from or your own personal experience making it. " },
            new DialogueLine { speaker = "Adult Rashaunda", text = "Enough idling by; let’s get cooking. We’ve got some okra soup to make! "}

        };
    }

    void DisplayLine(DialogueLine line)
    {
        if (line.speaker == "Student 1")
        {
            StudentOne.SetActive(true);
            StudentTwo.SetActive(false);
            adultRashaunda.SetActive(false);
        }
        else if (line.speaker == "Student 2")
        {
            StudentOne.SetActive(false);
            StudentTwo.SetActive(true);
            adultRashaunda.SetActive(false);
        }
        else if (line.speaker == "Adult Rashaunda")
        {
            StudentOne.SetActive(false);
            StudentTwo.SetActive(false);
            adultRashaunda.SetActive(true);
        }
        else if(line.speaker == "Narrator"){
            StudentOne.SetActive(false);
            StudentTwo.SetActive(false);
            adultRashaunda.SetActive(false);
        }
        speakerText.text = line.speaker;
        bodyText.text = line.text;
    }

}
