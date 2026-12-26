# K-Syndicate Extension Workflows

Use this reference when adding architecture-aligned behavior. Keep syntax framework-neutral; use companion skills for concrete DI, async, Addressables, NUnit, or container APIs.

## Table Of Contents

- Add a gameplay feature
- Add a state
- Add a service
- Add a UI screen or widget
- Add a static config type
- Add save data
- Add scene flow
- Add a factory or spawner
- Add a feature module

## Add A Gameplay Feature

1. Define the feature boundary: domain rule, application service, UI, persistence, scene object, integration, or cross-cutting infrastructure.
2. Locate the entry path: state machine, scene initializer, project initializer, presenter action, or application service facade.
3. Add or update project-owned interfaces before concrete adapters if the feature touches Unity APIs, SDKs, storage, analytics, IAP, networking, or asset loading.
4. Put rules and runtime state into services/models, not MonoBehaviours or configs.
5. Register dependencies in the project or scene context according to ownership.
6. Route lifecycle through a state, initializer, or explicit service method.
7. Add UI through View/Presenter/Factory if the feature has controls or display.
8. Add save/load readers/writers only for runtime state that must persist.
9. Add tests or manual verification for the highest-risk behavior.

## Add A State

Use a new state when behavior changes application mode, coordinates scene loading, blocks gameplay, saves/loads data, or starts a multi-step flow.

Steps:

1. Choose the contract: enter-only, payloaded, exitable, updateable, or async-capable based on project convention.
2. Define the payload as a small project-owned type when data is required.
3. Inject services/factories through the state constructor.
4. Do work in `Enter`, release subscriptions/resources in `Exit`, and avoid direct view references.
5. Register the state in the state-machine registration module.
6. Transition through `IGameStateMachine` or the project equivalent.
7. Verify the previous state exits and the next state owns the expected lifecycle.

Avoid:

- Direct `SceneManager.LoadScene` from UI.
- State instances created with scattered `new`.
- Long-running work without cancellation/error strategy.
- State payloads containing views, presenters, Unity scene objects, or SDK types unless there is a deliberate adapter boundary.

## Add A Service

Use a service for a project use case or runtime state owner.

Steps:

1. Define the interface that consumers need.
2. Keep the implementation focused on one responsibility.
3. Inject dependencies through the constructor for plain C# classes.
4. Publish events for state changes that presentation must observe.
5. Keep Unity APIs behind adapters when the service is core/domain-facing.
6. Register lifetime based on ownership:
   - Project lifetime for app-wide state and infrastructure.
   - Scene lifetime for scene-bound behavior.
   - Factory-created when persisted data or runtime parameters are required.
7. Add persistence through progress readers/writers instead of serializer calls inside the service.

Soft recommendation: avoid service factories unless construction really depends on loaded progress, runtime parameters, or assembled object graphs that direct DI cannot express cleanly.

## Add A UI Screen Or Widget

Steps:

1. Create a concrete view interface derived from the project base view.
2. Implement a Unity view that exposes events and render methods only.
3. Create a presenter interface derived from the project base presenter.
4. Implement a presenter against the view interface, not the concrete view class.
5. Subscribe to view/service events in `Activate`; unsubscribe in `Deactivate`.
6. Create a presenter factory that receives service dependencies from DI and receives scene view references as method parameters when needed.
7. Register the factory in the scene context.
8. Add the view reference and presenter activation to the scene initializer or screen flow.
9. Check listener symmetry and inactive/destroyed view behavior.

Use a spawner when views are created from prefabs or dynamic lists. The spawner owns instantiation; the presenter factory owns presenter construction.

## Add A Static Config Type

Steps:

1. Create a passive config data type with serialized fields and read-only accessors.
2. Add editor validation only for data consistency.
3. Add a stable key such as enum/id/address/key.
4. Add loading and lookup to the static-data service or feature-specific static-data module.
5. Fail loudly on missing or duplicate required configs.
6. Keep behavior in services/factories/presenters/states.

Avoid:

- Methods that mutate runtime game state.
- Subscriptions or event publishing from configs.
- Direct instantiation, scene loading, saving, or service calls.
- Runtime caches that change during gameplay unless explicitly part of an editor-only pipeline.

## Add Save Data

Steps:

1. Extend the save model with serializable project-owned data only.
2. Add a progress reader/writer for the runtime service that owns the state.
3. Register the reader/writer in the correct context.
4. Ensure default progress initializes every required section.
5. On load, restore service state through the owner service/factory, not random public field writes.
6. On save, write a snapshot from runtime state into the save model.
7. Verify load without existing save, load existing save, save after mutation, and delete/reset behavior.

Avoid:

- Save models referencing views, presenters, configs, Unity objects, SDK objects, or service instances.
- Reader registration leaks across scene reloads.
- Multiple services writing the same save field without ownership.

## Add Scene Flow

Steps:

1. Represent scene load intent with an explicit payload.
2. Enter a load-scene state through the state machine.
3. Let a scene-loading service wrap the engine/framework scene API.
4. Use the scene context to register scene-bound services and initializers.
5. Let scene initializers compose UI and scene object bridges.
6. Transition into the destination gameplay/menu state after the scene load callback.

Avoid direct scene API calls from views, presenters, domain services, or unrelated MonoBehaviours.

## Add A Factory Or Spawner

Use a factory when object creation needs dependencies or runtime parameters.

Use a spawner when Unity object instantiation is involved.

Steps:

1. Define the interface with the smallest useful `Create` or `Spawn` contract.
2. Inject stable dependencies into the factory/spawner constructor.
3. Pass runtime data or scene references as method parameters.
4. Return interfaces where consumers should not know concrete implementations.
5. Register the factory/spawner in the correct context.
6. Keep object creation out of presenters, views, states, and random scene components unless they are explicitly composition owners.

## Add A Feature Module

For larger features, group by behavior, not by framework:

```text
FeatureName/
├── Domain or Models
├── Services
├── Configs
├── Factories
├── Presentation
├── Persistence
└── Infrastructure or DI
```

Adapt names to the existing project. Do not force a folder migration during a feature unless the current layout blocks maintainability.
