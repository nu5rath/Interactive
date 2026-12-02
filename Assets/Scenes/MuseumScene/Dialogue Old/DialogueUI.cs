// DialogueUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    public DialogueManager manager;
    public TMP_Text speakerText;
    public Transform choiceContainer;
    public Button choicePrefab;
    public TMP_InputField freeTextInput; // for the LLM fallback path
    public Button sendButton;

    [Header("Feedback indicators")]
    public Image statusIndicator; // colour changes per state
    public Color idleColor = Color.gray;
    public Color listeningColor = Color.green;
    public Color processingColor = Color.blue;
    public Color speakingColor = Color.yellow;

    void OnEnable()
    {
        manager.OnNodeShown += ShowNode;
        manager.OnChoicesShown += ShowChoices;
        manager.OnStateChanged += ShowState;
        sendButton.onClick.AddListener(() =>
        {
            if (!string.IsNullOrWhiteSpace(freeTextInput.text))
            {
                manager.SubmitInput(freeTextInput.text);
                freeTextInput.text = "";
            }
        });
    }

    void OnDisable()
    {
        manager.OnNodeShown -= ShowNode;
        manager.OnChoicesShown -= ShowChoices;
        manager.OnStateChanged -= ShowState;
    }

    private void ShowNode(DialogueNode node) => speakerText.text = node.speakerLine;

    private void ShowChoices(DialogueChoice[] choices)
    {
        foreach (Transform child in choiceContainer) Destroy(child.gameObject);
        foreach (var c in choices)
        {
            var b = Instantiate(choicePrefab, choiceContainer);
            b.GetComponentInChildren<TMP_Text>().text = c.label;
            var captured = c;
            b.onClick.AddListener(() => manager.SelectChoice(captured));
        }
    }

    private void ShowState(DialogueState s)
    {
        statusIndicator.color = s switch
        {
            DialogueState.Idle => idleColor,
            DialogueState.Listening => listeningColor,
            DialogueState.Processing => processingColor,
            DialogueState.Speaking => speakingColor,
            _ => idleColor
        };
    }
}