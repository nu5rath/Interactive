using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    public string label;          // what the visitor sees on a button
    public string nextNodeId;     // "" means end the turn
}

[Serializable]
public class DialogueNode
{
    public string id;
    [TextArea(2, 5)] public string speakerLine;
    public string exhibitId;
    [Tooltip("Substrings that, if present in free-text input, match this node. Lowercase.")]
    public string[] matchKeywords;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
    [Tooltip("Used as the canned response when the LLM is unavailable.")]
    public bool isFallbackNode;
}