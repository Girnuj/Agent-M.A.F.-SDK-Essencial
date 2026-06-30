# Agent-M.A.F.-SDK (Sesiones y Estados)

[Español](README.md) | [English](README.en.md)

Esta rama explica cómo manejar **sesiones** y **estado del agente** con Microsoft Agent Framework en .NET.

## Objetivo de esta rama

Mostrar cómo:

- Crear y reutilizar sesiones del agente.
- Mantener contexto conversacional entre mensajes.
- Persistir historial de chat con Cosmos DB.
- Entender el rol del `StateBag` en cada sesión.

## Sesiones y estado

![Sesiones y estado](docs/images/image7.png)

Puntos clave:

- La sesión mantiene estado con `Microsoft.Agents.AI.AgentSessionStateBag`.
- El estado es thread-safe.
- Internamente usa `ConcurrentDictionary`.

## Clases de sesión disponibles

![Clases de sesión](docs/images/image6.png)

Resumen:

- `ChatClientAgentSession` (`Microsoft.Agents.AI`): sesión más común para `ChatClientAgent`.
- `WorkflowSession` (`Microsoft.Agents.AI.Workflows`): orquestación multiagente con checkpointing.
- `DurableAgentSession` (`Microsoft.Agents.AI.DurableTask`): persistencia con Durable Task/entidades durables.
- `A2AAgentSession` (`Microsoft.Agents.AI.A2A`): soporte para protocolo A2A.
- `CopilotStudioAgentSession` (`Microsoft.Agents.AI.CopilotStudio`): integración con Copilot Studio.
- `GitHubCopilotAgentSession` (`Microsoft.Agents.AI.GitHub.Copilot`): integración con GitHub Copilot.

## Flujo de historial de chat

![Histórico de chat](docs/images/image9.png)

En este proyecto el flujo es:

1. Se crea una sesión con `CreateSessionAsync()`.
2. Se envían mensajes con `RunAsync(...)` o `RunStreamingAsync(...)` junto a la sesión.
3. El agente usa `ChatHistoryProvider` para recuperar y guardar historial.
4. El `StateBag` de la sesión conserva estado útil durante la conversación.

![Histórico de chat](docs/images/image8.png)

## Dónde verlo en el código

En `Agent-M.A.F.-SDK/Program.cs`:

- Se configura `CosmosChatHistoryProvider` como proveedor de historial.
- Se asigna en `ChatClientAgentOptions.ChatHistoryProvider`.
- Se crea la sesión con `await aiAgent.CreateSessionAsync()`.
- Se pasa la sesión al ejecutar el agente en streaming.

## Prompts sugeridos

- `cual es el precio de una noche en New York`
- `cual es el presupuesto de viaticos diario para viajar a New York`
- `pregunta sobre las politicas de gastos`

## Nota

Para evitar cruces de conversaciones, cada sesión debe tener una combinación única de `tenantId`, `userId` y `conversationId`.
