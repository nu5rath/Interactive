// BranchingDialogueProvider.cs
using System.Threading.Tasks;

public class BranchingDialogueProvider : IDialogueProvider
{
    public Task<DialogueNode> ResolveAsync(string input, string exhibitId, DialogueGraph graph)
    {
        var node = graph.FindByKeyword(input, exhibitId);
        return Task.FromResult(node);
    }
}