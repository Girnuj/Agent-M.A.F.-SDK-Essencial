# Agent-M.A.F.-SDK (Advanced)

[Español](README.md) | [English](README.en.md)

This branch contains the **advanced** version of the agent to learn, in a practical way, how to integrate **tools** and **skills** with Microsoft Agent Framework in .NET.

## Branch goal

Build an agent that:

- Responds with streaming output.
- Uses local tools (function calling).
- Uses a file-based skill for expense policy questions.
- Shows function calls, function results, and token usage.

## Tool usage flow

![Tool usage flow](docs/images/image5.png)

## Tech stack

- .NET 10
- `Microsoft.Agents.AI.OpenAI` (v1.11.0)
- `Microsoft.Extensions.AI`
- `OpenAI` SDK

## Main structure

```text
Agent-M.A.F.-SDK/
├─ Agent-M.A.F.-SDK/
│  ├─ Program.cs
│  └─ skills/
│     └─ expense-report/
│        ├─ SKILL.md
│        └─ references/
│           └─ POLICY_FAQ.md
├─ docs/
│  └─ images/
│     └─ image5.png
└─ README.en.md
```

## Included skills and tools

### Tools in `Program.cs`

- `GetHotelMaxBudget(string cityName)`
- `GetAllowancePerDay(string cityName)`

### Expense policy skill

- `skills/expense-report/SKILL.md`
- Reference: `skills/expense-report/references/POLICY_FAQ.md`

## Requirements

- .NET 10 SDK
- Environment variable with your API key:

```powershell
$env:YOUR_API_KEY="your_api_key"
```

## Run

```powershell
dotnet run --project .\Agent-M.A.F.-SDK\Agent-M.A.F.-SDK.csproj
```

## Test prompts

- `what is the hotel price for one night in New York`
- `what is the daily travel allowance for New York`
- `question about expense policies`

## What to observe in the output

- Function invocation (`FunctionCallContent`).
- Function result (`FunctionResultContent`).
- Token metrics (`UsageDetails`).

## Note

The agent instruction is focused on hotel budgets, daily allowances, and travel policies to keep answers within the intended domain.
