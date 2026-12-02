using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class LLMFallbackProvider : IDialogueProvider
{
    [Serializable] private class ChatMessage { public string role; public string content; }
    [Serializable] private class ChatRequest { public string model; public ChatMessage[] messages; public float temperature; }
    [Serializable] private class ChatChoice { public ChatMessage message; }
    [Serializable] private class ChatResponse { public ChatChoice[] choices; }

    public string endpoint = "https://api.openai.com/v1/chat/completions";
    public string model = "gpt-4o-mini";
    [TextArea] public string apiKey = "";   // leave blank to use the simulated path
    [TextArea]
    public string systemPrompt =
        "You are a museum guide. Answer only about the current exhibit. " +
        "Keep answers under 60 words. If unsure, say you don't know.";

    public async Task<DialogueNode> ResolveAsync(string input, string exhibitId, DialogueGraph graph)
    {
        // SIMULATED PATH — no key configured
        if (string.IsNullOrEmpty(apiKey))
            return CannedFallback(graph, exhibitId, input);

        var body = new ChatRequest
        {
            model = model,
            temperature = 0.4f,
            messages = new[]
            {
                new ChatMessage { role = "system", content = systemPrompt + $"\nExhibit: {exhibitId}" },
                new ChatMessage { role = "user",   content = input }
            }
        };

        using var req = new UnityWebRequest(endpoint, "POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(body)));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type", "application/json");
        req.SetRequestHeader("Authorization", $"Bearer {apiKey}");

        var op = req.SendWebRequest();
        while (!op.isDone) await Task.Yield();   // simple polling; fine for a prototype

        if (req.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"[LLM] {req.error}");
            return CannedFallback(graph, exhibitId, input);
        }

        var parsed = JsonUtility.FromJson<ChatResponse>(req.downloadHandler.text);
        var answer = parsed?.choices is { Length: > 0 } c ? c[0].message.content : "";

        return new DialogueNode
        {
            id = $"llm_{Guid.NewGuid():N}",
            speakerLine = string.IsNullOrWhiteSpace(answer)
                ? "I'm not sure how to answer that."
                : answer,
            exhibitId = exhibitId,
            choices = { new DialogueChoice { label = "Tell me more", nextNodeId = "" } }
        };
    }

    private DialogueNode CannedFallback(DialogueGraph graph, string exhibitId, string input)
    {
        foreach (var n in graph.nodes)
            if (n.isFallbackNode && (string.IsNullOrEmpty(n.exhibitId) || n.exhibitId == exhibitId))
                return n;

        return new DialogueNode
        {
            id = "fallback",
            speakerLine = $"I don't have a curated answer for that yet. Try asking about the {exhibitId}.",
            exhibitId = exhibitId
        };
    }
}