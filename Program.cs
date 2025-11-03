// See https://aka.ms/new-console-template for more information
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

Console.WriteLine("Hello, World!");
IChatClient chatClient = new ChatClient("gpt-4o-mini", new System.ClientModel.ApiKeyCredential("YOUR_GITHUB_API_KEY"),
    new OpenAIClientOptions
    {
        Endpoint = new Uri("https://models.github.ai/inference")
    }).AsIChatClient();

string codeQualityReviewerAgentInstructions = """
You are a senior C# code reviewer.
Review the provided C# code for readability, maintainability, performance, and adherence to clean code principles.

Identify potential improvements related to:
- Code structure and naming conventions
- Duplication, complexity, and clarity
- SOLID and design pattern violations
- Async usage, error handling, and resource management
- Testability and separation of concerns

Give a brief summary with a quality rating (Excellent / Good / Needs Refactor).

Example output:
Quality: Needs Refactor
Feedback: Method is too large and violates SRP; consider extracting logic into smaller private methods. Use dependency injection instead of static calls.
""";

// Code Review Agent
AIAgent codeQualityReviewerAgent = new ChatClientAgent(
    chatClient,
    new ChatClientAgentOptions
    {
        Name = "QualityReviewerAgent",
        Instructions = codeQualityReviewerAgentInstructions
    });



AIAgent workflowAgent = AgentWorkflowBuilder
    .BuildSequential(codeQualityReviewerAgent)
    .AsAgent();

var baseDir = Directory.GetCurrentDirectory();
var codePath = Path.Combine(baseDir, "MyService.cs");
var code = File.ReadAllText(codePath);
var review = await workflowAgent.RunAsync(code);

// === Display Output ===
Console.WriteLine("=== Code Review Summary ===");
Console.WriteLine(review.Text);
Console.ReadLine();
