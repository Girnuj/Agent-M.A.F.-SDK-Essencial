# Agent-M.A.F.-SDK (Advanced)

[Español](README.md) | [English](README.en.md)

Esta rama muestra la versión **advanced** del agente para aprender, de forma práctica, cómo integrar **tools** y **skills** con Microsoft Agent Framework en .NET.

## Objetivo de esta rama

Implementar un agente que:

- Responda en streaming.
- Use herramientas locales (function calling).
- Use una skill de archivo para políticas de gastos.
- Muestre llamadas a funciones, resultados y uso de tokens.

## Flujo de uso de herramientas

![Uso de herramientas](docs/images/image5.png)

## Estructura principal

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
└─ README.md
```

## Skills y herramientas incluidas

### Tools en `Program.cs`

- `GetHotelMaxBudget(string cityName)`
- `GetAllowancePerDay(string cityName)`

### Skill de políticas

- `skills/expense-report/SKILL.md`
- Referencia: `skills/expense-report/references/POLICY_FAQ.md`

## Prompts de prueba

- `cual es el precio de una noche en New York`
- `cual es el presupuesto de viaticos diario para viajar a New York`
- `pregunta sobre las politicas de gastos`

## Qué observar en la salida

- Invocación de función (`FunctionCallContent`).
- Resultado de función (`FunctionResultContent`).
- Uso de la skill (`SkillContent`).
- Métricas de tokens (`UsageDetails`).

## Nota

La instrucción del agente está enfocada en presupuestos de hotel, viáticos y políticas de viaje para mantener respuestas acotadas al dominio.
