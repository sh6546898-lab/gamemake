# Technical Preferences

<!-- project.yaml at the repo root is the machine-readable source of truth for
     engine, specialists, naming, performance, platform, and testing.framework.
     This file is the human-readable LEGACY FALLBACK: agents and skills resolve
     each key from project.yaml first and fall back here only when the
     project.yaml key is absent. /setup-engine dual-writes both.
     Forbidden patterns and allowed libraries are NOT migrated — they live only
     in this file. Populated by /setup-engine; updated as decisions are made. -->

## Engine & Language

- **Engine**: Unity 6000.3.28f1 (6.3 LTS)
- **Language**: C#
- **Rendering**: URP (2D Renderer — Universal 2D template)
- **Physics**: PhysX (2D physics: Box2D via Physics2D)

## Input & Platform

<!-- Written by /setup-engine. Read by /ux-design, /ux-review, /test-setup, /team-ui, and /dev-story -->
<!-- to scope interaction specs, test helpers, and implementation to the correct input methods. -->

- **Target Platforms**: Mobile — Android first (iOS later)
- **Input Methods**: Touch
- **Primary Input**: Touch
- **Gamepad Support**: None
- **Touch Support**: Full
- **Platform Notes**: Portrait/landscape TBD with the brief. No hover-only interactions; touch targets sized for fingers; respect device safe areas.

## Naming Conventions

- **Classes**: PascalCase (e.g., `PlayerController`)
- **Variables**: public fields/properties PascalCase (`MoveSpeed`); private fields _camelCase (`_moveSpeed`)
- **Signals/Events**: PascalCase `On<Event>` (e.g., `OnDamaged`)
- **Files**: PascalCase matching class (`PlayerController.cs`)
- **Scenes/Prefabs**: PascalCase
- **Constants**: PascalCase or UPPER_SNAKE_CASE

## Performance Budgets

- **Target Framerate**: 30fps (low-end phones first)
- **Frame Budget**: 33.3ms
- **Draw Calls**: [TO BE CONFIGURED]
- **Memory Ceiling**: [TO BE CONFIGURED]

## Testing

- **Framework**: Unity Test Framework (NUnit) — Edit Mode for logic, Play Mode for scene behaviour
- **Minimum Coverage**: [TO BE CONFIGURED]
- **Required Tests**: Balance formulas, gameplay systems, networking (if applicable)

## Architecture Principles

**SOLID is a hard requirement for all game code** (user decision, 2026-12-16):
- **S** — one reason to change per class; MonoBehaviours are thin adapters, game rules live in plain C# classes
- **O** — extend behaviour through new types (interfaces, strategies, ScriptableObject data), not by editing switch chains
- **L** — implementations of an interface are interchangeable without callers checking the concrete type
- **I** — small, role-specific interfaces over one large one
- **D** — depend on interfaces; dependencies are passed in (constructor or a composition root), never located globally

## Forbidden Patterns

<!-- Add patterns that should never appear in this project's codebase -->
- Singletons and static mutable global state (`Instance`, static managers) — inject dependencies instead (SOLID-D)
- Game rules written directly in MonoBehaviour `Update`/callbacks where they cannot be unit-tested without a scene (SOLID-S)
- `FindObjectOfType` / `GameObject.Find` for wiring dependencies (SOLID-D)
- Type checks on concrete classes (`is`/`as` on implementations) to branch behaviour (SOLID-L/O)

## Allowed Libraries / Addons

<!-- Add approved third-party dependencies here -->
- [None configured yet — add as dependencies are approved]

## Architecture Decisions Log

<!-- Quick reference linking to full ADRs in docs/architecture/ -->
- [No ADRs yet — use /architecture-decision to create one]

## Engine Specialists

<!-- Written by /setup-engine when engine is configured. -->
<!-- Read by /code-review, /architecture-decision, /architecture-review, and team skills -->
<!-- to know which specialist to spawn for engine-specific validation. -->

- **Primary**: unity-specialist
- **Language/Code Specialist**: unity-specialist (C# review — primary covers it)
- **Shader Specialist**: unity-shader-specialist (Shader Graph, HLSL, URP/HDRP materials)
- **UI Specialist**: unity-ui-specialist (UI Toolkit UXML/USS, UGUI Canvas, runtime UI)
- **Additional Specialists**: unity-dots-specialist (ECS, Jobs system, Burst compiler), unity-addressables-specialist (asset loading, memory management, content catalogs)
- **Routing Notes**: Invoke primary for architecture and general C# code review. Invoke DOTS specialist for any ECS/Jobs/Burst code. Invoke shader specialist for rendering and visual effects. Invoke UI specialist for all interface implementation. Invoke Addressables specialist for asset management systems.

### File Extension Routing

<!-- Skills use this table to select the right specialist per file type. -->
<!-- If a row says [TO BE CONFIGURED], fall back to Primary for that file type. -->

| File Extension / Type | Specialist to Spawn |
|-----------------------|---------------------|
| Game code (.cs files) | unity-specialist |
| Shader / material files (.shader, .shadergraph, .mat) | unity-shader-specialist |
| UI / screen files (.uxml, .uss, Canvas prefabs) | unity-ui-specialist |
| Scene / prefab / level files (.unity, .prefab) | unity-specialist |
| Native extension / plugin files (.dll, native plugins) | unity-specialist |
| General architecture review | unity-specialist |
