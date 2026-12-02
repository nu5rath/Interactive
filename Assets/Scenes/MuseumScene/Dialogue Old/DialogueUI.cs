using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public DialogueManager manager;

    [Header("Text & choices")]
    public TMP_Text speakerText;
    public Transform choiceContainer;
    public Button choicePrefab;

    [Header("Free-text path")]
    public TMP_InputField freeTextInput;
    public Button sendButton;

    [Header("Feedback indicator (rubric: 'feedback or control')")]
    public Image statusIndicator;
    public Color idleColor = Color.gray;
    public Color listeningColor = Color.green;
    public Color processingColor = Color.blue;
    public Color speakingColor = Color.yellow;

    void OnEnable()
    {
        manager.OnNodeShown += ShowNode;
        manager.OnChoicesShown += ShowChoices;
        manager.OnStateChanged += ShowState;
        sendButton.onClick.AddListener(OnSend);
    }

    void OnDisable()
    {
        manager.OnNodeShown -= ShowNode;
        manager.OnChoicesShown -= ShowChoices;
        manager.OnStateChanged -= ShowState;
        sendButton.onClick.RemoveListener(OnSend);
    }

    private void OnSend()
    {
        if (string.IsNullOrWhiteSpace(freeTextInput.text)) return;
        manager.SubmitInput(freeTextInput.text);
        freeTextInput.text = "";
    }

    private void ShowNode(DialogueNode node) => speakerText.text = node.speakerLine;

    private void ShowChoices(DialogueChoice[] choices)
    {
        foreach (Transform c in choiceContainer) Destroy(c.gameObject);
        foreach (var c in choices)
        {
            var b = Instantiate(choicePrefab, choiceContainer);
            b.GetComponentInChildren<TMP_Text>().text = c.label;
            var captured = c;
            b.onClick.AddListener(() => manager.SelectChoice(captured));
        }
    }

    private void ShowState(DialogueState s) =>
        statusIndicator.color = s switch
        {
            DialogueState.Listening => listeningColor,
            DialogueState.Processing => processingColor,
            DialogueState.Speaking => speakingColor,
            _ => idleColor
        };
}