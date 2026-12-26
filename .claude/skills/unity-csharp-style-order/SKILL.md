---
name: unity-csharp-style-order
description: Unity C# style and class ordering rules for naming, formatting, serialized fields, namespaces, StyleCop SA1201 member order, Unity lifecycle execution order, empty Unity message removal, modern syntax version-gating, and safe readable code layout. Use when editing, reviewing, or refactoring MonoBehaviours, services, presenters, ScriptableObjects, editor tools, generated C# code, or any class layout/style issue.
---

# Unity CSharp Style Order

## Naming And Formatting

Apply consistent C# style:

- Use PascalCase for classes, structs, enums, methods, properties, events, and delegates.
- Prefix interfaces with `I`.
- Use `_camelCase` for private and protected fields.
- Use `camelCase` for parameters and locals.
- Use `[SerializeField] private` for Inspector exposure instead of public fields.
- Put every production script in a namespace that matches the project or feature structure.
- Use Allman braces if the project has no stricter local style.
- Remove unused `using` directives.
- Avoid `#region`; allow it only for interface implementation grouping in large legacy files.

Prefer constants, typed keys, `nameof`, serialized references, or generated IDs over magic strings and magic numbers.

## Class Member Order

Follow StyleCop SA1201 order inside every class:

1. `const` fields
2. `static readonly` fields
3. `static` fields
4. `readonly` fields
5. Private fields
6. Properties
7. Constructors / destructors
8. Public methods
9. Protected methods
10. Private methods
11. Nested types

Within the same group, order by visibility:

`public -> protected -> internal -> private`

## Unity Lifecycle Override

Place Unity event methods above ordinary methods even when their visibility would normally place them lower.

Order Unity event methods by execution order:

`Awake -> OnEnable -> Start -> Update -> FixedUpdate -> LateUpdate -> OnDisable -> OnDestroy`

Keep `OnEnable` and `OnDisable` close only when that improves readability, but never move them earlier than their lifecycle position.

Remove empty Unity messages such as empty `Update`, `FixedUpdate`, `LateUpdate`, `OnEnable`, or `OnDisable`.

## Component Style

Keep MonoBehaviours thin:

- Cache component references in `Awake` when accessed frequently.
- Use `[RequireComponent]` for required local components.
- Avoid `GetComponent`, LINQ, temporary allocations, and string work in hot paths.
- Keep domain logic in plain C# classes when possible.
- Keep Unity API access on the Unity main thread.

## Modern Syntax Gate

Do not assume the newest C# language levels in Unity projects.

Before using modern language features, check the project's Unity version and compiler support. If support is unclear, choose syntax known to compile in the project or ask before introducing a language upgrade.

Safe default:

- Use modern syntax only when the project already uses it successfully.
- Do not add constructors to `MonoBehaviour` subclasses.
- Avoid allocation-prone shorthand in hot paths.
- Prefer readability over novelty.

## Review Rule

When a file mixes lifecycle methods, public API, and private helpers, fix ordering as part of the refactor unless it would hide behavior changes. Do not use `#region` to mask disorder.

Use `$unity-senior-review` for code review workflow and severity. Use `$unity-architecture` for DI, StateMachine, services, factories, configs, prefabs, assets, and UI boundaries. Use `$asynchronous-programming` for async and cancellation patterns.
