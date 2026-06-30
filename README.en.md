# Agent-M.A.F.-SDK (Sessions and State)

[Español](README.md) | [English](README.en.md)

This branch explains how to handle agent **sessions** and **state** with Microsoft Agent Framework in .NET.

## Branch goal

Show how to:

- Create and reuse agent sessions.
- Keep conversational context across messages.
- Persist chat history with Cosmos DB.
- Understand the `StateBag` role in each session.

## Sessions and state

![Sessions and state](docs/images/image7.png)

Key points:

- The session keeps state with `Microsoft.Agents.AI.AgentSessionStateBag`.
- The state implementation is thread-safe.
- Internally, it uses `ConcurrentDictionary`.

## Available session classes

![Session classes](docs/images/image6.png)

Summary:

- `ChatClientAgentSession` (`Microsoft.Agents.AI`): most common session for `ChatClientAgent`.
- `WorkflowSession` (`Microsoft.Agents.AI.Workflows`): multi-agent orchestration with checkpointing.
- `DurableAgentSession` (`Microsoft.Agents.AI.DurableTask`): persistence with Durable Task/durable entities.
- `A2AAgentSession` (`Microsoft.Agents.AI.A2A`): session for A2A protocol.
- `CopilotStudioAgentSession` (`Microsoft.Agents.AI.CopilotStudio`): Copilot Studio integration.
- `GitHubCopilotAgentSession` (`Microsoft.Agents.AI.GitHub.Copilot`): GitHub Copilot integration.

## Chat history flow

![Chat history](docs/images/image9.png)

In this project, the flow is:

1. A session is created with `CreateSessionAsync()`.
2. Messages are sent with `RunAsync(...)` or `RunStreamingAsync(...)` together with the session.
3. The agent uses `ChatHistoryProvider` to load and store chat history.
4. The session `StateBag` keeps useful state during the conversation.

![Chat history](docs/images/image8.png)

## Where this appears in code

In `Agent-M.A.F.-SDK/Program.cs`:

- `CosmosChatHistoryProvider` is configured as the history provider.
- It is assigned in `ChatClientAgentOptions.ChatHistoryProvider`.
- The session is created with `await aiAgent.CreateSessionAsync()`.
- The session is passed when executing the agent in streaming mode.

## Suggested prompts

- `what is the price for one hotel night in New York`
- `what is the daily travel allowance for New York`
- `question about expense policies`

## Note

To avoid conversation overlap, each session should have a unique combination of `tenantId`, `userId`, and `conversationId`.
