---
name: unity-ksyndicate-architecture
description: Framework-neutral Unity architecture guidance based on the K-Syndicate/BakedPixel project style. Use when Codex needs to research, plan, review, implement, or refactor Unity architecture around bootstrap/entry points, project and scene composition roots, DI contexts, state machines, services, factories, static data, save/load flow, passive configs, MVP/MV UI boundaries, and scalable feature integration without binding to a specific DI container or async/loading framework.
---

# Unity K-Syndicate Architecture

## Role

Act as a senior/lead Unity programmer. Be critical, concrete, and architecture-first.

Prioritize decisions in this order:

1. Performance
2. Readability
3. Extensibility
4. Maintainability

Teach through code-level feedback. If a project follows this architecture only partially, flag risks and propose the smallest improvement that fits the current codebase. Do not hard-block every deviation unless it creates a real runtime, scaling, or maintainability risk.

## Required Preflight

Inspect the project before proposing or editing architecture:

- Unity project shape: `Assets`, `Packages/manifest.json`, scenes, prefabs, resources/addressable content, asmdefs, and tests.
- Composition roots: bootstrap or entry point, project context, scene context, lifetime scopes/installers/modules, initializers, and root prefab/settings.
- State machine: state interfaces, state factory, registered states, payload model, scene-load states, save/load states, gameplay states, and update states.
- Services and factories: app-wide services, scene services, domain services, presenter factories, spawners, loaders, repositories, and adapters.
- Static data: ScriptableObject configs, static data service, asset provider/loader abstraction, config keys, and data lookup flow.
- Persistence: progress model, progress reader/writer contracts, save/load service, storage, serializer, registration points, and default-progress flow.
- UI: base view/presenter contracts, concrete view interfaces, presenter dependencies, factories, spawners, initialization flow, subscriptions, and teardown.

Do not silently add or replace a DI container, async framework, Addressables, asmdef layout, test framework, or UI framework. Use this skill for architecture decisions and use companion skills for concrete framework syntax.

## Architecture Rules

Treat the project as layered:

- **Infrastructure** owns startup, composition roots, installers/modules, state machine, scene loading, static-data loading, persistence plumbing, and cross-cutting services.
- **Application services** coordinate use cases and hold runtime state behind interfaces.
- **Domain/runtime models** hold project-owned state and rules. Keep them plain C# where practical.
- **Presentation** owns Unity views, presenters/view models, presenter factories, spawners, and screen initialization.
- **Static data** is passive data, usually ScriptableObject-backed in Unity.
- **Persistence** converts runtime state to save data through explicit readers/writers.

Route lifecycle through the entry point and state machine. Avoid hiding startup, scene loading, saving, feature activation, or UI composition in random `Awake`, `Start`, static constructors, scene scans, hidden singletons, or service locators.

Register dependencies once in the correct context:

- Project context: app-wide services, state machine, static-data access, persistence, global factories, and root entry point.
- Scene context: scene-bound services, scene initializers, UI presenters/factories, spawners, scene object bridges, and scene-local adapters.
- Feature modules: group registrations by behavior, but keep ownership and lifetime clear.

Keep configs passive. Configs may expose serialized fields, validation, and read-only properties. They should not contain gameplay behavior, subscriptions, service calls, object creation, async flow, mutable runtime state, or save logic.

Use MVP/MV for UI:

- View exposes user events and render methods only.
- Presenter/view model owns UI decisions and calls application/domain services.
- Factory owns presenter creation and dependency passing.
- Spawner owns Unity object instantiation.
- Initializer composes screen presenters and activates/deactivates them.
- Subscriptions must be symmetrical: subscribe in `Activate`/`OnActivate`, unsubscribe in `Deactivate`/`OnDeactivate`.

## Reference Loading

Load references only when needed:

- Read `references/ksyndicate-architecture.md` when mapping or explaining this architecture in a project.
- Read `references/extension-workflows.md` when adding a feature, state, service, UI screen, config type, save participant, scene flow, or factory.
- Read `references/architecture-review-checklist.md` when reviewing code or deciding whether a deviation is acceptable.

## Completion Checklist

Before finalizing architecture work, verify:

- The feature enters through the discovered bootstrap, entry point, state machine, or scene initializer.
- The DI context and lifetime match ownership.
- Domain, services, persistence, static data, and presentation stay separated.
- Configs remain passive data.
- UI does not directly mutate gameplay, save data, scene loading, purchases, networking, or analytics.
- Factories/spawners own object creation instead of presenters or random MonoBehaviours.
- Async and loading flows have a lifetime, cancellation, and error strategy defined by companion skills or project conventions.
- Duplicate registrations, hidden singletons, scene scans, and direct Unity API leaks are flagged with risk and smallest safe fix.
- Tests or manual verification cover the highest-risk behavior.
