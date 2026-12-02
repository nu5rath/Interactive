# Intelligent Interactive Systems



═══════════════════════════════════════════
REQUIRED README STRUCTURE
═══════════════════════════════════════════

Use these headings, in this order:

1. # [Project title] — one line, then a 2–3 sentence plain summary of what it is and what the visitor does.
2. ## Status at submitted commit — state the commit hash/tag, the date, and a one-line honest summary of completeness (e.g. "core dialogue loop implemented for one exhibit; additional exhibits planned").
3. ## What the system does — the visitor journey: approach guide → initiate → choose a scripted question or type free text → guide resolves via graph, then LLM fallback → response shown → feedback indicator → follow-up or new branch. Number the steps.
4. ## How to run it — prerequisites, Unity version, which scene to open, how to enable the XR Device Simulator, and how to run with no API key (simulated path). Include how to optionally configure a real key WITHOUT committing it.
5. ## Architecture — a short description plus an ASCII or Mermaid diagram showing: Visitor input → DialogueManager → BranchingDialogueProvider → (no match?) → LLMFallbackProvider → DialogueNode → DialogueUI → state/feedback indicator. Label which components are implemented vs simulated. Keep prose out of the diagram; short labels only.
6. ## Implemented / Simulated / Planned — a Markdown TABLE with columns: Concern | Status | Evidence or location. Include at minimum: branching graph dialogue, keyword resolution, LLM HTTP call, simulated fallback, graceful degradation on network error, visual state feedback, free-text input, voice input, voice output (TTS), multi-turn memory, retrieval grounding (RAG), prompt-injection hardening, additional exhibits, locomotion. Mark anything not built as Planned. Do not upgrade a status.
7. ## Design choices and trade-offs — 5–8 short subsections, each naming a choice, the alternative rejected, and the reason. At minimum: branch-first-then-LLM vs pure LLM; provider interface seam; blank-API-key-defaults-to-simulated; UnityWebRequest + JsonUtility vs adding Newtonsoft; LLM output wrapped in the same DialogueNode type; single-turn only; prompt-level grounding only (no RAG). Be honest about weaknesses.
8. ## Development record — reverse-chronological log. Each entry: date, what changed, why, what was tested, and what the result was. One entry must be the AI-assisted draft of LLMFallbackProvider, stating specifically what I reviewed, changed and verified. [I will paste my real entries below — if I have not supplied an entry, insert a clearly marked [TODO: add real entry] rather than inventing one.]
9. ## Authorship and AI assistance — a table: Artefact | Original / Reused / AI-assisted | How it was reviewed or adapted | Where the evidence is. Include third-party assets, packages, tutorials and any AI-generated code or text. Reference the development record entries by date.
10. ## Known limitations — bulleted, specific (e.g. polling await loop, no multi-turn memory, prompt injection possible via free-text input, TTS simulated by a fixed timer, not headset-tested).
11. ## References — sources cited, reused material, API documentation, and any AI tools used with the dates and purpose.
12. ## Report link — a line pointing to the submitted report and noting that the report's word count excludes README and repository content.

═══════════════════════════════════════════
RULES — THESE OVERRIDE EVERYTHING
═══════════════════════════════════════════

- DO NOT INVENT FACTS. Never fabricate commit hashes, dates, test results, screenshots, benchmark numbers, user quotes, or library names. If a fact is needed and I have not given it, write [PLACEHOLDER: what is needed] and continue.
- Never describe a planned feature as existing. Never describe simulated behaviour as implemented. Use the words "implemented", "simulated" and "planned" precisely and consistently.
- Do not claim testing I have not described. "I verified X" only appears if I gave you that verification; otherwise use [TODO: verification evidence needed].
- For the AI-assisted entry: do not write a review narrative on my behalf. Provide the skeleton with placeholders for what I changed, how I tested it, and the commit reference. I will fill it with real detail. Do not phrase it as though I did something I may not have done.
- Keep the README self-contained: a marker should understand the system without opening the code.
- Prefer short sentences, concrete nouns and named files. No adjectives like "seamless", "cutting-edge", "immersive" (except literally, meaning VR).
- Code fences only for commands and the architecture diagram, not for prose.
- If a section would require knowledge you don't have, leave the heading and a one-line [PLACEHOLDER] rather than omitting the section.
- Do not add a "How this meets the marking criteria" section unless I ask for it in a follow-up.

═══════════════════════════════════════════
WHAT TO OUTPUT
═══════════════════════════════════════════

1. The full README in a single Markdown code block, ready to paste into README.md.
2. After the code block, a short list titled "Placeholders to fill" enumerating every [PLACEHOLDER] and [TODO] you inserted, so I can work through them.
3. After that, a short list titled "Things I could not verify" naming any claim in the README that depends on evidence I must still add.

My real development-record entries and authorship details follow. Use only these; do not embellish:

--- BEGIN MY EVIDENCE ---
[Paste your real development record entries here, e.g.:
2025-XX-XX — Built DialogueGraph and DialogueNode; chose ScriptableObject over JSON so graph is editable in the Inspector. Tested: created vase graph, confirmed startNode loads.
2025-XX-XX — AI-assisted draft of LLMFallbackProvider. Changed: replaced while(!op.isDone) polling with TaskCompletionSource bridge after noticing Editor stutter on slow responses (commit abc1234). Changed: apiKey now read from Environment.GetEnvironmentVariable to avoid committing a key from the Inspector. Verified: simulated path with blank key returns fallback node; real path exercised once from uncommitted test scene; bad endpoint degrades to fallback with console warning.
2025-XX-XX — Added DialogueUI status indicator... etc.]

Authorship: [e.g. "DialogueNode, DialogueGraph, IDialogueProvider, BranchingDialogueProvider, DialogueManager, DialogueUI written by me. LLMFallbackProvider started from an AI-generated draft and adapted as above. XR Interaction Toolkit and TextMeshPro are Unity packages. Room geometry built from Unity primitives."]

References: [e.g. "OpenAI Chat Completions API docs; Unity XR Device Simulator docs; any papers from Assignment 1 you cite."]
--- END MY EVIDENCE ---