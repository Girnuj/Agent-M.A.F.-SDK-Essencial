# Agent-M.A.F.-SDK (Essential)

[Español](README.md) | [English](README.en.md)

Base project to learn **Microsoft Agent Framework (MAF)** in .NET, with minimal and practical examples using `Microsoft.Agents.AI.OpenAI`.
This repository is organized into multiple branches: this one covers the essentials, and there are two additional branches focused on specific agent topics.

## What is Microsoft Agent Framework?

Microsoft Agent Framework is the unified evolution of ideas from **Semantic Kernel** and **AutoGen** to build AI agents.

- Open Source
- Support for .NET and Python
- Built on `Microsoft.Extensions.AI` (in .NET)

![Microsoft Agent Framework](docs/images/image1.png)

## Repository focus

This repo covers the **essentials**:

- Create and run a `ChatClientAgent`
- Standard and streaming responses
- Token usage (input/output/reasoning)
- Typed structured output
- Messages with multiple content types (text + file/PDF)

Later, this can be extended in another branch with advanced scenarios (multi-agent orchestration, durable workflows, memory, tools, etc.).

## Key concept: `AIAgent`

`AIAgent` is the abstract base class for agents in `Microsoft.Agents.AI`.

Common API:

- Agent execution
- Id, name, and description
- Session management

Agent types commonly seen in the ecosystem:

- `ChatClientAgent`
- `DelegatingAIAgent`
- `A2AAgent`
- `DurableAIAgent`
- `GitHubCopilotAgent`
- `CopilotStudioAgent`
- `PurviewAgent`

![AIAgent class](docs/images/image3.png)

## Package references (quick view)

Conceptual dependency relationship:

- `Microsoft.Extensions.AI.Abstractions` (base)
- `Microsoft.Extensions.AI`
- `Microsoft.Agents.AI.Abstractions`
- `Microsoft.Agents.AI`
- `Microsoft.Agents.AI.OpenAI`
- `Microsoft.Agents.AI.Workflows`

This project directly uses:

- `Microsoft.Agents.AI.OpenAI` (v1.11.0)

![Package references](docs/images/image2.png)

## Requirements

- .NET 10 SDK
- An API key compatible with OpenAI/Azure OpenAI for this sample, though you can use any `Microsoft.Extensions.AI` provider (Azure OpenAI, OpenAI, etc.).

## What to review in `Program.cs`

- `RunAsync(prompt)` for direct response.
- `RunStreamingAsync(prompt)` for streaming.
- `RunAsync<IEnumerable<LargestCityResponse>>()` for structured output.
- Example of a multi-content message (`TextContent` + `DataContent` PDF).

### Content types

![Content types](docs/images/image4.png)

## Status

This repository is focused on an **essential MAF** foundation. Ideal to understand the core before moving to advanced patterns.

In addition to this branch, you can explore:

- A branch focused on **Skills and Tools**.
- A branch focused on **Agent Sessions and States**.
