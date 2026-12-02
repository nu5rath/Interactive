// DialogueNode.cs

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]

// visitor sees something -> triggers the next node; if no llm option here and/or no llm fallback, then uses preselected dialogue choices 
public class DialogueChoice
{
    public string label;          
    public string nextNodeId;     
    [Tooltip("Optional: keyword that also triggers this choice (for LLM fallback matching)")]
    public string intentKeyword;
}

[Serializable]
public class DialogueNode
{
    public string id;
    [TextArea(2, 5)] public string speakerLine;
    public string exhibitId;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
    public bool isFallbackNode;  
    public string followUpPrompt; 
}