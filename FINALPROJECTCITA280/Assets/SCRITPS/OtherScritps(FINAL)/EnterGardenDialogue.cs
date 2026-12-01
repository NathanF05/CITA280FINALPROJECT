using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class AboveVegDialogueScript : MonoBehaviour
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
            new DialogueLine { speaker = "Narrator", text = "Grandma leads little Rashaunda into the backyard garden. Garden minigame commences. Little Rashaunda and Grandma talk whilst picking the vegetables needed for the okra soup." },
            new DialogueLine { speaker = "Grandma", text = "Now, take a good look around, baby. A lot of what we need for our soup comes from right here in my garden!" },
            new DialogueLine { speaker = "Rashaunda", text = "Do you grow all these vegetables yourself, Grandma? " },
            new DialogueLine { speaker = "Grandma", text = "I sure do! Lemme tell you, there’s something special about growing your own food. You get to watch it grow, take care of it, and then bring it right back into your kitchen. " },
            new DialogueLine { speaker = "Rashaunda", text = "Is that why you have so many vegetables?" },
            new DialogueLine { speaker = "Grandma", text = "(Laughs) Well, a cook can never have too many fresh ingredients!" },
            new DialogueLine { speaker = "Rashaunda", text = "Have you always had this garden?" },
            new DialogueLine { speaker = "Grandma", text = "Pretty much. Our family has been right here on James Island for generations. Seven, if I recall correctly." },
            new DialogueLine { speaker = "Rashaunda", text = "Seven!? That’s a really long time!" },
            new DialogueLine { speaker = "Grandma", text = "You bet it is. This island has been home to our family for a long, long time. There’s plenty of history in this soil, and plenty of memories in this house." },
            new DialogueLine { speaker = "Rashaunda", text = "Wow, I had no idea. Can you tell me more, Grandma?" },
            new DialogueLine { speaker = "Grandma", text = "Sure, ladybug! Roll up those sleeves of yours, and I’ll tell you what I know while we get our ingredients. " },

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
