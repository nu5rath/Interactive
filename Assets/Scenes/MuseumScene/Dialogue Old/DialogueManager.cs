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

    public DialogueState State { get; private set; } = DialogueState.Idle;
    public DialogueNode CurrentNode { get; private set; }

    public event Action<DialogueState> OnStateChanged;
    public event Action<DialogueNode> OnNodeShown;
    public event Action<DialogueChoice[]> OnChoicesShown;

    private IDialogueProvider _branch;
    private IDialogueProvider _fallback;

    void Awake()
    {
        if (graph != null) graph.BuildLookup();
        _branch = new BranchingDialogueProvider();
        _fallback = new LLMFallbackProvider();
    }

    public void StartConversation() => ShowNode(graph.Get(graph.startNodeId));

    /// <summary>Call from a UI button, or from your speech-to-text result handler.</summary>
    public async void SubmitInput(string input)
    {
        if (State == DialogueState.Processing || string.IsNullOrWhiteSpace(input)) return;
        SetState(DialogueState.Processing);
        try
        {
            DialogueNode resolved = await _branch.ResolveAsync(input, currentExhibitId, graph);
            if (resolved == null && useLLMFallback)
                resolved = await _fallback.ResolveAsync(input, currentExhibitId, graph);
            if (resolved == null) { SetState(DialogueState.Idle); return; }
            ShowNode(resolved);
        }
        catch (Exception e)
        {
            Debug.LogError($"[Dialogue] {e}");
            SetState(DialogueState.Idle);
        }
    }

    public void SelectChoice(DialogueChoice choice)
    {
        var next = graph.Get(choice?.nextNodeId);
        if (next == null) { SetState(DialogueState.Idle); return; }
        ShowNode(next);
    }

    private void ShowNode(DialogueNode node)
    {
        CurrentNode = node;
        SetState(DialogueState.Speaking);
        OnNodeShown?.Invoke(node);
        OnChoicesShown?.Invoke(node.choices.ToArray());

        // SIMULATED: replace with a real TTS completion callback in a headset build.
        Invoke(nameof(AfterSpeaking), 1.5f);
    }

    private void AfterSpeaking() => SetState(DialogueState.Listening);

    private void SetState(DialogueState s)
    {
        if (State == s) return;
        State = s;
        OnStateChanged?.Invoke(s);
    }
}