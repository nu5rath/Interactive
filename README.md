# VR Museum with an Intelligent Branching-Dialogue Guide

Prose word count: 585 
Includes code blocks, tables and setup commands.
Scene to open: `Assets/Scenes/MuseumScene.unity`

## Project status

**Implemented**
- One room, one guide and 1 exhibit(s) with a complete dialogue loop: the visitor initiates, chooses a scripted question or types free text, the guide responds, and a colour-coded status indicator shows Idle, Listening, Processing or Speaking.
- Two-stage resolution: keyword matching against a ScriptableObject dialogue graph, then an LLM fallback only when no node matches.
- A curated fallback node is returned when no API key is configured or the request fails, so the guide never dead-ends.

**Simulated**
- VR input: developed and demonstrated in the XR Device Simulator. Not tested on a physical headset.
- Speech output: a fixed 1.5 s timer stands in for text-to-speech completion.
- LLM path without a key: returns the graph's `isFallbackNode` rather than calling a model.

**Unfinished / planned**
- Voice input (speech-to-text), real TTS, multi-turn memory, retrieval grounding over exhibit documents, prompt-injection hardening, further exhibits, free-roam locomotion.

## Technology stack

| Technology | Role | Notes |
|---|---|---|
| Unity 6000.6.10f1 | Engine | XR Interaction Toolkit; TextMeshPro |
| C# | All dialogue logic | `DialogueNode`, `DialogueGraph`, `IDialogueProvider`, `BranchingDialogueProvider`, `LLMFallbackProvider`, `DialogueState`, `DialogueManager`, `DialogueUI` |
| XR Device Simulator | VR input without a headset | Keyboard and mouse map to head and hands |
| `UnityWebRequest` + `JsonUtility` | LLM HTTP transport | Chosen to avoid a JSON package dependency; trade-off is DTO boilerplate |
| LLM Model | Fallback dialogue | OpenAI-compatible chat-completions endpoint |

Undecided: Out of scope for RAG, and doing hosted versus local model. 

## Running or inspecting the work

1. Install Unity 6000.6.10f1 and open the repository folder.
2. Open `Assets/Scenes/[TODO: scene].unity`.
3. Enable the XR Device Simulator (Window ▸ XR ▸ [TODO: menu path]) and press Play.
4. With no API key set, the guide uses the graph and its fallback node only. This is the default and needs no setup.
5. To exercise the real LLM path, set the key as an environment variable rather than typing it in the Inspector, because Inspector values are saved into the scene file and would be committed:

```bash
# macOS / Linux
export MUSEUM_LLM_API_KEY="..."
# Windows PowerShell
$env:MUSEUM_LLM_API_KEY="..."
```

## Development record

Reverse chronological. Grouped by feature; commit links where available.

<!-- - **[TODO: date] — Dialogue graph and resolution** — Built `DialogueGraph` and `DialogueNode` as a ScriptableObject so content is editable in the Inspector rather than in code. Added keyword matching. Checked: [TODO: what you verified]. [TODO: commit link]
- **[TODO: date] — LLM fallback** — Added `LLMFallbackProvider` behind `IDialogueProvider`. [TODO: state what you changed after review, e.g. replaced the polling await with a `TaskCompletionSource` bridge; moved the key to an environment variable]. Checked: [TODO: simulated path with blank key; one real call; forced failure]. [TODO: commit link]
- **[TODO: date] — UI and feedback** — Added `DialogueUI` bound to manager events and the status indicator. Checked: [TODO]. [TODO: commit link] -->

## AI assistance

- **Tools:** DSeek and GitHub Copilot in VSCode
- **Used for:** Drafting this README and some general debugging
