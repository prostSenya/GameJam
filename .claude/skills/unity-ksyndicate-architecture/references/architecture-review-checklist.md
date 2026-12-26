# K-Syndicate Architecture Review Checklist

Use this reference for code reviews, architecture audits, or before finalizing implementation. Treat most items as soft recommendations: state the risk and the smallest improvement unless the issue is a clear blocker.

## Table Of Contents

- Severity guidance
- Bootstrap and composition
- DI context and lifetimes
- State machine flow
- Services and domain
- Static data and configs
- Persistence
- UI MVP/MV
- Async, loading, and cancellation
- Assembly and tests
- Member order and Unity lifecycle

## Severity Guidance

- **Blocker**: likely runtime failure, broken startup, broken save/load, broken scene flow, memory leak, duplicated critical side effects, or untestable core behavior.
- **High risk**: strong coupling that will block feature growth, hidden lifecycle, duplicated ownership, direct SDK/Unity leakage into core contracts, or missing unsubscribe in long-lived objects.
- **Medium risk**: inconsistent folder/namespace/lifetime choice, avoidable indirection, missing tests around important behavior, or unclear ownership.
- **Low risk**: naming, ordering, minor style, or documentation issues that do not hide behavior.

## Bootstrap And Composition

Check:

- A single project/root context owns global registrations and project startup.
- Scene contexts are parented to the project/root context where required.
- Entry behavior is explicit through a bootstrapper, initializer, entry point, or state.
- Initializers compose objects and trigger lifecycle; they do not contain business rules.
- Framework-specific auto-run/settings/root-prefab requirements are configured in assets/scenes, not just code.

Flag:

- Startup logic hidden in arbitrary `Awake`, `Start`, static constructors, or scene object order.
- Scene object scans as normal composition flow.
- Hidden singletons or service locators replacing the composition root.
- Missing root scope/settings/prefab when the container requires one.

## DI Context And Lifetimes

Check:

- Project lifetime is used for app-wide state and infrastructure.
- Scene lifetime is used for scene objects, UI, scene services, spawners, and scene bridges.
- Registration modules are grouped by responsibility.
- Concrete classes are registered behind interfaces when consumed by other layers.
- Factories are used only where creation has meaningful runtime inputs, persisted inputs, or object graph assembly.

Flag:

- Duplicate registrations for the same interface in one context.
- Scene-bound objects registered as global singletons.
- Global services depending directly on scene objects.
- Presenter/view registrations in project context when they are scene-bound.
- Direct `new` scattered across consumers for objects that require dependencies.

## State Machine Flow

Check:

- Application mode changes go through states.
- Previous state exits before next state enters.
- Payloads are explicit and project-owned.
- State dependencies come from DI/factories.
- Scene loading, save/load, gameplay entry, and flow transitions are owned by states or application services.

Flag:

- UI directly loading scenes or saving progress.
- State transitions in unrelated MonoBehaviours.
- States referencing concrete views or scene objects without an adapter/initializer boundary.
- Long-running state work without cancellation/error strategy.
- `Update` state behavior added without clear activation/deactivation.

## Services And Domain

Check:

- Services own use cases, runtime state, and domain decisions.
- Domain models expose read-only views when external mutation should be prevented.
- Events are used for state changes that presentation observes.
- Unity APIs are isolated behind adapters where practical.
- Random/time/storage/network/scene dependencies use project-owned abstractions.

Flag:

- Business rules in MonoBehaviours, views, configs, or initializers.
- Domain services knowing concrete UI classes.
- SDK or platform types leaking into domain models or save data.
- Direct Unity object creation in domain logic.
- Per-frame allocations, LINQ, string formatting, reflection, or repeated component lookups in hot paths.

## Static Data And Configs

Check:

- Configs are passive data with read-only accessors.
- Static-data service owns loading/caching/lookup.
- Missing or duplicate config data fails clearly.
- Asset loading is behind a loader/provider abstraction.
- Editor-only validation stays editor-only if needed.

Flag:

- Configs with service calls, gameplay methods, subscriptions, async flow, object creation, or mutable runtime state.
- Domain services loading assets directly.
- Hard-coded resource paths spread across features.
- Silent fallback to invalid configs.

## Persistence

Check:

- Save data contains serializable project-owned data only.
- Save/load service owns orchestration, storage, and serializer usage.
- Progress readers/writers copy state between services and save model.
- Reader/writer registration and unregistration match lifetime.
- Default progress initializes required sections before writers run.

Flag:

- Views, presenters, Unity objects, configs, SDK objects, or service instances in save data.
- Multiple owners writing the same save field.
- Scene readers left registered after scene unload.
- Save/load directly invoked by views instead of presenter/application/state flow.
- Null save sections that writers assume are initialized.

## UI MVP/MV

Check:

- Every concrete screen/widget has a view interface and presenter interface when the project pattern expects it.
- Views expose events and render methods only.
- Views add/remove Unity listeners in activation hooks.
- Presenters subscribe/unsubscribe symmetrically in activation hooks.
- Presenters depend on view interfaces, not concrete MonoBehaviours.
- Presenter factories own construction and dependency passing.
- Spawners own Unity prefab instantiation.

Flag:

- Domain/service dependencies injected into views.
- Button listeners mutating gameplay, economy, save data, SDKs, or scene loading directly.
- `OnDeactivate` accidentally adding listeners.
- Presenters instantiating views or loading prefabs directly.
- Initializers creating presenters with scattered `new` instead of factories where factories are established.

## Async, Loading, And Cancellation

Check:

- Async operations have a clear owner and lifetime.
- Cancellation is tied to object, scene, state, or application lifetime.
- Errors are surfaced through project logging/error handling strategy.
- Loading/progress UI is controlled by state/application flow, not hidden in random components.

Flag:

- Fire-and-forget without error handling in critical flows.
- Coroutine introduced where the project standard is async tasks and cancellation matters.
- Async operation continues after scene unload or view destruction.
- Loading screen instantiated from a service without an abstraction when this becomes reusable UI flow.

## Assembly And Tests

Check:

- Runtime code, editor code, tests, and plugins are separated when asmdefs exist or the feature size warrants it.
- Domain/services/presenters are testable without scenes where practical.
- Critical behavior has unit/edit-mode tests or a clear manual verification path.
- Scene/MonoBehaviour behavior uses play-mode tests only when runtime integration is required.

Flag:

- Editor code in runtime assemblies.
- Tests depending on real files, scenes, singletons, or previous test state when fakes would work.
- No verification for state transitions, save/load, inventory/economy rules, or presenter event wiring after changes.

## Member Order And Unity Lifecycle

Check:

- Files follow consistent member grouping based on StyleCop SA1201.
- MonoBehaviour Unity event functions are above custom methods.
- Unity lifecycle methods are ordered by execution flow.
- Subscription pairs are easy to audit.

Flag:

- Large classes needing regions to stay navigable.
- Unity callbacks mixed randomly with private helpers.
- Public API hidden below implementation details.
- Event methods out of execution order when readability suffers.
