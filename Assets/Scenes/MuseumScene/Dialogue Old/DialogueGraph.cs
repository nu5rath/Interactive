using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "VR Museum/Dialogue Graph", fileName = "NewDialogueGraph")]
public class DialogueGraph : ScriptableObject
{
    public string startNodeId = "intro";
    public List<DialogueNode> nodes = new List<DialogueNode>();

    private Dictionary<string, DialogueNode> _lookup;

    public void BuildLookup()
    {
        _lookup = new Dictionary<string, DialogueNode>();
        foreach (var n in nodes) _lookup[n.id] = n;
    }

    public DialogueNode Get(string id)
    {
        if (_lookup == null) BuildLookup();
        return !string.IsNullOrEmpty(id) && _lookup.TryGetValue(id, out var n) ? n : null;
    }

    /// <summary>Highest-scoring keyword match for free-text input. Null if none.</summary>
    public DialogueNode FindByKeyword(string input, string exhibitId = null)
    {
        if (string.IsNullOrEmpty(input)) return null;
        input = input.ToLowerInvariant();
        DialogueNode best = null;
        int bestScore = 0;
        foreach (var n in nodes)
        {
            if (!string.IsNullOrEmpty(exhibitId)
                && !string.IsNullOrEmpty(n.exhibitId)
                && n.exhibitId != exhibitId) continue;

            int score = 0;
            foreach (var k in n.matchKeywords ?? Array.Empty<string>())
                if (!string.IsNullOrEmpty(k) && input.Contains(k.ToLowerInvariant())) score++;

            if (score > bestScore) { bestScore = score; best = n; }
        }
        return best;
    }
}