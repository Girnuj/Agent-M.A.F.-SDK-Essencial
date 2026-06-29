using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;

var apiKey = Environment.GetEnvironmentVariable("YOUR_API_KEY");
var model = "gpt-5-nano";
// choose your client based on the model you want to use
var client = new OpenAIClient(apiKey);
ChatClient chatClient = client.GetChatClient(model);
var prompt = "Write a short story about a robot learning to love.";

// another model you can chage more options for the agent
ChatClientAgentOptions options = new()
{
    ChatOptions = new ChatOptions
    {
        MaxOutputTokens = 1500,
        RawRepresentationFactory = _ => new ChatCompletionOptions()
        {
            //for 0 cost reasing
            ReasoningEffortLevel = ChatReasoningEffortLevel.Minimal,
        }
    }
};

ChatClientAgent aiAgent = new(chatClient.AsIChatClient(), options);

AgentResponse response = await aiAgent.RunAsync(prompt);

//mode Normal
//Console.WriteLine(response.FinishReason.Value);
//Console.WriteLine();
//Console.WriteLine(response.Text);
//PrintUsage(response.Usage!);

//modo Streming
await foreach (AgentResponseUpdate item in aiAgent.RunStreamingAsync(prompt))
{
    Console.WriteLine(item.Text);
    if (item.Contents.Any() && item.Contents[0] is UsageContent usageContent)
        PrintUsage(usageContent.Details);
}

#region structured output example
//structured output example
ChatClientAgent aiAgent2 = new(chatClient.AsIChatClient(), options);
AgentResponse<IEnumerable<LargestCityResponse>> response2 = await aiAgent2.RunAsync<IEnumerable<LargestCityResponse>>("top 10 ciudades mas grandes");
foreach (var city in response2.Result)
    Console.WriteLine($"City: {city.Name}, Area: {city.Area}");
Console.WriteLine(response2.Text);
#endregion


#region a message with multiple types of content

var imageBit = await File.ReadAllBytesAsync("path_to_your_pdf_for_example.pdf");
var rom = new ReadOnlyMemory<byte>(imageBit);

var content = new List<AIContent>
{
    new TextContent("ask about the PDF content"),
    new DataContent(rom, "application/pdf")
};

var menssage = new Microsoft.Extensions.AI.ChatMessage(ChatRole.User, content);

await foreach (AgentResponseUpdate item in aiAgent.RunStreamingAsync(menssage))
{
    Console.WriteLine(item.Text);
    if (item.Contents.Any() && item.Contents[0] is UsageContent usageContent)
        PrintUsage(usageContent.Details);
}
#endregion








//utils detailed usage
void PrintUsage(UsageDetails usage)
{
    Console.WriteLine();
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Total Token Count: {usage.TotalTokenCount}");
    Console.WriteLine($"Input Token Count: {usage.InputTokenCount}");
    Console.WriteLine($"Output Token Count: {usage.OutputTokenCount}");
    Console.WriteLine($"Reasoning Token Count: {usage.ReasoningTokenCount}");
    Console.ForegroundColor = ConsoleColor.Gray;
}
record LargestCityResponse(string Name, decimal Area);

