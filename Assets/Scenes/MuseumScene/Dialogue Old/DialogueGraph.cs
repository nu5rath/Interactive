// DialogueGraph.cs
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "VR Museum/Dialogue Graph", fileName = "NewDialogueGraph")]
public class DialogueGraph : ScriptableObject
{
    public List<DialogueNode> nodes = new List<DialogueNode>();
    public string startNodeId = "intro";

    private Dictionary<string, DialogueNode> _lookup;

    public void BuildLookup()
    {
        _lookup = new Dictionary<string, DialogueNode>();
        foreach (var n in nodes) _lookup[n.id] = n;
    }

    public DialogueNode Get(string id)
    {
        if (_lookup == null) BuildLookup();
        return _lookup.TryGetValue(id, out var n) ? n : null;
    }

    public DialogueNode FindByKeyword(string keyword, string exhibitId = null)
    {
        if (string.IsNullOrEmpty(keyword)) return null;
        keyword = keyword.ToLowerInvariant();
        foreach (var n in nodes)
        {
            if (exhibitId != null && n.exhibitId != exhibitId) continue;
            foreach (var c in n.choices)
            {
                if (!string.IsNullOrEmpty(c.intentKeyword) &&
                    keyword.Contains(c.intentKeyword.ToLowerInvariant()))
                    return Get(c.nextNodeId);
            }
        }
        return null;
    }
}