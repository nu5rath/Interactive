// DialogueManager.cs
using System;
using System.Threading.Tasks;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    [Header("Data")]
    public DialogueGraph graph;
    public string currentExhibitId = "exhibit_01";

    [Header("Providers")]
    public bool useLLMFallback = true;

    [Header("State")]
    public DialogueState State { get; private set; } = DialogueState.Idle;
    public DialogueNode CurrentNode { get; private set; }

    public event Action<DialogueState> OnStateChanged;
    public event Action<DialogueNode> OnNodeShown;
    public event Action<DialogueChoice[]> OnChoicesShown;

    private IDialogueProvider _branchProvider;
    private IDialogueProvider _fallbackProvider;

    void Awake()
    {
        if (graph != null) graph.BuildLookup();
        _branchProvider = new BranchingDialogueProvider();
        _fallbackProvider = new LLMFallbackProvider();
    }

    public void StartConversation()
    {
        ShowNode(graph.Get(graph.startNodeId));
    }

    // Called by a UI button, or by speech-to-text result
    public async void SubmitInput(string input)
    {
        if (State == DialogueState.Processing) return;

        SetState(DialogueState.Processing);

        DialogueNode resolved = await _branchProvider.ResolveAsync(input, currentExhibitId, graph);

        if (resolved == null && useLLMFallback)
            resolved = await _fallbackProvider.ResolveAsync(input, currentExhibitId, graph);

        if (resolved == null)
        {
            Debug.LogWarning("[Dialogue] Unresolved input, returning to idle.");
            SetState(DialogueState.Idle);
            return;
        }

        ShowNode(resolved);
    }

    // Called when visitor clicks a choice button
    public void SelectChoice(DialogueChoice choice)
    {
        if (string.IsNullOrEmpty(choice.nextNodeId))
        {
            SetState(DialogueState.Idle);
            return;
        }
        var next = graph.Get(choice.nextNodeId);
        if (next != null) ShowNode(next);
    }

    private void ShowNode(DialogueNode node)
    {
        CurrentNode = node;
        SetState(DialogueState.Speaking);
        OnNodeShown?.Invoke(node);
        OnChoicesShown?.Invoke(node.choices.ToArray());
        // In a real build you'd drive TTS here and return to Listening when done.
        // For the simulator demo we return to Listening after a short delay.
        Invoke(nameof(AfterSpeaking), 1.5f);
    }

    private void AfterSpeaking()
    {
        SetState(DialogueState.Listening);
    }

    private void SetState(DialogueState s)
    {
        if (State == s) return;
        State = s;
        OnStateChanged?.Invoke(s);
    }
}