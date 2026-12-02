using System.Threading.Tasks;

public class BranchingDialogueProvider : IDialogueProvider
{
    public Task<DialogueNode> ResolveAsync(string input, string exhibitId, DialogueGraph graph)
        => Task.FromResult(graph.FindByKeyword(input, exhibitId));
}