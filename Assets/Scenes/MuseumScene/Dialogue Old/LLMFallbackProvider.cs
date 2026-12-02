// LLMFallbackProvider.cs 
using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class LLMFallbackProvider : IDialogueProvider
{
    [Serializable] public class ChatMessage { public string role; public string content; }
    [Serializable] public class ChatRequest { public string model; public ChatMessage[] messages; public float temperature; }
    [Serializable] public class ChatChoice { public ChatMessage message; }
    [Serializable] public class ChatResponse { public ChatChoice[] choices; }

    public string endpoint = "https://api.openai.com/v1/chat/completions";
    public string model = "gpt-4o-mini";
    [TextArea] public string apiKey = ""; // set in inspector OR from env
    [TextArea]
    public string systemPrompt =
        "You are a museum guide. Answer only about the exhibits listed. " +
        "Keep answers under 60 words. If unsure, say you don't know.";

    public async Task<DialogueNode> ResolveAsync(string input, string exhibitId, DialogueGraph graph)
    {
        // SIMULATED PATH: if no key, return a fallback node from the graph
        if (string.IsNullOrEmpty(apiKey))
        {
            return FallbackNode(graph, exhibitId, input);
        }

        var body = new ChatRequest
        {
            model = model,
            temperature = 0.4f,
            messages = new[]
            {
                new ChatMessage { role = "system", content = systemPrompt + $"\nExhibit: {exhibitId}" },
                new ChatMessage { role = "user", content = input }
            }
        };

        using var req = new UnityWebRequest(endpoint, "POST");
        var json = JsonUtility.ToJson(body);
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("Authorization", $"Bearer {apiKey}");

        var op = req.SendWebRequest();
        while (!op.isDone) await Task.Yield();

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"[LLM] {req.error}");
            return FallbackNode(graph, exhibitId, input);
        }

        var parsed = JsonUtility.FromJson<ChatResponse>(req.downloadHandler.text);
        var answer = parsed?.choices?[0]?.message?.content ?? "";
        return new DialogueNode
        {
            id = $"llm_{Guid.NewGuid():N}",
            speakerLine = answer,
            exhibitId = exhibitId,
            choices = { new DialogueChoice { label = "Tell me more", nextNodeId = "" } }
        };
    }

    private DialogueNode FallbackNode(DialogueGraph graph, string exhibitId, string input)
    {
        // Prefer a pre-authored fallback node in the graph, else a canned line.
        foreach (var n in graph.nodes)
            if (n.isFallbackNode && (exhibitId == null || n.exhibitId == exhibitId))
                return n;
        return new DialogueNode
        {
            id = "fallback",
            speakerLine = $"I don't have a curated answer for that yet. Try asking about the {exhibitId}.",
            exhibitId = exhibitId
        };
    }
}