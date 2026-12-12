# CODING STANDARDS — GrandStrategy (defined 2026-12-06, D-93)

STATUS: the standards are DEFINED. NO CODE is written until the user explicitly asks to start coding.
The toolchain in section 6 is a PLAN: nothing is installed yet; it is set up when coding starts.

Applies to every C# file of the simulation core, the console prototype and its tests (later: Unity scripts).
Base: Microsoft C# coding conventions. Rules below override them. Values are identical to the Alien Last Stand standards.
Every rule is enforced by a tool (section 6). A rule nobody checks is not a rule.

## 1. Hard limits (build fails when broken)
| Rule | Limit |
|------|-------|
| Lines per method / property / lambda body | ≤ 30 |
| Lines per file | ≤ 200 |
| Public types per file | 1 (file name == type name) |
| Parameters per method | ≤ 4 (more → a struct) |
| Cyclomatic complexity per method | ≤ 10 |
| Nesting depth | ≤ 3 |
| Line length | ≤ 120 chars |
| Identifier length (locals, params, fields, lambda params, loop counters, types, methods) | ≥ 3 chars. Allowed short names: `id`, `hp`, `xp`, `ui` |
| Comments (`//`, `/* */`, `///`, `#region`) | 0. Code must explain itself through names |
| Dead code: unused usings, locals, params, private and public members, types, files | 0 |
| Compiler warnings | 0 (warnings are errors) |

## 2. Naming
- Types, methods, properties, events, constants, enum values: `PascalCase`.
- Locals and parameters: `camelCase`. Private fields: `_camelCase`.
- Interfaces `IName`. Booleans read as questions: `isDead`, `hasTarget`, `canTrade`.
- Methods are verbs (`ResolveFrontBattle`), types are nouns (`SupplyRoute`). No abbreviations except the allowed short names.

## 3. Simulation rules (plain C# / .NET console prototype)
- No public fields. Expose read-only properties.
- No magic numbers. Tunables, content (technologies, laws, resources, recipes, needs, modifiers, actions) are data (JSON), never code (AGENTS: emergent principle).
- Deterministic: one seeded random source passed in; no `DateTime.Now`, no unseeded `Random`, no static mutable state.
- Pure rules are plain classes with unit tests written first.
- Composition over inheritance. No singletons. One composition root wires the modules together.
- No event bus. A module exposes plain C# `event`s; the composition root subscribes.
- The simulation core never references UI, rendering, console output or Unity.
- Unity rules (no `Find`/`GetComponent`/LINQ/allocations in per-frame code, pooling, `[SerializeField] private`, ScriptableObject data, asmdef) apply LATER, when the Unity phase starts. Only then the Unity-specific section of the Alien standards is adopted; the core stays free of Unity types.

## 4. Modules (one .NET project/assembly each; arrows = allowed references, no cycles)
```
Core  <──  Economy  <──  Trade
  ^          ^   ^─────  War (fronts, supply routes, military stocks)
  |          |
  |          ^──────── Society (groups, needs, Stabilitas, power, Arah Negara)
  ^──  Actors (decision engine, leaders, policy levers)
  ^──  Events (global events, climate)
  ^──  Data (JSON loading, validation)
Sim (composition root) ──> every module above
Console (prototype host, output, logs, CSV) ──> Sim
Tests ──> the module under test
```
| Module | Assembly | Owns |
|--------|----------|------|
| Core | `GS.Core` | stocks, recipes, modifiers, needs, seeded random, tick scheduler, shared data types |
| Economy | `GS.Economy` | sectors, production, reserves, state finance, debt (lender trust) |
| Trade | `GS.Trade` | trade categories, automatic import/export, supplier choice, national reserves |
| Society | `GS.Society` | four groups, satisfaction, power weights, Stabilitas, Arah Negara |
| Actors | `GS.Actors` | decision engine, leader rotation and traits, policy levers |
| War | `GS.War` | fronts between countries, battles, supply routes, ammo/fuel/equipment stocks, peace terms |
| Events | `GS.Events` | global events, climate chain |
| Data | `GS.Data` | JSON content loading and validation |
| Sim | `GS.Sim` | composition root, world setup, tick loop |
| Console | `GS.Console` | prototype host: logs, CSV, chronicle, causal trace output |
| Tests | `GS.Tests.<Module>` | unit tests per module |

Module list is a starting point and may be adjusted when the prototype is designed; the rules (one assembly per module, arrows only downward, no cycles, core free of presentation) do not change.

## 5. Folder structure
```
src/<Module>/            one folder and one .csproj per module
tests/<Module>.Tests/    unit tests
data/                    JSON content (resources, recipes, needs, laws, technologies, countries)
tools/lint/              lint script and rule checker
```

## 6. Toolchain (PLAN: to be installed when coding starts; nothing installed now)
| Job | Tool |
|-----|------|
| Formatter | `dotnet format` (or CSharpier, pinned in `.config/dotnet-tools.json`), printWidth 120 |
| Linter | Roslyn analyzers (Microsoft.CodeAnalysis.NetAnalyzers, StyleCop.Analyzers, Roslynator, SonarAnalyzer.CSharp); severities and naming in `.editorconfig`; `TreatWarningsAsErrors` on |
| Sonar thresholds | file ≤ 200 lines (S104), params ≤ 4 (S107), nesting ≤ 3 (S134), line ≤ 120 (S103), complexity ≤ 10 (S3776) |
| Limits analyzers cannot express (method length, name length, comments, cross-file dead code) | a checker script (`tools/lint/check_rules.py` with tree-sitter C#, or an equivalent Roslyn-based tool) with its own self-test |
| Dead code | IDE0051/IDE0052/IDE0059/IDE0060 + CS0168/0169/0219 + the checker for cross-file usage |
| Module references | project references reviewed by the checker against the arrows in section 4 (cycles = failure) |
| Everything at once | `tools/lint/lint.ps1`; exit ≠ 0 on any warning or violation |
| Gate | pre-commit hook (`core.hooksPath`) runs the lint script when `.cs`/`.csproj`/`.editorconfig` are staged |

## 7. Workflow
1. Plan the change, list touched modules.
2. Write the unit test for any pure rule first.
3. Smallest code that passes.
4. Lint script green.
5. Run the headless simulation (several seeds) and check the output.

## Platform: Android (Unity phase)
The Unity phase targets Android only (D-107). The simulation core stays plain C# and headless; the console prototype runs on PC. All rules in this file are unchanged.
