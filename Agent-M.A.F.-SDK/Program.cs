using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ComponentModel;

var apiKey = Environment.GetEnvironmentVariable("YOUR_API_KEY");
var model = "gpt-5-nano";
// choose your client based on the model you want to use
var client = new OpenAIClient(apiKey);
ChatClient chatClient = client.GetChatClient(model);

//puedes usar estos promts for testing the skills ands tools
//var prompt = "cual es el precio de una noche en New York"; //first tool
//var prompt = "cual es el presupuesto de viaticos diario para viajar a New York"; //second tool
//var prompt = "pregunta sobre las politicas de gastos"; // skill read
string? prompt = null;

// proveedor que descubrirá automáticamente todas las skills
var skillsProvider = new AgentSkillsProviderBuilder()
    .UseFileSkill(Path.Combine(AppContext.BaseDirectory, "skills"))
    .Build();

// another model you can chage more options for the agent
ChatClientAgentOptions options = new()
{
    //for skills
    AIContextProviders = [
       skillsProvider
    ],
    ChatOptions = new ChatOptions
    {
        Instructions = """
        eres un agente que ayuda a responder preguntas sobre presupuestos de hoteles en diferentes ciudades. 
        y sobre sus politicas de viajes. no contestes nada relacionado a otra cosa.
        no sugieras nada mas. no preguntes nada mas. contesta de foroma concisa.
        usa las herremientas que tengas disponibles.
        """,
        MaxOutputTokens = 1500,
        RawRepresentationFactory = _ => new ChatCompletionOptions()
        {
            ReasoningEffortLevel = ChatReasoningEffortLevel.Low,
        },
        //for tools
        Tools = [ 
          AIFunctionFactory.Create(GetHotelMaxBudget),
          AIFunctionFactory.Create(GetAllowancePerDay)
        ]
    }
};

ChatClientAgent aiAgent = new(chatClient.AsIChatClient(), options);

while (true)
{
    //puedes usar los propmt de ejemplo para probar las skills y herramientas
    Console.WriteLine("Propmt:");
    prompt = Console.ReadLine();

    var content = new List<AIContent>
    {
        new TextContent(prompt),
    };

    var menssage = new Microsoft.Extensions.AI.ChatMessage(ChatRole.User, content);

    await foreach (AgentResponseUpdate item in aiAgent.RunStreamingAsync(menssage))
    {
        Console.WriteLine(item.Text);
        if (item.Contents.Any() && item.Contents[0] is UsageContent usageContent)
            PrintUsage(usageContent.Details);
        if (item.Contents.Any() && item.Contents[0] is FunctionCallContent functionCallContent)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            foreach (FunctionCallContent fcc in item.Contents)
            {
                Console.WriteLine(fcc.CallId);
                Console.WriteLine($"Function Call: {fcc.Name}");
                foreach (var argument in fcc.Arguments!)
                    Console.WriteLine($"Argument: {argument.Key} = {argument.Value}");
            }
            Console.ForegroundColor = ConsoleColor.Gray;
        }
        if (item.Contents.Any() && item.Contents[0] is FunctionResultContent functionResultContent)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            foreach (FunctionResultContent frc in item.Contents)
            {
                Console.WriteLine(frc.CallId);
                Console.WriteLine(frc.Result);
            }
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }
}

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

//simple tools
Money GetHotelMaxBudget(string cityName) => cityName switch
{
    "New York" => new Money(500m),
    "Los Angeles" => new Money(400m),
    "Chicago" => new Money(300m),
    _ => new Money(200m)
};

//tools with descriptions for the agent to understand better
[Description("Get the daily allowance for a specific city.")]
Money GetAllowancePerDay([Description("The name of the city.")] string cityName) => cityName switch
{
    "New York" => new Money(100m),
    "Los Angeles" => new Money(80m),
    "Chicago" => new Money(60m),
    _ => new Money(50m)
};

record Money (decimal Amount, string Currency = "USD");

