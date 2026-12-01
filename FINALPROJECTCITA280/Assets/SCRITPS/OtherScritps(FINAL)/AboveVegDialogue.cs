using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class AboveVegDialogue : MonoBehaviour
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
            SceneManager.LoadScene("Final (Above Ground)");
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
            new DialogueLine { speaker = "Narrator", text = "Little Rashaunda approaches the patch of the garden with the above-ground vegetables. Grandma explains how they grow and what they contribute to the dish." },
            new DialogueLine { speaker = "Grandma", text = "Now, let’s start with the star of the dish: the okra. You see those green pods growing on that plant? " },
            new DialogueLine { speaker = "Rashaunda", text = "Yeah! There are so many of them!" },
            new DialogueLine { speaker = "Grandma", text = "That’s because okra keeps on producing as it grows. And here's the fun part, you don't have to pick it all at once. You can come back and harvest more when it’s ready. " },
            new DialogueLine { speaker = "Rashaunda", text = "Okay, so where did okra come from? " },
            new DialogueLine { speaker = "Grandma", text = "Okra has its roots in West Africa, where our ancestors brought many of their food traditions with them, and those traditions continued to grow here in the South" },
            new DialogueLine { speaker = "Rashaunda", text = "So that’s why we’re using it in our gumbo? " },
            new DialogueLine { speaker = "Grandma", text = "That’s right, baby. Okra is an important part of this dish. And when you cook it, it releases a natural substance that helps thicken the dish. " },
            new DialogueLine { speaker = "Rashaunda", text = "So, it’s like how you sometimes use cornstarch to make your soup nice and thick?" },
            new DialogueLine { speaker = "Grandma", text = "Something like that! Okra’s more of a slippery texture, though. Now, let’s get ourselves some corn." },
            new DialogueLine { speaker = "Rashaunda", text = "Why do we need corn? " },
            new DialogueLine { speaker = "Grandma", text = "Corn is another ingredient, along with lima beans, that share a long history in this region as well! It represents Indigenous American food traditions that also became integrated into Southern cooking." },
            new DialogueLine { speaker = "Rashaunda", text = "So, okra soup is basically a combination of a bunch of different places' foods?" },
            new DialogueLine { speaker = "Grandma", text = "Well, aren’t you a little food connoisseur! That’s one of the most beautiful things about Gullah Geechee cooking. Different traditions coming together over generations. \r\n" },
            new DialogueLine { speaker = "Rashaunda", text = "It sounds really special, Grandma. " },
            new DialogueLine { speaker = "Grandma", text = "It sure is, Ladybug. Now, let’s finish up getting the rest of the tomatoes because we still got more to harvest underground! " }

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
