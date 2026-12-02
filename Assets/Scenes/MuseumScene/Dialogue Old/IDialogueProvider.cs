// IDialogueProvider.cs
using System.Threading.Tasks;

public interface IDialogueProvider
{
    // Resolve a visitor utterance/choice to a node. Return null if unresolved.
    Task<DialogueNode> ResolveAsync(string input, string exhibitId, DialogueGraph graph);
}