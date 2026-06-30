# Agent-M.A.F.-SDK (Esencial)

[Español](README.md) | [English](README.en.md)

Proyecto base para aprender **Microsoft Agent Framework (MAF)** en .NET, con ejemplos mínimos y prácticos usando `Microsoft.Agents.AI.OpenAI`.
Este repositorio está organizado en varias ramas: esta rama cubre lo esencial y además existen dos ramas adicionales enfocadas en temas específicos del agente.

## ¿Qué es Microsoft Agent Framework?

Microsoft Agent Framework es la evolución unificada de ideas de **Semantic Kernel** y **AutoGen** para construir agentes de IA.

- Open Source
- Soporte para .NET y Python
- Basado en `Microsoft.Extensions.AI` (en .NET)


![Microsoft Agent Framework](docs/images/image1.png)

## Enfoque de este repositorio

Este repo cubre **lo esencial**:

- Crear y ejecutar un `ChatClientAgent`
- Respuesta normal y en streaming
- Uso de tokens (input/output/reasoning)
- Salida estructurada tipada
- Mensajes con múltiples contenidos (texto + archivo/PDF)

Más adelante se puede extender en otra rama con escenarios avanzados (orquestación multi-agente, workflows durables, memoria, herramientas, etc.).

## Concepto clave: `AIAgent`

`AIAgent` es la clase base abstracta para agentes en `Microsoft.Agents.AI`.

API común:

- Ejecución del agente
- Id, nombre y descripción
- Manejo de sesiones

Tipos de agente que suelen aparecer en el ecosistema:

- `ChatClientAgent`
- `DelegatingAIAgent`
- `A2AAgent`
- `DurableAIAgent`
- `GitHubCopilotAgent`
- `CopilotStudioAgent`
- `PurviewAgent`

![Clase AIAgent](docs/images/image3.png)

## Referencias de paquetes (visión rápida)

Relación conceptual de dependencias:

- `Microsoft.Extensions.AI.Abstractions` (base)
- `Microsoft.Extensions.AI`
- `Microsoft.Agents.AI.Abstractions`
- `Microsoft.Agents.AI`
- `Microsoft.Agents.AI.OpenAI`
- `Microsoft.Agents.AI.Workflows`

En este proyecto se usa directamente:

- `Microsoft.Agents.AI.OpenAI` (v1.11.0)

![Referencias de paquetes](docs/images/image2.png)

## Requisitos

- .NET 10 SDK
- Una clave API compatible con OpenAI/Azure OpenAI para este ejemplo, pero puedes usar cualquier proveedor de `Microsoft.Extensions.AI` (Azure OpenAI, OpenAI, etc.).

## Qué ver en `Program.cs`

- `RunAsync(prompt)` para respuesta directa.
- `RunStreamingAsync(prompt)` para streaming.
- `RunAsync<IEnumerable<LargestCityResponse>>()` para salida estructurada.
- Ejemplo de mensaje con contenido múltiple (`TextContent` + `DataContent` PDF).

### Tipos de contenido

![Tipos de contenido](docs/images/image4.png)

## Estado

Este repositorio está orientado a una **base esencial** de MAF. Ideal para entender el núcleo antes de pasar a patrones más avanzados.

Además de esta rama, puedes revisar:

- Una rama dedicada a **Skills y Tools**.
- Una rama dedicada a **Sessions y States del agente**.
